namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Split Toning", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class SplitToning : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("The color to use for shadows.")]
		public ColorParameter shadows = new ColorParameter(Color.grey, hdr: false, showAlpha: false, showEyeDropper: true);

		[Tooltip("The color to use for highlights.")]
		public ColorParameter highlights = new ColorParameter(Color.grey, hdr: false, showAlpha: false, showEyeDropper: true);

		[Tooltip("Balance between the colors in the highlights and shadows.")]
		public ClampedFloatParameter balance = new ClampedFloatParameter(0f, -100f, 100f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1873))
			{
				return WrappersManagerImpl.GetPatch(1873).__Gen_Wrap_0(this);
			}
			if (!(shadows != Color.grey))
			{
				return highlights != Color.grey;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1874))
			{
				return WrappersManagerImpl.GetPatch(1874).__Gen_Wrap_0(this);
			}
			return true;
		}
	}
}
