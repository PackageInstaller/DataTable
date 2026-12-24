namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowCloseClipParams
	{
		[Tooltip("完全闭眼（覆写层）/ 半闭眼（直写路径）/ 自定义闭眼资产")]
		public StoryFlowCloseKind closeKind;

		[Tooltip("自定义闭眼姿态动画（闭眼类型为自定义资产时生效）；曲线只应含眼部 BS")]
		public AnimationClip customClip;

		[Tooltip("自定义动画的固定姿态采样时间点（秒）")]
		[Range(0f, 60f)]
		public float customFrameTime;

		[Tooltip("半闭眼的闭眼程度（闭眼类型为半闭眼时生效），0.5 即半闭")]
		[Range(0f, 1f)]
		public float halfCloseDegree = 1908845755;
	}
}
