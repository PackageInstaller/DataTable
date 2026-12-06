using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RenderObjectsIdMask;

public class RenderObjectsIdMaskFeature : ScriptableRendererFeature
{
	private class CustomRenderPass : ScriptableRenderPass
	{
		private const string RTName = "_RT_ObjectsIdMask";

		private readonly int propID_MaterialID = Shader.PropertyToID("_RenderFeatureMaterialID");

		private readonly List<ShaderTagId> shaderTagIds = new List<ShaderTagId>
		{
			new ShaderTagId("UniversalForward"),
			new ShaderTagId("GFCharForward")
		};

		private readonly ProfilingSampler profilingSampler = new ProfilingSampler("ObjectsIdMask Pass");

		private readonly ProfilingSampler profilingInitRT = new ProfilingSampler("ObjectsIdMask Init RT");

		private readonly ProfilingSampler profilingDrawObjects = new ProfilingSampler("ObjectsIdMask Draw Objects");

		private LayerMask _layerMask;

		private RenderingLayerIDMask _renderingLayerIDMask;

		private RenderTargetHandle _rtHandle;

		private ForwardRenderer _forwardRenderer;

		private bool _zTest = true;

		public CustomRenderPass()
		{
			renderPassEvent = (RenderPassEvent)445;
			_forwardRenderer = renderer as ForwardRenderer;
		}

		public bool CheckPassState()
		{
			RenderIDMaskVolume component = VolumeManager.instance.stack.GetComponent<RenderIDMaskVolume>();
			if (component == null)
			{
				return false;
			}
			if (!component.GetEnabled())
			{
				return false;
			}
			if (!component.TryGetLayerMask(out _layerMask))
			{
				return false;
			}
			if (!component.TryGetRenderingLayerIDMask(out _renderingLayerIDMask))
			{
				return false;
			}
			if (component.zTestMode.overrideState)
			{
				_zTest = component.zTestMode.value;
			}
			else
			{
				_zTest = true;
			}
			return true;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor rtDescriptor)
		{
			_rtHandle.Init("_RT_ObjectsIdMask");
			float num = (renderer.MobilePlatform ? 0.4f : 0.8f);
			RenderTextureDescriptor desc = rtDescriptor;
			desc.width = (int)((float)desc.width * num);
			desc.height = (int)((float)desc.height * num);
			desc.colorFormat = RenderTextureFormat.RG16;
			desc.depthBufferBits = (_zTest ? 24 : 0);
			desc.sRGB = false;
			desc.msaaSamples = 1;
			desc.useMipMap = false;
			desc.autoGenerateMips = false;
			cmd.GetTemporaryRT(_rtHandle.id, desc, FilterMode.Point);
			ConfigureTarget(_rtHandle.Identifier(), _rtHandle.Identifier());
			ConfigureClear(ClearFlag.All, Color.clear);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			_forwardRenderer = renderer as ForwardRenderer;
			if (!_forwardRenderer.IDMaskMaterial || !_forwardRenderer.IDMaskMaterial.shader)
			{
				Debug.LogError("RenderPipeline: IDMaskMaterial is null or shader is null");
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get(profilingSampler.name);
			using (new ProfilingScope(commandBuffer, profilingDrawObjects))
			{
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.camera.worldToCameraMatrix, renderingData.cameraData.camera.projectionMatrix);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				for (int i = 0; i <= 7; i++)
				{
					uint num = (uint)(1 << i + 24);
					uint num2 = (uint)_renderingLayerIDMask & num;
					if (num2 != 0)
					{
						RenderingLayerIDMask key = (RenderingLayerIDMask)num2;
						Material orCreateMaterial = GetOrCreateMaterial(key);
						orCreateMaterial.SetInt(propID_MaterialID, i);
						DrawingSettings drawingSettings = CreateDrawingSettings(shaderTagIds, ref renderingData, SortingCriteria.CommonOpaque);
						drawingSettings.overrideMaterial = orCreateMaterial;
						drawingSettings.overrideMaterialPassIndex = ((!_zTest) ? 1 : 0);
						FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.all, _layerMask, num2);
						context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
						drawingSettings.overrideMaterialPassIndex = 2;
						context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
					}
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (_rtHandle.id != RenderTargetHandle.CameraTarget.id)
			{
				cmd.ReleaseTemporaryRT(_rtHandle.id);
				_rtHandle = RenderTargetHandle.CameraTarget;
			}
		}

		private Material GetOrCreateMaterial(RenderingLayerIDMask key)
		{
			Dictionary<RenderingLayerIDMask, Material> materialCache = _materialCache;
			if (!materialCache.TryGetValue(key, out var value) || value == null)
			{
				value = new Material(_forwardRenderer.IDMaskMaterial);
				materialCache.set_Item(key, value);
			}
			return value;
		}
	}

	private CustomRenderPass m_ScriptablePass;

	public static Dictionary<RenderingLayerIDMask, Material> _materialCache;

	public override void Create()
	{
		_materialCache = new Dictionary<RenderingLayerIDMask, Material>();
		m_ScriptablePass = new CustomRenderPass();
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (renderer is ForwardRenderer && m_ScriptablePass.CheckPassState())
		{
			renderer.EnqueuePass(m_ScriptablePass);
		}
	}

	private void OnDisable()
	{
		foreach (Material value in _materialCache.Values)
		{
			if (value != null)
			{
				CoreUtils.Destroy(value);
			}
		}
		_materialCache.Clear();
	}
}
