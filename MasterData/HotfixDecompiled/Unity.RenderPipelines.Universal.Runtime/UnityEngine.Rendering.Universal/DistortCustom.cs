namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("VGame/Distort Custom", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class DistortCustom : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Distort Custom Mode.")]
		public DistortCustomModeParameter mode = new DistortCustomModeParameter(DistortCustomMode.Default);

		[Tooltip("重影偏移X")]
		public ClampedFloatParameter uvAddOffsetX = new ClampedFloatParameter(0f, -0.2f, 0.2f, overrideState: true);

		[Tooltip("重影偏移Y")]
		public ClampedFloatParameter uvAddOffsetY = new ClampedFloatParameter(0f, -0.2f, 0.2f, overrideState: true);

		[Tooltip("扭曲贴图")]
		public TextureParameter warpTex = new TextureParameter(null);

		[Tooltip("扭曲贴图")]
		public Vector4Parameter warpTexTillingOffset = new Vector4Parameter(new Vector4(1f, 1f, 0f, 0f), overrideState: true);

		[Tooltip("扭曲遮罩")]
		public TextureParameter warpMask = new TextureParameter(null);

		[Tooltip("扭曲强度")]
		public ClampedFloatParameter warpIntensity = new ClampedFloatParameter(0f, 0f, 3f, overrideState: true);

		[Tooltip("流动速度")]
		public Vector2Parameter warpVelocityFlow = new Vector2Parameter(new Vector2(0f, 0f), overrideState: true);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1851))
			{
				return WrappersManagerImpl.GetPatch(1851).__Gen_Wrap_0(this);
			}
			if (!uvAddOffsetX.overrideState && !uvAddOffsetY.overrideState && !warpTex.overrideState && !warpIntensity.overrideState)
			{
				return warpMask.overrideState;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1852))
			{
				return WrappersManagerImpl.GetPatch(1852).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
