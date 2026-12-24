namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("VGame/RGB Split Glitch", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class RGBSplitGlitch : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("glitch offset.(颜色偏移)")]
		public ClampedFloatParameter maxDisplace = new ClampedFloatParameter(0f, 0f, 5f, overrideState: true);

		[Tooltip("glitch speed (抖动速度)")]
		public ClampedFloatParameter speed = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);

		[Tooltip("influence scope (只有错误图块区域影响颜色偏移).")]
		public ClampedFloatParameter scope = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);

		[Tooltip("block size (错误图块数量, 数量越多图块越小).")]
		public ClampedFloatParameter density = new ClampedFloatParameter(0f, 0f, 5f, overrideState: true);

		[Tooltip("line speed (线条滚动速度).")]
		public ClampedFloatParameter lineSpeed = new ClampedFloatParameter(0.5f, -3f, 3f, overrideState: true);

		[Tooltip("line width (线条宽度, 数值越大线条越细).")]
		public ClampedFloatParameter lineWidth = new ClampedFloatParameter(0f, 0f, 10f, overrideState: true);

		[Tooltip("line distance (偏移距离).")]
		public ClampedFloatParameter lineDistance = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);

		[Tooltip("line scope (线条生成范围).")]
		public ClampedFloatParameter lineScope = new ClampedFloatParameter(1f, -0.01f, 1f, overrideState: true);

		[Tooltip("mask scope (线条范围移动).")]
		public ClampedFloatParameter maskScope = new ClampedFloatParameter(0.5f, 0f, 0.5f, overrideState: true);

		[Tooltip("min Width (最小线条宽度).")]
		public ClampedFloatParameter minWidth = new ClampedFloatParameter(0f, 0f, 0.5f, overrideState: true);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1867))
			{
				return WrappersManagerImpl.GetPatch(1867).__Gen_Wrap_0(this);
			}
			return density.overrideState;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1868))
			{
				return WrappersManagerImpl.GetPatch(1868).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
