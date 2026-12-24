namespace UnityEngine.Rendering.Universal
{
	internal static class RenderingLayerUtils
	{
		public enum Event
		{
			DepthNormalPrePass,
			Opaque
		}

		public enum MaskSize
		{
			Bits8,
			Bits16,
			Bits24,
			Bits32
		}

		public static void CombineRendererEvents(bool isDeferred, int msaaSampleCount, Event rendererEvent, ref Event combinedEvent)
		{
			if (WrappersManagerImpl.IsPatched(2187))
			{
				WrappersManagerImpl.GetPatch(2187).__Gen_Wrap_699(isDeferred, msaaSampleCount, rendererEvent, ref combinedEvent);
			}
			else if (msaaSampleCount > 1 && !isDeferred)
			{
				combinedEvent = Event.DepthNormalPrePass;
			}
			else
			{
				combinedEvent = Combine(combinedEvent, rendererEvent);
			}
		}

		[IDTag(0)]
		public static bool RequireRenderingLayers(UniversalRendererData universalRendererData, int msaaSampleCount, out Event combinedEvent, out MaskSize combinedMaskSize)
		{
			if (WrappersManagerImpl.IsPatched(2189))
			{
				return WrappersManagerImpl.GetPatch(2189).__Gen_Wrap_702(universalRendererData, msaaSampleCount, out combinedEvent, out combinedMaskSize);
			}
			combinedEvent = Event.Opaque;
			combinedMaskSize = MaskSize.Bits8;
			bool flag = universalRendererData.renderingMode == RenderingMode.Deferred;
			bool flag2 = false;
			foreach (ScriptableRendererFeature rendererFeature in universalRendererData.rendererFeatures)
			{
				if (rendererFeature.isActive)
				{
					flag2 |= rendererFeature.RequireRenderingLayers(flag, universalRendererData.accurateGbufferNormals, out var atEvent, out var maskSize);
					combinedEvent = Combine(combinedEvent, atEvent);
					combinedMaskSize = Combine(combinedMaskSize, maskSize);
				}
			}
			if (msaaSampleCount > 1 && combinedEvent == Event.Opaque && !flag)
			{
				combinedEvent = Event.DepthNormalPrePass;
			}
			if ((bool)UniversalRenderPipelineGlobalSettings.instance)
			{
				MaskSize maskSize2 = GetMaskSize(UniversalRenderPipelineGlobalSettings.instance.renderingLayerMaskNames.Length);
				combinedMaskSize = Combine(combinedMaskSize, maskSize2);
			}
			return flag2;
		}

		[IDTag(1)]
		public static bool RequireRenderingLayers(UniversalRenderer universalRenderer, List<ScriptableRendererFeature> rendererFeatures, int msaaSampleCount, out Event combinedEvent, out MaskSize combinedMaskSize)
		{
			if (WrappersManagerImpl.IsPatched(2194))
			{
				return WrappersManagerImpl.GetPatch(2194).__Gen_Wrap_703(universalRenderer, rendererFeatures, msaaSampleCount, out combinedEvent, out combinedMaskSize);
			}
			combinedEvent = Event.Opaque;
			combinedMaskSize = MaskSize.Bits8;
			bool isDeferred = universalRenderer.renderingModeActual == RenderingMode.Deferred;
			bool flag = false;
			foreach (ScriptableRendererFeature rendererFeature in rendererFeatures)
			{
				if (rendererFeature.isActive)
				{
					flag |= rendererFeature.RequireRenderingLayers(isDeferred, universalRenderer.accurateGbufferNormals, out var atEvent, out var maskSize);
					combinedEvent = Combine(combinedEvent, atEvent);
					combinedMaskSize = Combine(combinedMaskSize, maskSize);
				}
			}
			if (msaaSampleCount > 1 && combinedEvent == Event.Opaque)
			{
				combinedEvent = Event.DepthNormalPrePass;
			}
			if ((bool)UniversalRenderPipelineGlobalSettings.instance)
			{
				MaskSize maskSize2 = GetMaskSize(UniversalRenderPipelineGlobalSettings.instance.renderingLayerMaskNames.Length);
				combinedMaskSize = Combine(combinedMaskSize, maskSize2);
			}
			return flag;
		}

		public static void SetupProperties(CommandBuffer cmd, MaskSize maskSize)
		{
			if (WrappersManagerImpl.IsPatched(2195))
			{
				WrappersManagerImpl.GetPatch(2195).__Gen_Wrap_705(cmd, maskSize);
				return;
			}
			int bits = GetBits(maskSize);
			uint num = ((bits != 32) ? ((uint)((1 << bits) - 1)) : uint.MaxValue);
			float value = math.rcp(num);
			cmd.SetGlobalInt(ShaderPropertyId.renderingLayerMaxInt, (int)num);
			cmd.SetGlobalFloat(ShaderPropertyId.renderingLayerRcpMaxInt, value);
		}

		public static GraphicsFormat GetFormat(MaskSize maskSize)
		{
			if (WrappersManagerImpl.IsPatched(2197))
			{
				return WrappersManagerImpl.GetPatch(2197).__Gen_Wrap_706(maskSize);
			}
			switch (maskSize)
			{
			case MaskSize.Bits8:
				return GraphicsFormat.R8_UNorm;
			case MaskSize.Bits16:
				return GraphicsFormat.R16_UNorm;
			case MaskSize.Bits24:
			case MaskSize.Bits32:
				return GraphicsFormat.R32_SFloat;
			default:
				throw new NotImplementedException();
			}
		}

		public static uint ToValidRenderingLayers(uint renderingLayers)
		{
			if (WrappersManagerImpl.IsPatched(1531))
			{
				return WrappersManagerImpl.GetPatch(1531).__Gen_Wrap_462(renderingLayers);
			}
			if ((bool)UniversalRenderPipelineGlobalSettings.instance)
			{
				return UniversalRenderPipelineGlobalSettings.instance.validRenderingLayers & renderingLayers;
			}
			return renderingLayers;
		}

		private static MaskSize GetMaskSize(int bits)
		{
			if (WrappersManagerImpl.IsPatched(2193))
			{
				return WrappersManagerImpl.GetPatch(2193).__Gen_Wrap_701(bits);
			}
			return ((bits + 7) / 8) switch
			{
				0 => MaskSize.Bits8, 
				1 => MaskSize.Bits8, 
				2 => MaskSize.Bits16, 
				3 => MaskSize.Bits24, 
				4 => MaskSize.Bits32, 
				_ => MaskSize.Bits32, 
			};
		}

		private static int GetBits(MaskSize maskSize)
		{
			if (WrappersManagerImpl.IsPatched(2196))
			{
				return WrappersManagerImpl.GetPatch(2196).__Gen_Wrap_704(maskSize);
			}
			return maskSize switch
			{
				MaskSize.Bits8 => 8, 
				MaskSize.Bits16 => 16, 
				MaskSize.Bits24 => 24, 
				MaskSize.Bits32 => 32, 
				_ => throw new NotImplementedException(), 
			};
		}

		[IDTag(0)]
		private static Event Combine(Event a, Event b)
		{
			if (WrappersManagerImpl.IsPatched(2188))
			{
				return WrappersManagerImpl.GetPatch(2188).__Gen_Wrap_698(a, b);
			}
			return (Event)Mathf.Min((int)a, (int)b);
		}

		[IDTag(1)]
		private static MaskSize Combine(MaskSize a, MaskSize b)
		{
			if (WrappersManagerImpl.IsPatched(2192))
			{
				return WrappersManagerImpl.GetPatch(2192).__Gen_Wrap_700(a, b);
			}
			return (MaskSize)Mathf.Max((int)a, (int)b);
		}
	}
}
