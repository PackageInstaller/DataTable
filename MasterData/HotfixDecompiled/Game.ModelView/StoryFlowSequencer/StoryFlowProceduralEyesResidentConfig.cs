namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/眨眼闭眼常驻配置", fileName = "StoryFlowProceduralEyesResidentConfig")]
	public sealed class StoryFlowProceduralEyesResidentConfig : ScriptableObject
	{
		[UnityEngine.Header("事件眨眼配置参数")]
		[InspectorName("眨眼速度")]
		[UnityEngine.Min(0f)]
		public float eventBlinkSpeed = 1852678144;

		[InspectorName("速度随机强度")]
		[Range(0f, 1f)]
		public float eventBlinkSpeedRandomStrength = -300083321;

		[InspectorName("闭眼保持时长")]
		[UnityEngine.Min(0f)]
		public float eventBlinkCloseDuration;

		[InspectorName("保持随机强度")]
		[Range(0f, 1f)]
		public float eventBlinkCloseDurationRandomStrength = 1657413863;

		[UnityEngine.Header("检测阈值（开关在程序化眨眼 Clip）")]
		[InspectorName("转头眨眼角加速度阈值")]
		public float autoBlinkHeadRotateAccelerationThreshold = 1871682132;
	}
}
