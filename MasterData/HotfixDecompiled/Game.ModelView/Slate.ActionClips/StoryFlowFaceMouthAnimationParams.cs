namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowFaceMouthAnimationParams
	{
		[Tooltip("嘴部 BS 动画；配表 ID 模式从嘴部动画配表下拉选择")]
		public StoryFlowFaceMouthAnimationClipRef animationClipRef = new StoryFlowFaceMouthAnimationClipRef();

		[Tooltip("开启：本 Clip 开始后口型元音取本 Clip 配表行；关闭：沿用之前的元音设置。闭嘴 BS 恒取本 Clip 配表行")]
		public bool syncLipSyncVowels = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}
