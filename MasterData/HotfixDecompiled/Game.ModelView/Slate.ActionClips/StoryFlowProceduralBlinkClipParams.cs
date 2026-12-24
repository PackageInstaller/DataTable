namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowProceduralBlinkClipParams
	{
		[Tooltip("身体动作切换时补一次眨眼")]
		public bool blinkOnBodySwitch = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("眉眼表情切换时补一次眨眼")]
		public bool blinkOnFaceUpperSwitch = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("看向目标切换时补一次眨眼")]
		public bool blinkOnLookAtTargetSwitch = (byte)(1) != 0;

		[Tooltip("头部角加速度超过常驻配置阈值时补一次眨眼")]
		public bool blinkOnFastHeadRotate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}
