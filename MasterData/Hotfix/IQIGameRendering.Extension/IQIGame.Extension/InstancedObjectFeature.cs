using System;
using IQIGame.Rendering;
using IQIGame.Rendering.InstancedObjects;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Extension;

public sealed class InstancedObjectFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct Setting
	{
		public string camera;

		[InspectorName("选中描边 RT 缩放")]
		[Range(0.1f, 1f)]
		[Tooltip("选中遮罩相对于当前相机画面尺寸的缩放比例。")]
		public float selectionOutlineRenderScale;
	}

	private sealed class InstancedObjectShadowCasterPass : ScriptableRenderPass
	{
		private static readonly int MainLightShadowmapTextureId = Shader.PropertyToID("_MainLightShadowmapTexture");

		private static bool _hasLoggedMissingBuiltInShadowCaster;

		private readonly ProfilingSampler _profilingSampler = new ProfilingSampler("Instanced Objects ShadowCaster");

		public InstancedObjectShadowCasterPass()
		{
			renderPassEvent = (RenderPassEvent)51;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			InstancedObject instance = InstancedObject.Instance;
			if (!instance.IsInitialized || !renderingData.shadowData.supportsMainLightShadows)
			{
				return;
			}
			int mainLightIndex = renderingData.lightData.mainLightIndex;
			if (mainLightIndex < 0 || mainLightIndex >= renderingData.lightData.visibleLights.Length)
			{
				return;
			}
			VisibleLight shadowLight = renderingData.lightData.visibleLights.get_Item(mainLightIndex);
			Light light = shadowLight.light;
			if (light == null || light.shadows == LightShadows.None || shadowLight.lightType != LightType.Directional)
			{
				return;
			}
			if (!renderingData.cullResults.GetShadowCasterBounds(mainLightIndex, out var _))
			{
				LogMissingBuiltInShadowCasterOnce(instance);
				return;
			}
			int mainLightShadowCascadesCount = renderingData.shadowData.mainLightShadowCascadesCount;
			int mainLightShadowmapWidth = renderingData.shadowData.mainLightShadowmapWidth;
			int num = ((mainLightShadowCascadesCount == 2) ? (renderingData.shadowData.mainLightShadowmapHeight >> 1) : renderingData.shadowData.mainLightShadowmapHeight);
			int maxTileResolutionInAtlas = ShadowUtils.GetMaxTileResolutionInAtlas(mainLightShadowmapWidth, num, mainLightShadowCascadesCount);
			RenderTexture renderTexture = Shader.GetGlobalTexture(MainLightShadowmapTextureId) as RenderTexture;
			if (renderTexture == null)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("Instanced Objects ShadowCaster");
			try
			{
				using (new ProfilingScope(commandBuffer, _profilingSampler))
				{
					commandBuffer.SetRenderTarget(new RenderTargetIdentifier(renderTexture), RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
					instance.PrepareCutouts(renderingData.cameraData.camera, includeAllVisible: true);
					instance.UploadCutouts(commandBuffer);
					for (int i = 0; i < mainLightShadowCascadesCount; i++)
					{
						if (ShadowUtils.ExtractDirectionalLightMatrix(ref renderingData.cullResults, ref renderingData.shadowData, mainLightIndex, i, mainLightShadowmapWidth, num, maxTileResolutionInAtlas, light.shadowNearPlane, out var _, out var shadowSliceData))
						{
							Vector4 shadowBias = ShadowUtils.GetShadowBias(ref shadowLight, mainLightIndex, ref renderingData.shadowData, shadowSliceData.projectionMatrix, shadowSliceData.resolution);
							ShadowUtils.SetupShadowCasterConstantBuffer(commandBuffer, ref shadowLight, shadowBias);
							commandBuffer.SetGlobalDepthBias(1f, 2.5f);
							commandBuffer.SetViewport(new Rect(shadowSliceData.offsetX, shadowSliceData.offsetY, shadowSliceData.resolution, shadowSliceData.resolution));
							commandBuffer.SetViewProjectionMatrices(shadowSliceData.viewMatrix, shadowSliceData.projectionMatrix);
							instance.PrepareShadowCaster(in shadowSliceData.splitData);
							instance.ExecuteShadowCaster(commandBuffer);
						}
					}
					commandBuffer.SetGlobalDepthBias(0f, 0f);
					commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.GetViewMatrix(), renderingData.cameraData.GetGPUProjectionMatrix());
					commandBuffer.SetRenderTarget(renderingData.cameraData.renderer.cameraColorTarget, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, renderingData.cameraData.renderer.cameraDepthTarget, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
					commandBuffer.SetViewport(renderingData.cameraData.camera.pixelRect);
				}
				context.ExecuteCommandBuffer(commandBuffer);
			}
			finally
			{
				commandBuffer.Clear();
				CommandBufferPool.Release(commandBuffer);
			}
		}

		private static void LogMissingBuiltInShadowCasterOnce(InstancedObject instances)
		{
			if (!_hasLoggedMissingBuiltInShadowCaster && instances.Count > 0)
			{
				_hasLoggedMissingBuiltInShadowCaster = true;
				Debug.LogWarning("InstancedObject 主光阴影未提交：URP 的内置剔除结果中没有普通 Renderer 投影物，因此没有创建可供 InstancedObject 追加绘制的主光阴影图。当前实现不会自行创建阴影图；场景中需要至少存在一个可被主光看见的普通 Renderer 投影物。");
			}
		}
	}

	private sealed class InstancedObjectPass : ScriptableRenderPass
	{
		private readonly ProfilingSampler _profilingSampler = new ProfilingSampler("Instanced Objects");

		public InstancedObjectPass()
		{
			renderPassEvent = RenderPassEvent.BeforeRenderingOpaques;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			InstancedObject instance = InstancedObject.Instance;
			if (!instance.IsInitialized)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("Instanced Objects");
			try
			{
				using (new ProfilingScope(commandBuffer, _profilingSampler))
				{
					bool skipGridCulling = false;
					instance.PrepareForward(renderingData.cameraData.camera, skipGridCulling);
					instance.PrepareCutouts(renderingData.cameraData.camera);
					instance.UploadCutouts(commandBuffer);
					instance.Execute(commandBuffer);
				}
				context.ExecuteCommandBuffer(commandBuffer);
			}
			finally
			{
				commandBuffer.Clear();
				CommandBufferPool.Release(commandBuffer);
			}
		}
	}

	private sealed class InstancedMapGridPass : ScriptableRenderPass
	{
		private readonly ProfilingSampler _profilingSampler = new ProfilingSampler("Instanced Map Grid");

		public InstancedMapGridPass()
		{
			renderPassEvent = (RenderPassEvent)449;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			InstancedMapGrid instance = InstancedMapGrid.Instance;
			if (!instance.IsInitialized || !instance.IsAnyEditModeEnabled)
			{
				return;
			}
			Camera camera = renderingData.cameraData.camera;
			if (camera == null)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("Instanced Map Grid");
			try
			{
				using (new ProfilingScope(commandBuffer, _profilingSampler))
				{
					commandBuffer.SetRenderTarget(renderingData.cameraData.renderer.cameraColorTarget, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, renderingData.cameraData.renderer.cameraDepthTarget, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
					instance.Renderer.Execute(commandBuffer, camera, instance.CellSize);
				}
				context.ExecuteCommandBuffer(commandBuffer);
			}
			finally
			{
				commandBuffer.Clear();
				CommandBufferPool.Release(commandBuffer);
			}
		}
	}

	private sealed class InstancedObjectSelectionOutlinePass : ScriptableRenderPass
	{
		private static readonly int SelectionMaskTextureId = Shader.PropertyToID("_IQISelectionMaskTexture");

		private static readonly int SelectionMaskTexelSizeId = Shader.PropertyToID("_IQISelectionMaskTexelSize");

		private readonly ProfilingSampler _profilingSampler = new ProfilingSampler("Instanced Objects Selection Outline");

		private RenderTargetHandle _selectionMask;

		private RenderTargetIdentifier _cameraColor;

		private RenderTargetIdentifier _cameraDepth;

		private float _renderScale;

		private int _maskWidth;

		private int _maskHeight;

		public InstancedObjectSelectionOutlinePass(float renderScale)
		{
			_selectionMask.Init("_IQISelectionMaskTexture");
			SetRenderScale(renderScale);
			renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
		}

		public void SetRenderScale(float renderScale)
		{
			_renderScale = (float.IsFinite(renderScale) ? Mathf.Clamp(renderScale, 0.1f, 1f) : 0.5f);
		}

		public override void OnCameraSetup(CommandBuffer commandBuffer, ref RenderingData renderingData)
		{
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			_maskWidth = Mathf.Max(1, Mathf.RoundToInt((float)cameraTargetDescriptor.width * _renderScale));
			_maskHeight = Mathf.Max(1, Mathf.RoundToInt((float)cameraTargetDescriptor.height * _renderScale));
			cameraTargetDescriptor.width = _maskWidth;
			cameraTargetDescriptor.height = _maskHeight;
			cameraTargetDescriptor.msaaSamples = 1;
			cameraTargetDescriptor.depthBufferBits = 24;
			cameraTargetDescriptor.colorFormat = RenderTextureFormat.ARGB32;
			cameraTargetDescriptor.sRGB = false;
			cameraTargetDescriptor.useMipMap = false;
			cameraTargetDescriptor.autoGenerateMips = false;
			cameraTargetDescriptor.bindMS = false;
			commandBuffer.GetTemporaryRT(_selectionMask.id, cameraTargetDescriptor, FilterMode.Bilinear);
			_cameraColor = renderingData.cameraData.renderer.cameraColorTarget;
			_cameraDepth = renderingData.cameraData.renderer.cameraDepthTarget;
			ConfigureTarget(_selectionMask.Identifier());
			ConfigureClear(ClearFlag.All, Color.clear);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			InstancedObject instance = InstancedObject.Instance;
			if (!instance.IsInitialized)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("Instanced Objects Selection Outline");
			try
			{
				using (new ProfilingScope(commandBuffer, _profilingSampler))
				{
					instance.ExecuteSelectionMask(commandBuffer);
					commandBuffer.SetGlobalTexture(SelectionMaskTextureId, _selectionMask.Identifier());
					commandBuffer.SetGlobalVector(SelectionMaskTexelSizeId, new Vector4(1f / (float)_maskWidth, 1f / (float)_maskHeight, _renderScale, 0f));
					commandBuffer.SetRenderTarget(_cameraColor, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, _cameraDepth, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
					if (instance.HasPreparedSelection)
					{
						instance.ExecuteSelectionComposite(commandBuffer);
					}
				}
				context.ExecuteCommandBuffer(commandBuffer);
			}
			finally
			{
				commandBuffer.Clear();
				CommandBufferPool.Release(commandBuffer);
			}
		}

		public override void OnCameraCleanup(CommandBuffer commandBuffer)
		{
			if (commandBuffer == null)
			{
				throw new ArgumentNullException("commandBuffer");
			}
			commandBuffer.ReleaseTemporaryRT(_selectionMask.id);
		}
	}

	public Setting setting;

	private InstancedObjectPass _pass;

	private InstancedObjectShadowCasterPass _shadowCasterPass;

	private InstancedObjectSelectionOutlinePass _selectionOutlinePass;

	private InstancedMapGridPass _mapGridPass;

	public override void Create()
	{
		if (string.IsNullOrEmpty(setting.camera))
		{
			setting.camera = GameRender.DefaultMainCamera;
		}
		if (!float.IsFinite(setting.selectionOutlineRenderScale) || setting.selectionOutlineRenderScale <= 0f)
		{
			setting.selectionOutlineRenderScale = 0.5f;
		}
		setting.selectionOutlineRenderScale = Mathf.Clamp(setting.selectionOutlineRenderScale, 0.1f, 1f);
		if (!GameRenderLOD.Instance.SupportInstancing)
		{
			Debug.LogError("当前驱动不支持 Instancing，InstancedObjectFeature 已禁用。");
			_pass = null;
			_shadowCasterPass = null;
			_selectionOutlinePass = null;
			_mapGridPass = null;
		}
		else
		{
			_pass = new InstancedObjectPass();
			_shadowCasterPass = new InstancedObjectShadowCasterPass();
			_selectionOutlinePass = new InstancedObjectSelectionOutlinePass(setting.selectionOutlineRenderScale);
			_mapGridPass = new InstancedMapGridPass();
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (_pass != null && _shadowCasterPass != null && _selectionOutlinePass != null && _mapGridPass != null && GameRender.CameraTagEqual(setting.camera, ref renderingData.cameraData))
		{
			bool isInitialized = InstancedObject.Instance.IsInitialized;
			if (isInitialized)
			{
				_selectionOutlinePass.SetRenderScale(setting.selectionOutlineRenderScale);
				renderer.EnqueuePass(_shadowCasterPass);
				renderer.EnqueuePass(_pass);
			}
			if (isInitialized && InstancedObject.Instance.HasPreparedSelection)
			{
				renderer.EnqueuePass(_selectionOutlinePass);
			}
			if (InstancedMapGrid.Instance.IsInitialized && InstancedMapGrid.Instance.IsAnyEditModeEnabled)
			{
				renderer.EnqueuePass(_mapGridPass);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		_pass = null;
		_shadowCasterPass = null;
		_selectionOutlinePass = null;
		_mapGridPass = null;
	}
}
