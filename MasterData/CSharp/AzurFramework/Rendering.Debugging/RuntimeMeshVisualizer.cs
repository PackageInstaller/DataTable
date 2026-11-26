using Runtime;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Rendering.Debugging;

public class RuntimeMeshVisualizer : ScriptableRenderPass
{
	private static RuntimeMeshVisualizer s_Pass = new RuntimeMeshVisualizer();

	private static RuntimeMeshVisualizeData s_Query = RuntimeMeshVisualizeData.kDefault;

	private static string s_MaterialError;

	public static RuntimeMeshVisualizeData Query => s_Query;

	public static bool IsActive
	{
		get
		{
			RuntimeMeshVisualizeData runtimeMeshVisualizeData = s_Query;
			if (runtimeMeshVisualizeData != null)
			{
				return runtimeMeshVisualizeData.result != null;
			}
			return false;
		}
	}

	public static RuntimeMeshVisualizeTarget Profile(RuntimeMeshVisualizeData _query)
	{
		Clear();
		s_Query = _query;
		if (_query == null)
		{
			return null;
		}
		_query.OnValidate();
		s_Pass.renderPassEvent = _query.m_RenderPassEvent;
		RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
		return _query.result;
	}

	public static void Clear()
	{
		if (IsActive)
		{
			RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
		}
		s_Query?.Clear();
	}

