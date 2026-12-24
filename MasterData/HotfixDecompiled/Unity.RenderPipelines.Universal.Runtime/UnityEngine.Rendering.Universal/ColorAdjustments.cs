namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Color Adjustments", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ColorAdjustments : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Adjusts the overall exposure of the scene in EV100. This is applied after HDR effect and right before tonemapping so it won't affect previous effects in the chain.")]
		public FloatParameter postExposure = new FloatParameter(0f);

		[Tooltip("Expands or shrinks the overall range of tonal values.")]
		public ClampedFloatParameter contrast = new ClampedFloatParameter(0f, -100f, 100f);

		[Tooltip("Tint the render by multiplying a color.")]
		public ColorParameter colorFilter = new ColorParameter(Color.white, hdr: true, showAlpha: false, showEyeDropper: true);

		[Tooltip("Shift the hue of all colors.")]
		public ClampedFloatParameter hueShift = new ClampedFloatParameter(0f, -180f, 180f);

		[Tooltip("Pushes the intensity of all colors.")]
		public ClampedFloatParameter saturation = new ClampedFloatParameter(0f, -100f, 100f);

		[Tooltip("特殊处理，用于临时角色对比度修正，后续删除.")]
		public ClampedFloatParameter specialContrast = new ClampedFloatParameter(0f, 0f, 1f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1842))
			{
				return WrappersManagerImpl.GetPatch(1842).__Gen_Wrap_0(this);
			}
			if (postExposure.value == 0f && contrast.value == 0f && !(colorFilter != Color.white) && !(hueShift != 0f) && !(saturation != 0f))
			{
				return specialContrast != 0f;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1843))
			{
				return WrappersManagerImpl.GetPatch(1843).__Gen_Wrap_0(this);
			}
			return true;
		}
	}
}
