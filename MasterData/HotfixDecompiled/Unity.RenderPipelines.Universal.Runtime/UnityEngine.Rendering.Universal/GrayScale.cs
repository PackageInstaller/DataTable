namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("VGame/Gray Scale", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class GrayScale : VolumeComponent, IPostProcessComponent
	{
		public GrayScaleModeParameter mode = new GrayScaleModeParameter(GrayScaleMode.Disable);

		public ClampedFloatParameter ramapMin = new ClampedFloatParameter(1f, 0f, 1f);

		public ClampedFloatParameter ramapMax = new ClampedFloatParameter(0f, 0f, 1f);

		public ClampedFloatParameter screenColour = new ClampedFloatParameter(0f, 0f, 1f);

		public ClampedFloatParameter reverseColor = new ClampedFloatParameter(0f, 0f, 1f);

		public ColorParameter grayScaleColor1 = new ColorParameter(Color.white);

		public ColorParameter grayScaleColor2 = new ColorParameter(Color.black);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1857))
			{
				return WrappersManagerImpl.GetPatch(1857).__Gen_Wrap_0(this);
			}
			return mode.value == GrayScaleMode.Enable;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1858))
			{
				return WrappersManagerImpl.GetPatch(1858).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
