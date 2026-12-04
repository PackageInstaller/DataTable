using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class ScreenCapture : ScriptableRendererFeature
{
	[Serializable]
	public struct Setting
	{
		public bool enableGlobalTex;
	}

	public class CaptureRenderPass : ScriptableRenderPass
	{
		private class TemplateVolume
		{
			public List<BaseVolume> volumes;

			public int GetActiveCount
			{
				get
				{
					if (volumes != null)
					{
						for (int i = 0; i < volumes.Count; i++)
						{
							if (volumes.get_Item(i).IsActive())
							{
								return 1;
							}
						}
					}
					return 0;
				}
			}

			public int Count => volumes.Count;

			public TemplateVolume()
			{
				volumes = new List<BaseVolume>();
			}

			public void AddVolume(BaseVolume v)
			{
				if (volumes != null)
				{
					if (!volumes.Contains(v))
					{
						volumes.Add(v);
					}
					volumes.Sort((BaseVolume x, BaseVolume y) => -x.Priority.CompareTo(y.Priority));
				}
			}

			public void RemoveVolume(BaseVolume v)
			{
				if (volumes != null)
				{
					if (volumes.Contains(v))
					{
						volumes.Remove(v);
					}
					volumes.Sort((BaseVolume x, BaseVolume y) => -x.Priority.CompareTo(y.Priority));
				}
			}

			public void Sorting()
			{
				volumes.Sort((BaseVolume x, BaseVolume y) => -x.Priority.CompareTo(y.Priority));
			}

			public BaseVolume GetRunningVolume()
			{
				if (volumes == null || volumes.Count < 1)
				{
					return null;
				}
				return volumes.get_Item(0);
			}

			public void Dispose()
			{
				if (volumes != null)
				{
					for (int i = 0; i < volumes.Count; i++)
					{
						volumes.get_Item(i).Disable();
					}
					volumes.Clear();
				}
			}

			public void OnFrameEnd(CommandBuffer cmd)
			{
				GetRunningVolume()?.OnFrameEnd(cmd);
			}
		}

		private ProfilingSampler profiler;

		private string profileTag;

		private const string tempTag = "Temp";

		private string rtId;

		private RenderTargetHandle sourceColor;

		private RenderTargetHandle sourceDepth;

		private RenderTargetHandle template;

		private RenderTexture globalTexture;

		private bool globalTextureFailureLogged;

		private const int SceneViewResizeImmediateThreshold = 64;

		private const int SceneViewResizeStableFrameCount = 2;

		private int pendingSceneViewWidth = -1;

		private int pendingSceneViewHeight = -1;

		private int pendingSceneViewStableFrameCount;

		private int globalTexId = -1;

		private int globalTexelSizeId = -1;

		private Dictionary<Type, TemplateVolume> uberVolumesMap;

		private Dictionary<Type, TemplateVolume> extensionVolumesMap;

		private readonly GameRender.EffectContext effectContext = new GameRender.EffectContext();

		private GameRenderPostProcess.GlobalTextureType globalTexType;

		private string globalTexName = string.Empty;

		public CaptureRenderPass(GameRenderPostProcess.GlobalTextureType setGlobalTexture, RenderPassEvent renderEvnet, string tag)
		{
			renderPassEvent = renderEvnet;
			globalTexType = setGlobalTexture;
			profileTag = tag;
			rtId = profileTag + "Temp";
			profiler = new ProfilingSampler(profileTag);
			uberVolumesMap = new Dictionary<Type, TemplateVolume>();
			extensionVolumesMap = new Dictionary<Type, TemplateVolume>();
			template = default;
			if (globalTexType != GameRenderPostProcess.GlobalTextureType.None)
			{
				globalTexName = GameRenderPostProcess.Instance.GetGlobalTextureName(globalTexType);
				globalTexId = Shader.PropertyToID(globalTexName);
				globalTexelSizeId = Shader.PropertyToID(globalTexName + "_TexelSize");
			}
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			sourceColor = new RenderTargetHandle(renderingData.cameraData.renderer.cameraColorTarget);
			sourceDepth = new RenderTargetHandle(renderingData.cameraData.renderer.cameraDepthTarget);
		}

		private bool IsGlobalTextureDescriptorCompatible(RenderTextureDescriptor descriptor)
		{
			if (globalTexture == null || !globalTexture.IsCreated())
			{
				return false;
			}
			RenderTextureDescriptor descriptor2 = globalTexture.descriptor;
			if (descriptor2.volumeDepth == descriptor.volumeDepth && descriptor2.graphicsFormat == descriptor.graphicsFormat && descriptor2.dimension == descriptor.dimension && descriptor2.vrUsage == descriptor.vrUsage)
			{
				return descriptor2.useDynamicScale == descriptor.useDynamicScale;
			}
			return false;
		}

		private void ResetSceneViewResizeState()
		{
			pendingSceneViewWidth = -1;
			pendingSceneViewHeight = -1;
			pendingSceneViewStableFrameCount = 0;
		}

		private bool ShouldRecreateGlobalTexture(RenderTextureDescriptor descriptor, bool isSceneViewCamera)
		{
			if (!IsGlobalTextureDescriptorCompatible(descriptor))
			{
				ResetSceneViewResizeState();
				return true;
			}
			RenderTextureDescriptor descriptor2 = globalTexture.descriptor;
			if (descriptor2.width == descriptor.width && descriptor2.height == descriptor.height)
			{
				ResetSceneViewResizeState();
				return false;
			}
			if (!isSceneViewCamera)
			{
				ResetSceneViewResizeState();
				return true;
			}
			if (Mathf.Abs(descriptor2.width - descriptor.width) >= 64 || Mathf.Abs(descriptor2.height - descriptor.height) >= 64)
			{
				ResetSceneViewResizeState();
				return true;
			}
			if (pendingSceneViewWidth != descriptor.width || pendingSceneViewHeight != descriptor.height)
			{
				pendingSceneViewWidth = descriptor.width;
				pendingSceneViewHeight = descriptor.height;
				pendingSceneViewStableFrameCount = 1;
				return false;
			}
			pendingSceneViewStableFrameCount++;
			if (pendingSceneViewStableFrameCount < 2)
			{
				return false;
			}
			ResetSceneViewResizeState();
			return true;
		}

		private bool TryPrepareGlobalTexture(ref CameraData cameraData)
		{
			RenderTextureDescriptor simpleCameraTargetDesc = GameRender.GetSimpleCameraTargetDesc(cameraData.cameraTargetDescriptor);
			simpleCameraTargetDesc.depthBufferBits = 0;
			simpleCameraTargetDesc.depthStencilFormat = GraphicsFormat.None;
			simpleCameraTargetDesc.msaaSamples = 1;
			simpleCameraTargetDesc.bindMS = false;
			simpleCameraTargetDesc.useMipMap = false;
			simpleCameraTargetDesc.autoGenerateMips = false;
			if (!ShouldRecreateGlobalTexture(simpleCameraTargetDesc, cameraData.isSceneViewCamera))
			{
				return true;
			}
			RenderTexture renderTexture = TryCreateGlobalTexture(simpleCameraTargetDesc, out var error);
			bool flag = renderTexture == null && globalTexture != null && globalTexture.IsCreated();
			ReleaseGlobalTexture();
			globalTexture = (flag ? TryCreateGlobalTexture(simpleCameraTargetDesc, out error) : renderTexture);
			if (globalTexture != null)
			{
				globalTextureFailureLogged = false;
				return true;
			}
			if (!globalTextureFailureLogged)
			{
				globalTextureFailureLogged = true;
				Debug.LogFormat(LogType.Error, LogOption.NoStacktrace, cameraData.camera, "[ScreenCapture] 跳过全局纹理 Blit：camera={0}, frame={1}, RT={2}, size={3}x{4}, format={5}, reason={6}", cameraData.camera.name, Time.frameCount, globalTexName, simpleCameraTargetDesc.width, simpleCameraTargetDesc.height, simpleCameraTargetDesc.graphicsFormat, error?.Message ?? "Create returned false");
			}
			return false;
		}

		private RenderTexture TryCreateGlobalTexture(RenderTextureDescriptor descriptor, out Exception error)
		{
			error = null;
			RenderTexture renderTexture = null;
			try
			{
				renderTexture = new RenderTexture(descriptor);
				renderTexture.name = globalTexName;
				renderTexture.filterMode = FilterMode.Bilinear;
				renderTexture.wrapMode = TextureWrapMode.Clamp;
				if (renderTexture.Create())
				{
					return renderTexture;
				}
			}
			catch (Exception ex)
			{
				error = ex;
			}
			GameRender.ReleaseRT(renderTexture);
			return null;
		}

		private void ReleaseGlobalTexture()
		{
			ResetSceneViewResizeState();
			if (globalTexId >= 0 && Shader.GetGlobalTexture(globalTexId) == globalTexture)
			{
				Shader.SetGlobalTexture(globalTexId, Texture2D.blackTexture);
				Shader.SetGlobalVector(globalTexelSizeId, Vector4.zero);
			}
			GameRender.ReleaseRT(globalTexture);
			globalTexture = null;
		}

		private bool ContainsVolume(BaseVolume v)
		{
			Type type = v.GetType();
			if (uberVolumesMap.TryGetValue(type, out var value))
			{
				return value.volumes.Contains(v);
			}
			if (extensionVolumesMap.TryGetValue(type, out var value2))
			{
				return value2.volumes.Contains(v);
			}
			return false;
		}

		public void AddVolume(BaseVolume volume)
		{
			if (!ContainsVolume(volume))
			{
				volume.Enable();
				Type type = volume.GetType();
				Dictionary<Type, TemplateVolume> dictionary = (volume.IsUberPost() ? uberVolumesMap : extensionVolumesMap);
				if (!dictionary.ContainsKey(type))
				{
					dictionary.set_Item(type, new TemplateVolume());
				}
				dictionary.get_Item(type).AddVolume(volume);
			}
		}

		public void RemoveVolume(BaseVolume volume)
		{
			if (!ContainsVolume(volume))
			{
				return;
			}
			volume.Disable();
			Type type = volume.GetType();
			Dictionary<Type, TemplateVolume> dictionary = (volume.IsUberPost() ? uberVolumesMap : extensionVolumesMap);
			if (dictionary.TryGetValue(type, out var value))
			{
				value.RemoveVolume(volume);
				if (value.Count < 1)
				{
					dictionary.Remove(type);
				}
			}
		}

		public void UpdatePriority()
		{
			foreach (KeyValuePair<Type, TemplateVolume> item in extensionVolumesMap)
			{
				item.Value.Sorting();
			}
			foreach (KeyValuePair<Type, TemplateVolume> item2 in uberVolumesMap)
			{
				item2.Value.Sorting();
			}
		}

		public BaseVolume GetVolume(Type t)
		{
			if (uberVolumesMap.TryGetValue(t, out var value))
			{
				return value.GetRunningVolume();
			}
			if (extensionVolumesMap.TryGetValue(t, out var value2))
			{
				return value2.GetRunningVolume();
			}
			return null;
		}

		public BaseVolume GetVolume(string t)
		{
			foreach (KeyValuePair<Type, TemplateVolume> item in uberVolumesMap)
			{
				if (item.Key.Name == t)
				{
					return item.Value.GetRunningVolume();
				}
			}
			foreach (KeyValuePair<Type, TemplateVolume> item2 in extensionVolumesMap)
			{
				if (item2.Key.Name == t)
				{
					return item2.Value.GetRunningVolume();
				}
			}
			return null;
		}

		public void Dispose()
		{
			ReleaseGlobalTexture();
			foreach (TemplateVolume value in uberVolumesMap.Values)
			{
				value.Dispose();
			}
			uberVolumesMap.Clear();
			foreach (TemplateVolume value2 in extensionVolumesMap.Values)
			{
				value2.Dispose();
			}
			extensionVolumesMap.Clear();
		}

		private bool DrawUberPost(CommandBuffer cmd, ref RenderingData renderingData, ref GameRender.EffectContext context)
		{
			if (GetVolumesMapCount(uberVolumesMap) < 1)
			{
				return false;
			}
			GameRenderPostProcess.Instance.ClearUberPostParams(cmd, renderingData.postProcessingData.gradingMode == ColorGradingMode.HighDynamicRange, context.descriptor);
			foreach (TemplateVolume value in uberVolumesMap.Values)
			{
				value.GetRunningVolume()?.Execute(cmd, ref context, ref renderingData);
			}
			context.outputFirst = null;
			GameRender.Blit(context, GameRenderPostProcess.Instance.GetUnifromUberMaterial());
			GameRender.Instance.ReleaseTemporaryRT(cmd, Shader.PropertyToID(GameRender.ShaderKeywords.BloomBlurTex));
			return true;
		}

		private bool DrawExtensionPost(CommandBuffer cmd, ref RenderingData renderingData, ref GameRender.EffectContext context, bool executeLast)
		{
			if (GetVolumesMapCount(extensionVolumesMap) < 1)
			{
				return false;
			}
			bool result = false;
			foreach (TemplateVolume value in extensionVolumesMap.Values)
			{
				BaseVolume runningVolume = value.GetRunningVolume();
				if (!(runningVolume == null) && runningVolume.ExecuteLast == executeLast && runningVolume.Execute(cmd, ref context, ref renderingData))
				{
					CoreUtils.Swap(ref context.inputHandle, ref context.outputHandle);
					result = true;
				}
			}
			return result;
		}

		private int GetVolumesMapCount(Dictionary<Type, TemplateVolume> map)
		{
			int num = 0;
			foreach (KeyValuePair<Type, TemplateVolume> item in map)
			{
				num += item.Value.GetActiveCount;
			}
			return num;
		}

		private int GetActiveVolumesCount()
		{
			return GetVolumesMapCount(uberVolumesMap) + GetVolumesMapCount(extensionVolumesMap);
		}

		private void ResetEffectContext(CommandBuffer cmd, RenderTextureDescriptor desc, ScriptableRenderContext render, ref RenderingData renderingData)
		{
			effectContext.type = GameRender.ShaderEffectType.None;
			effectContext.cmd = cmd;
			effectContext.block = null;
			effectContext.initialWidth = 0;
			effectContext.initialHeight = 0;
			effectContext.sourceHandle = sourceColor;
			effectContext.inputHandle = sourceColor;
			effectContext.outputHandle = template;
			effectContext.inputTex = null;
			effectContext.outputFirst = null;
			effectContext.descriptor = desc;
			effectContext.cameraData = renderingData.cameraData;
			effectContext.renderer = render;
		}

		public override void Execute(ScriptableRenderContext render, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(profileTag);
			bool flag = false;
			using (new ProfilingScope(commandBuffer, profiler))
			{
				if (GetActiveVolumesCount() > 0)
				{
					template.Init(rtId);
					RenderTextureDescriptor simpleCameraTargetDesc = GameRender.GetSimpleCameraTargetDesc(renderingData.cameraData.cameraTargetDescriptor);
					commandBuffer.GetTemporaryRT(template.id, simpleCameraTargetDesc);
					flag = true;
					ResetEffectContext(commandBuffer, simpleCameraTargetDesc, render, ref renderingData);
					GameRender.EffectContext context = effectContext;
					bool flag2 = DrawExtensionPost(commandBuffer, ref renderingData, ref context, executeLast: false);
					bool flag3 = DrawUberPost(commandBuffer, ref renderingData, ref context);
					if (flag3)
					{
						CoreUtils.Swap(ref context.inputHandle, ref context.outputHandle);
					}
					bool flag4 = DrawExtensionPost(commandBuffer, ref renderingData, ref context, executeLast: true);
					bool num = flag2 | flag3 | flag4;
					RenderTargetHandle inputHandle = context.inputHandle;
					if (num && inputHandle.id != context.sourceHandle.id)
					{
						commandBuffer.Blit(inputHandle.Identifier(), sourceColor.Identifier());
					}
				}
			}
			bool flag5 = globalTexType != GameRenderPostProcess.GlobalTextureType.None && GameRenderPostProcess.Instance.IsGlobalTextureRequired(globalTexType);
			if (flag5 && TryPrepareGlobalTexture(ref renderingData.cameraData))
			{
				commandBuffer.Blit(sourceColor.Identifier(), globalTexture);
				commandBuffer.SetGlobalTexture(globalTexId, globalTexture);
				commandBuffer.SetGlobalVector(globalTexelSizeId, new Vector4(1f / (float)globalTexture.width, 1f / (float)globalTexture.height, globalTexture.width, globalTexture.height));
			}
			else if (!flag5)
			{
				ReleaseGlobalTexture();
				globalTextureFailureLogged = false;
			}
			if (flag)
			{
				commandBuffer.ReleaseTemporaryRT(template.id);
			}
			commandBuffer.SetRenderTarget(sourceColor.Identifier(), sourceDepth.Identifier());
			render.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			foreach (TemplateVolume value in uberVolumesMap.Values)
			{
				value.OnFrameEnd(commandBuffer);
			}
			foreach (TemplateVolume value2 in extensionVolumesMap.Values)
			{
				value2.OnFrameEnd(commandBuffer);
			}
			render.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}
	}

	public Setting setting;

	private CaptureRenderPass mainCapture;

	private string mainCaptureTag = "mainCapture";

	private CaptureRenderPass mainColorTex;

	private string mainColorTexTag = "mainColorTex";

	private CaptureRenderPass uiCapture;

	private string uiCaptureTag = "uiCapture";

	public override void Create()
	{
		if (isActive)
		{
			if (mainCapture == null)
			{
				GameRenderPostProcess.GlobalTextureType setGlobalTexture = (setting.enableGlobalTex ? GameRenderPostProcess.GlobalTextureType.MainCameraFinal : GameRenderPostProcess.GlobalTextureType.None);
				mainCapture = new CaptureRenderPass(setGlobalTexture, RenderPassEvent.BeforeRenderingPostProcessing, mainCaptureTag);
			}
			if (mainColorTex == null)
			{
				GameRenderPostProcess.GlobalTextureType setGlobalTexture2 = (setting.enableGlobalTex ? GameRenderPostProcess.GlobalTextureType.MainCameraOpaque : GameRenderPostProcess.GlobalTextureType.None);
				mainColorTex = new CaptureRenderPass(setGlobalTexture2, RenderPassEvent.BeforeRenderingTransparents, mainColorTexTag);
			}
			if (uiCapture == null)
			{
				uiCapture = new CaptureRenderPass(GameRenderPostProcess.GlobalTextureType.None, RenderPassEvent.AfterRendering, uiCaptureTag);
			}
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (!GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.Volume))
		{
			return;
		}
		if (GameRender.CameraTagEqual(GameRender.DefaultMainCamera, ref renderingData.cameraData))
		{
			GameRenderPostProcess.Instance.ActivateMainCapture(this, mainCapture);
			if (mainCapture != null)
			{
				renderer.EnqueuePass(mainCapture);
			}
			if (mainColorTex != null)
			{
				renderer.EnqueuePass(mainColorTex);
			}
		}
		if (GameRender.CameraTagEqual(GameRender.DefaultUICamera, ref renderingData.cameraData))
		{
			GameRenderPostProcess.Instance.ActivateUICapture(this, uiCapture);
			if (uiCapture != null)
			{
				renderer.EnqueuePass(uiCapture);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			base.Dispose(disposing);
			GameRenderPostProcess.Instance.ClearCapture(this);
			mainCapture?.Dispose();
			mainCapture = null;
			mainColorTex?.Dispose();
			mainColorTex = null;
			uiCapture?.Dispose();
			uiCapture = null;
		}
	}
}
