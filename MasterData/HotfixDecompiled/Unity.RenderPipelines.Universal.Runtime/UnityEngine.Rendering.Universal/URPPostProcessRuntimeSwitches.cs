namespace UnityEngine.Rendering.Universal
{
	public static class URPPostProcessRuntimeSwitches
	{
		public static bool DepthOfFieldEnabled = true;

		public static bool ApplyTaaSettings(UniversalAdditionalCameraData camData, in TaaSettingsBridge src)
		{
			if (WrappersManagerImpl.IsPatched(2075))
			{
				return WrappersManagerImpl.GetPatch(2075).__Gen_Wrap_674(camData, ref src);
			}
			if (camData == null)
			{
				return false;
			}
			ref TemporalAA.Settings taaSettings = ref camData.taaSettings;
			taaSettings.quality = (TemporalAAQuality)src.quality;
			taaSettings.frameInfluence = src.frameInfluence;
			taaSettings.jitterScale = src.jitterScale;
			taaSettings.mipBias = src.mipBias;
			taaSettings.varianceClampScale = src.varianceClampScale;
			taaSettings.contrastAdaptiveSharpening = src.contrastAdaptiveSharpening;
			return true;
		}

		public static bool TryGetTaaQuality(UniversalAdditionalCameraData camData, out int quality)
		{
			if (WrappersManagerImpl.IsPatched(2077))
			{
				return WrappersManagerImpl.GetPatch(2077).__Gen_Wrap_675(camData, out quality);
			}
			if (camData == null)
			{
				quality = 0;
				return false;
			}
			quality = (int)camData.taaSettings.quality;
			return true;
		}

		public static bool TrySetTaaQuality(UniversalAdditionalCameraData camData, int quality)
		{
			if (WrappersManagerImpl.IsPatched(2078))
			{
				return WrappersManagerImpl.GetPatch(2078).__Gen_Wrap_229(camData, quality);
			}
			if (camData == null)
			{
				return false;
			}
			camData.taaSettings.quality = (TemporalAAQuality)quality;
			return true;
		}
	}
}
