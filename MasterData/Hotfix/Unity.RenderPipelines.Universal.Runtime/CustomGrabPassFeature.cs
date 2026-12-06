using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CustomGrabPassFeature : ScriptableRendererFeature
{
	public class CircleWaveRenderPass : ScriptableRenderPass
	{
		private List<CustomVolumeComponent> volumeComponents;

		private List<int> activeComponents;

		private string profilerTag;

		private List<ProfilingSampler> profilingSamplers;

		private RenderTextureDescriptor? rtDescriptor;

		private static readonly int tempRT0Id = Shader.PropertyToID("_TempRT0");

		public CircleWaveRenderPass(string profilerTag, List<CustomVolumeComponent> volumeComponents)
		{
			this.profilerTag = profilerTag;
			this.volumeComponents = volumeComponents;
			activeComponents = new List<int>(2);
			profilingSamplers = ((IEnumerable<CustomVolumeComponent>)volumeComponents).Select((Func<CustomVolumeComponent, ProfilingSampler>)((CustomVolumeComponent c) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_0007: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			})).ToList();
		}

		public void SetNewPass(List<CustomVolumeComponent> volumeComponents)
		{
			this.volumeComponents = volumeComponents;
			activeComponents.Clear();
			profilingSamplers = ((IEnumerable<CustomVolumeComponent>)volumeComponents).Select((Func<CustomVolumeComponent, ProfilingSampler>)((CustomVolumeComponent c) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_0007: ldarg 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			})).ToList();
		}

		private RenderTextureDescriptor InitRTDescriptor(RenderTextureDescriptor cameraTextureDescriptor)
		{
			RenderTextureDescriptor result = cameraTextureDescriptor;
			result.colorFormat = RenderTextureFormat.RGB111110Float;
			result.depthBufferBits = 0;
			return result;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			rtDescriptor = InitRTDescriptor(cameraTextureDescriptor);
			SetupComponents();
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int count = activeComponents.Count;
			if (count == 0)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get(profilerTag);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			commandBuffer.GetTemporaryRT(tempRT0Id, rtDescriptor.Value, FilterMode.Bilinear);
			if (count == 1)
			{
				int index = activeComponents.get_Item(0);
				using (new ProfilingScope(commandBuffer, profilingSamplers.get_Item(index)))
				{
					if (volumeComponents.get_Item(index).Render(commandBuffer, ref renderingData, ScriptableRenderer.GetActiveColorAttachments()[0], tempRT0Id))
					{
						commandBuffer.Blit(tempRT0Id, RenderTargetHandle.CameraTarget.Identifier());
					}
				}
			}
			else
			{
				int index2 = activeComponents.get_Item(0);
				using (new ProfilingScope(commandBuffer, profilingSamplers.get_Item(index2)))
				{
					volumeComponents.get_Item(index2).Render(commandBuffer, ref renderingData, ScriptableRenderer.GetActiveColorAttachments()[0], tempRT0Id);
				}
				index2 = activeComponents.get_Item(1);
				using (new ProfilingScope(commandBuffer, profilingSamplers.get_Item(index2)))
				{
					volumeComponents.get_Item(index2).Render(commandBuffer, ref renderingData, tempRT0Id, RenderTargetHandle.CameraTarget.Identifier());
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public bool SetupComponents()
		{
			activeComponents.Clear();
			for (int i = 0; i < 2; i++)
			{
				volumeComponents.get_Item(i).Setup();
				if (volumeComponents.get_Item(i).IsActive())
				{
					activeComponents.Add(i);
				}
			}
			return activeComponents.Count != 0;
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			base.FrameCleanup(cmd);
			cmd.ReleaseTemporaryRT(tempRT0Id);
		}

		public void Release()
		{
			foreach (CustomVolumeComponent volumeComponent in volumeComponents)
			{
				volumeComponent.Dispose();
			}
			volumeComponents.Clear();
			activeComponents.Clear();
		}
	}

	[Serializable]
	public class Setting
	{
		public string textureName = "_ScreenGrabTexture";

		public RenderPassEvent passEvent = RenderPassEvent.AfterRenderingTransparents;
	}

	public enum Quality
	{
		High = 1,
		Medium,
		Low
	}

	private class GrabPass : ScriptableRenderPass
	{
		private Setting setting;

		private RenderTextureDescriptor? rtDescriptor;

		private static readonly int tempRTPropertyId = Shader.PropertyToID("_TempRT");

		private ProfilingSampler sampler;

		public GrabPass(Setting setting)
		{
			this.setting = setting;
			sampler = new ProfilingSampler("Draw " + setting.textureName);
		}

		private RenderTextureDescriptor InitRTDescriptor(RenderTextureDescriptor cameraTextureDescriptor)
		{
			RenderTextureDescriptor result = cameraTextureDescriptor;
			result.colorFormat = RenderTextureFormat.RGB111110Float;
			result.msaaSamples = 1;
			result.depthBufferBits = 0;
			return result;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			rtDescriptor = InitRTDescriptor(cameraTextureDescriptor);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (((renderer is ForwardRenderer) ? (renderer as ForwardRenderer) : null) == null || (!DebugForceEnable && !GrabOneFrameEnable && !EnableGrabPass) || !rtDescriptor.HasValue || renderingData.cameraData.isSceneViewCamera)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("Draw " + setting.textureName + " Cmd");
			if (GrabOneFrameEnable)
			{
				if (rtDescriptor.Value.height != rtDescriptor.Value.width)
				{
					if (GrabTexture == null)
					{
						GrabTexture = new RenderTexture(rtDescriptor.Value);
					}
					else if (GrabTexture.height != rtDescriptor.Value.height || GrabTexture.width != rtDescriptor.Value.width)
					{
						GrabTexture.Release();
						GrabTexture = new RenderTexture(rtDescriptor.Value);
					}
					using (ProfilingScope profilingScope = new ProfilingScope(commandBuffer, sampler))
					{
						commandBuffer.Blit(ScriptableRenderer.GetActiveColorAttachments()[0], GrabTexture);
						commandBuffer.SetGlobalTexture(setting.textureName, GrabTexture);
						profilingScope.Dispose();
					}
					GrabOneFrameEnable = false;
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
					CommandBufferPool.Release(commandBuffer);
				}
			}
			else
			{
				using (ProfilingScope profilingScope2 = new ProfilingScope(commandBuffer, sampler))
				{
					commandBuffer.GetTemporaryRT(tempRTPropertyId, rtDescriptor.Value, FilterMode.Bilinear);
					commandBuffer.Blit(ScriptableRenderer.GetActiveColorAttachments()[0], tempRTPropertyId);
					commandBuffer.SetGlobalTexture(setting.textureName, tempRTPropertyId);
					profilingScope2.Dispose();
				}
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				CommandBufferPool.Release(commandBuffer);
				DrawingSettings drawingSettings = CreateDrawingSettings(new ShaderTagId("Desaturate"), ref renderingData, SortingCriteria.CommonTransparent);
				FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.transparent);
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			base.FrameCleanup(cmd);
			cmd.ReleaseTemporaryRT(tempRTPropertyId);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public VolumeStack stack;

		public _003C_003Ec__DisplayClass11_0()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003Cset_SetNeedAddEffectPasses_003Eb__0(Type t)
		{
			if (t.IsSubclassOf(typeof(CustomVolumeComponent)))
			{
				return stack.GetComponent(t) != null;
			}
			return false;
		}

		internal CustomVolumeComponent _003Cset_SetNeedAddEffectPasses_003Eb__1(Type t)
		{
			return stack.GetComponent(t) as CustomVolumeComponent;
		}
	}

	private static int DesaturateCounter;

	public static bool DebugForceEnable;

	public static bool GrabOneFrameEnable;

	private static CircleWaveRenderPass mEffectPass;

	private static bool m_NeedAddEffectPasses;

	public static RenderTexture GrabTexture;

	public Setting settings = new Setting();

	private GrabPass mBlitPass;

	private static bool EnableGrabPass => DesaturateCounter == 1;

	public static bool SetNeedAddEffectPasses
	{
		set
		{
			if (!m_NeedAddEffectPasses & value)
			{
				_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass11_0();
				CS_0024_003C_003E8__locals3.stack = VolumeManager.instance.stack;
				List<CustomVolumeComponent> list = (from t in VolumeManager.instance.baseComponentTypes
					where t.IsSubclassOf(typeof(CustomVolumeComponent)) && CS_0024_003C_003E8__locals3.stack.GetComponent(t) != null
					select CS_0024_003C_003E8__locals3.stack.GetComponent(t) as CustomVolumeComponent).ToList();
				if (list.Count != 2)
				{
					return;
				}
				if (mEffectPass == null)
				{
					mEffectPass = new CircleWaveRenderPass("MiniHocodeEffect after PostProcess", list);
					mEffectPass.renderPassEvent = (RenderPassEvent)601;
				}
				else
				{
					mEffectPass.SetNewPass(list);
				}
				m_NeedAddEffectPasses = value;
			}
			if (m_NeedAddEffectPasses && !value)
			{
				mEffectPass.Release();
				mEffectPass = null;
				m_NeedAddEffectPasses = value;
			}
		}
	}

	public static void DesaturateIncrease()
	{
		DesaturateCounter++;
	}

	public static void DesaturateDecrease()
	{
		DesaturateCounter--;
		if (DesaturateCounter < 0)
		{
			DesaturateCounter = 0;
		}
	}

	public static void DesaturateReset()
	{
		DesaturateCounter = 0;
	}

	public override void Create()
	{
		mBlitPass = new GrabPass(settings)
		{
			renderPassEvent = settings.passEvent
		};
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		renderer.EnqueuePass(mBlitPass);
		if (m_NeedAddEffectPasses && renderingData.cameraData.postProcessEnabled)
		{
			renderer.EnqueuePass(mEffectPass);
		}
	}

	public static void ReleaseTexture()
	{
		GrabTexture.Release();
		GrabTexture = null;
	}
}
