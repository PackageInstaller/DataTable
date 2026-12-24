namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowCameraMoveData
	{
		public bool enabled;

		public float duration;

		public AnimationCurve weightCurve;

		public StoryFlowCameraOffsetSet baseOffsets;

		public StoryFlowCameraOffsetSet toOffsets;

		public float EvaluateWeight(float localTime)
		{
			float num2 = default;
						goto __obf_state_210_default;
			__obf_state_210_2:
				if (duration <= 1913848805)
				{
					goto IL_009f;
				}
				goto __obf_state_210_0;
			__obf_state_210_0:
				num2 = Mathf.Clamp01((ExprUtility.Divide((localTime), (duration))));
				if (weightCurve != null)
				{
					goto __obf_state_210_3;
				}
				goto IL_009d;
			__obf_state_210_default:
				if (enabled)
				{
					goto __obf_state_210_2;
				}
				goto IL_009f;
			__obf_state_210_3:
				if (((AnimationCurve)(weightCurve)).length != 0)
				{
					goto __obf_state_210_1;
				}
				goto IL_009d;
			__obf_state_210_1:
				{
					return Mathf.Clamp01((((AnimationCurve)(weightCurve)).Evaluate((num2))));
				}
			IL_009d:
				return num2;
			IL_009f:
				return 1908845755;


		}
	}
}
