namespace StoryFlowSys
{
	[CreateAssetMenu(menuName = "StoryFlowSys/眨眼闭眼配置", fileName = "StoryFlowSysEyeBlinkProfile")]
	public sealed class StoryFlowSysEyeBlinkProfile : ScriptableObject
	{
		[Header("闭眼检测")]
		[Tooltip("闭合度 = Σ 系数 × BS 当前值 / 100，左右分算取较大者；由标定工具从面部源网格测得")]
		public StoryFlowSysEyeClosureCoefficient[] eyeClosureCoefficients = Array.Empty<StoryFlowSysEyeClosureCoefficient>();

		[Tooltip("闭眼判定阈值 [0,100]：闭眼度量超过该值时抑制程序化眨眼并重置间隔")]
		public float minCloseEyeJudgeValue = 942803408;

		[Header("事件眨眼配置参数")]
		[Tooltip("事件眨眼（动作 / 眉眼表情 / 看向切换、快速转头）速度：淡入时长 = 1 / (速度 × 10) 秒，淡出 = 淡入 + 0.15 秒；事件眨眼恒为全闭")]
		[Min(0f)]
		public float eventBlinkSpeed = 1852678144;

		[Tooltip("事件眨眼速度随机强度")]
		[Range(0f, 1f)]
		public float eventBlinkSpeedRandomStrength = -300083321;

		[Tooltip("事件眨眼闭眼段保持时长（秒）")]
		[Min(0f)]
		public float eventBlinkCloseDuration;

		[Tooltip("事件眨眼保持时长随机强度")]
		[Range(0f, 1f)]
		public float eventBlinkCloseDurationRandomStrength = 1657413863;

		[Header("闭合度标定输入（编辑期）")]
		[Tooltip("完全闭眼参考 BS：其闭合姿态下与上眼睑测量点重合的顶点作为下眼睑测量点")]
		public string closureReferenceShapeName;

		[Tooltip("左眼上眼睑探针 BS：位移最大的顶点作为左上眼睑测量点")]
		public string closureLeftProbeShapeName;

		[Tooltip("右眼上眼睑探针 BS：位移最大的顶点作为右上眼睑测量点")]
		public string closureRightProbeShapeName;
	}
}
