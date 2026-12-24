namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Motion Blur", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class MotionBlur : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("The motion blur technique to use. If you don't need object motion blur, CameraOnly will result in better performance.")]
		public MotionBlurModeParameter mode = new MotionBlurModeParameter(MotionBlurMode.CameraOnly);

		[Tooltip("The quality of the effect. Lower presets will result in better performance at the expense of visual quality.")]
		public MotionBlurQualityParameter quality = new MotionBlurQualityParameter(MotionBlurQuality.Low);

		[Tooltip("The strength of the motion blur filter. Acts as a multiplier for velocities.")]
		public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("Sets the maximum length, as a fraction of the screen's full resolution, that the velocity resulting from Camera rotation can have. Lower values will improve performance.")]
		public ClampedFloatParameter clamp = new ClampedFloatParameter(0.05f, 0f, 0.2f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1863))
			{
				return WrappersManagerImpl.GetPatch(1863).__Gen_Wrap_0(this);
			}
			if (intensity.value > 0f)
			{
				return mode.value == MotionBlurMode.CameraOnly;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1864))
			{
				return WrappersManagerImpl.GetPatch(1864).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