	private static void OnBeginCameraRendering(ScriptableRenderContext _context, Camera _camera)
	{
		CameraType cameraType = _camera.cameraType;
		if (cameraType != CameraType.Preview && cameraType != CameraType.Reflection)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = _camera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData.renderType != CameraRenderType.Overlay)
			{
				s_Pass.renderPassEvent = ((universalAdditionalCameraData.scriptableRenderer is AzurRendererMobile) ? ((RenderPassEvent)403) : s_Query.m_RenderPassEvent);
				universalAdditionalCameraData.scriptableRenderer.EnqueuePass(s_Pass);
			}
		}
	}

	public override void OnCameraSetup(CommandBuffer _cmd, ref RenderingData _renderingData)
	{
		disableRTConfiguration = _renderingData.cameraData.renderer is AzurRendererMobile;
	}

	public override void Execute(ScriptableRenderContext _context, ref RenderingData _renderingData)
	{
		if (s_Query.result == null)
		{
			return;
		}
		Material material = s_Query.m_Material;
		if (material == null || material.shader == null || !material.shader.isSupported)
		{
			string text = ((material == null || material.shader == null) ? ("[RuntimeMeshVisualizer] Failed to load material or shader: " + s_Query.m_Material?.assetPath) : $"[RuntimeMeshVisualizer] Shader {material.shader.name} is not supported on {SystemInfo.graphicsDeviceType}: {s_Query.m_Material?.assetPath}");
			if (s_MaterialError != text)
			{
				s_MaterialError = text;
				Debug.LogError(text);
			}
			return;
		}
		s_MaterialError = null;
		CommandBuffer commandBuffer = CommandBufferPool.Get("RuntimeMeshVisualizer");
		try
		{
			commandBuffer.SetViewProjectionMatrices(_renderingData.cameraData.GetViewMatrix(), _renderingData.cameraData.GetProjectionMatrix());
			if (_renderingData.cameraData.renderer is AzurRendererMobile renderer)
			{
				ExecuteMobile(renderer, _context, commandBuffer);
				return;
			}
			AppendDrawCommands(commandBuffer);
			_context.ExecuteCommandBuffer(commandBuffer);
		}
		finally
		{
			CommandBufferPool.Release(commandBuffer);
		}
	}

	private static void ExecuteMobile(AzurRendererMobile _renderer, ScriptableRenderContext _context, CommandBuffer _cmd)
	{
		object propertyValue = UDebug.GetPropertyValue(_renderer, "sceneRenderTargetsAllocated");
		if (!(propertyValue is bool) || !(bool)propertyValue || !(UDebug.GetPropertyValue(_renderer, "rendererRTIdentifiers") is AzurRendererRTIdentifiers azurRendererRTIdentifiers))
		{
			return;
		}
		propertyValue = UDebug.GetPropertyValue(_renderer, "nativeRenderPassEnabled");
		if (!(propertyValue is bool))
		{
			return;
		}
		if ((bool)propertyValue)
		{
			_context.ExecuteCommandBuffer(_cmd);
			_cmd.Clear();
			AttachmentDescriptor value = new AttachmentDescriptor(azurRendererRTIdentifiers.gbuffer0Desc.graphicsFormat);
			AttachmentDescriptor value2 = new AttachmentDescriptor(azurRendererRTIdentifiers.mainDepthDesc.depthStencilFormat);
			value.ConfigureTarget(azurRendererRTIdentifiers.g0, loadExistingContents: true, storeResults: true);
			value2.ConfigureTarget(azurRendererRTIdentifiers.mainDepth, loadExistingContents: true, storeResults: true);
			NativeArray<AttachmentDescriptor> arr = NativeTagFactory.CreateArray<AttachmentDescriptor>(2, Allocator.Temp, "RuntimeMeshVisualizer");
			arr.set_Item(0, value);
			arr.set_Item(1, value2);
			using (_context.BeginScopedRenderPass(azurRendererRTIdentifiers.gbuffer0Desc.width, azurRendererRTIdentifiers.gbuffer0Desc.height, 1, arr, 1))
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
				NativeArray<int> arr2 = NativeTagFactory.CreateArray<int>(1, Allocator.Temp, "RuntimeMeshVisualizer");
				arr2.set_Item(0, 0);
				using (_context.BeginScopedSubPass(arr2))
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref arr2);
					AppendDrawCommands(_cmd);
					_context.ExecuteCommandBuffer(_cmd);
					_cmd.Clear();
					return;
				}
			}
		}
		_cmd.SetRenderTarget(azurRendererRTIdentifiers.g0, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, azurRendererRTIdentifiers.mainDepth, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
		_context.ExecuteCommandBuffer(_cmd);
		_cmd.Clear();
		AppendDrawCommands(_cmd);
		_context.ExecuteCommandBuffer(_cmd);
		_cmd.Clear();
	}

	private static void AppendDrawCommands(CommandBuffer _cmd)
	{
		RuntimeMeshVisualizeTarget result = s_Query.result;
		Material material = s_Query.m_Material;
		int passCount = material.passCount;
		result.Filter((Component component) => component != null);
		if (result.renderers != null)
		{
			foreach (Renderer renderer in result.renderers)
			{
				if (!renderer.gameObject.activeInHierarchy || !renderer.enabled)
				{
					continue;
				}
				int subMeshCount = GetSubMeshCount(renderer);
				for (int num = 0; num < passCount; num++)
				{
					for (int num2 = 0; num2 < subMeshCount; num2++)
					{
						_cmd.DrawRenderer(renderer, material, num2, num);
					}
				}
			}
		}
		if (result.colliderEntries == null)
		{
			return;
		}
		foreach (ColliderEntry colliderEntry in result.colliderEntries)
		{
			if (!colliderEntry.source.gameObject.activeInHierarchy || !colliderEntry.source.enabled)
			{
				continue;
			}
			for (int num3 = 0; num3 < passCount; num3++)
			{
				for (int num4 = 0; num4 < colliderEntry.subMeshCount; num4++)
				{
					_cmd.DrawMesh(colliderEntry.mesh, colliderEntry.matrix, material, num4, num3);
				}
			}
		}
	}

	private static int GetSubMeshCount(Renderer _renderer)
	{
		if (_renderer is SkinnedMeshRenderer skinnedMeshRenderer)
		{
			return (!(skinnedMeshRenderer.sharedMesh != null)) ? 1 : skinnedMeshRenderer.sharedMesh.subMeshCount;
		}
		MeshFilter component;
		return (!_renderer.TryGetComponent<MeshFilter>(out component) || !(component.sharedMesh != null)) ? 1 : component.sharedMesh.subMeshCount;
	}
}
