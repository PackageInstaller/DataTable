namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("VGame/ScreenTexture", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ScreenTexture : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("图1")]
		public TextureParameter AddTex1 = new TextureParameter(null);

		[Tooltip("图1方块随机种子")]
		public ClampedFloatParameter RandomSeed01 = new ClampedFloatParameter(1f, 1f, 20f);

		[Tooltip("图1颜色")]
		public ColorParameter Tex1Color = new ColorParameter(Color.white, hdr: true, showAlpha: true, showEyeDropper: true);

		[Tooltip("图1混合模式(0:相乘,1:相加)")]
		public ClampedFloatParameter BlendMode1 = new ClampedFloatParameter(1f, 0f, 1f);

		[Tooltip("图1随机方块变化速度")]
		public ClampedFloatParameter BlockSpeed1 = new ClampedFloatParameter(1f, -5f, 5f);

		[Tooltip("图1随机方块大小")]
		public ClampedFloatParameter BlockSize = new ClampedFloatParameter(0f, 0f, 30f);

		[Tooltip("图1随机方块偏移")]
		public ClampedFloatParameter BlockOffset1 = new ClampedFloatParameter(0.5f, -5f, 5f);

		[Tooltip("图2")]
		public TextureParameter AddTex2 = new TextureParameter(null);

		[Tooltip("图2方块随机种子")]
		public ClampedFloatParameter RandomSeed02 = new ClampedFloatParameter(1f, 1f, 20f);

		[Tooltip("图2颜色")]
		public ColorParameter Tex2Color = new ColorParameter(Color.white, hdr: true, showAlpha: true, showEyeDropper: true);

		[Tooltip("图2混合模式(0:相乘,1:相加)")]
		public ClampedFloatParameter BlendMode2 = new ClampedFloatParameter(1f, 0f, 1f);

		[Tooltip("图2随机方块变化速度")]
		public ClampedFloatParameter BlockSpeed2 = new ClampedFloatParameter(1f, -5f, 5f);

		[Tooltip("图2随机方块大小")]
		public ClampedFloatParameter BlockSize2 = new ClampedFloatParameter(0f, 0f, 30f);

		[Tooltip("图2随机方块偏移")]
		public ClampedFloatParameter BlockOffset2 = new ClampedFloatParameter(0.3f, -5f, 5f);

		[Tooltip("色差方块随机种子")]
		public ClampedFloatParameter RandomSeed03 = new ClampedFloatParameter(1f, 1f, 20f);

		[Tooltip("RGB色差强度")]
		public ClampedFloatParameter RGBOffset = new ClampedFloatParameter(0f, 0f, 0.1f);

		[Tooltip("方块变化速度")]
		public ClampedFloatParameter BlockRGBSpeed = new ClampedFloatParameter(1f, -5f, 5f);

		[Tooltip("方块大小")]
		public ClampedFloatParameter BlockRGBSize = new ClampedFloatParameter(0f, 0f, 30f);

		[Tooltip("方块偏移")]
		public ClampedFloatParameter BlockRGBOffset = new ClampedFloatParameter(0.7f, -5f, 5f);

		[Tooltip("故障线条随机种子")]
		public ClampedFloatParameter RandomSeed04 = new ClampedFloatParameter(1f, 1f, 20f);

		[Tooltip("故障线条变化速度")]
		public ClampedFloatParameter LinesSpeed = new ClampedFloatParameter(0.5f, -5f, 5f);

		[Tooltip("故障线条宽度")]
		public ClampedFloatParameter LinesWidth = new ClampedFloatParameter(2f, 0f, 20f);

		[Tooltip("故障线条数量")]
		public ClampedFloatParameter LinesAmount = new ClampedFloatParameter(0f, 0f, 10f);

		[Tooltip("故障线条偏移强度")]
		public ClampedFloatParameter LinesOffset = new ClampedFloatParameter(0.05f, -0.1f, 0.1f);

		[Tooltip("顿帧效果")]
		public ClampedIntParameter FrameRate = new ClampedIntParameter(5, 1, 100);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1869))
			{
				return WrappersManagerImpl.GetPatch(1869).__Gen_Wrap_0(this);
			}
			if (!RGBOffset.overrideState && !LinesAmount.overrideState && !BlockSize.overrideState && !BlockSize2.overrideState && !BlockRGBSize.overrideState)
			{
				return false;
			}
			if (!(RGBOffset.value > 0f) && !(LinesAmount.value > 0f) && !(BlockSize.value > 0f) && !(BlockSize2.value > 0f))
			{
				return BlockRGBSize.value > 0f;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1870))
			{
				return WrappersManagerImpl.GetPatch(1870).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
