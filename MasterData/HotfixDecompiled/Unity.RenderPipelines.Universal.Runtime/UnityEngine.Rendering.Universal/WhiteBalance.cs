namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/White Balance", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class WhiteBalance : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Sets the white balance to a custom color temperature.")]
		public ClampedFloatParameter temperature = new ClampedFloatParameter(0f, -100f, 100f);

		[Tooltip("Sets the white balance to compensate for a green or magenta tint.")]
		public ClampedFloatParameter tint = new ClampedFloatParameter(0f, -100f, 100f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1881))
			{
				return WrappersManagerImpl.GetPatch(1881).__Gen_Wrap_0(this);
			}
			if (temperature.value == 0f)
			{
				return tint.value != 0f;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1882))
			{
				return WrappersManagerImpl.GetPatch(1882).__Gen_Wrap_0(this);
			}
			return true;
		}
	}
}
