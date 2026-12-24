namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("VGame/Glitch", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class Glitch : VolumeComponent, IPostProcessComponent
	{
		public GlitchJitterDirectionParameter jitterDirection = new GlitchJitterDirectionParameter(GlitchJitterDirection.Horizontal);

		public ClampedFloatParameter jitterIntensity = new ClampedFloatParameter(0.1f, 0f, 1f);

		public ClampedFloatParameter jitterFrequency = new ClampedFloatParameter(1f, 0f, 25f);

		public ClampedFloatParameter jitterAmount = new ClampedFloatParameter(0.005f, 0f, 0.01f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1855))
			{
				return WrappersManagerImpl.GetPatch(1855).__Gen_Wrap_0(this);
			}
			if (jitterIntensity.overrideState)
			{
				return jitterIntensity.value > 0f;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1856))
			{
				return WrappersManagerImpl.GetPatch(1856).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
