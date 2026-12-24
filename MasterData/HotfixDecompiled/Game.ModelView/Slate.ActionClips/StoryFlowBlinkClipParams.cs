namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowBlinkClipParams
	{
		[Tooltip("眨眼频率（次/秒），间隔 = 1 / 频率再随机浮动")]
		public float blinkFrequency = -1719887780;

		[Tooltip("实际频率在基础值 ± 强度范围内随机，避免机械等间隔")]
		[Range(0f, 1f)]
		public float blinkFrequencyRandomStrength = -1530698754;

		[Tooltip("单次眨眼的包络速率（包络时长 = 1 / (速度 × 10) 秒）")]
		public float blinkSpeed = 1852678144;

		[Tooltip("实际速度在基础值 ± 强度范围内随机")]
		[Range(0f, 1f)]
		public float blinkSpeedRandomStrength = -300083321;

		[Tooltip("单次眨眼闭眼段的保持时长（秒）")]
		public float closeDuration;

		[Tooltip("实际保持时长在基础值 ± 强度范围内随机")]
		[Range(0f, 1f)]
		public float closeDurationRandomStrength = 1657413863;
	}
}
