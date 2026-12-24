namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandCorrectionParams(StoryFlowHandIKControlType controlType, Vector3 breastCenterOffset, float breastRadius, Vector3 waistCenterOffset, float waistRadius, Vector3 skirtCenterOffset, float skirtRadius, Vector3 leftHandOffset, float leftElbowTarget, Vector3 rightHandOffset, float rightElbowTarget)
	{
		public readonly StoryFlowHandIKControlType controlType = controlType;

		public readonly Vector3 breastCenterOffset = breastCenterOffset;

		public readonly float breastRadius = breastRadius;

		public readonly Vector3 waistCenterOffset = waistCenterOffset;

		public readonly float waistRadius = waistRadius;

		public readonly Vector3 skirtCenterOffset = skirtCenterOffset;

		public readonly float skirtRadius = skirtRadius;

		public readonly Vector3 leftHandOffset = leftHandOffset;

		public readonly float leftElbowTarget = leftElbowTarget;

		public readonly Vector3 rightHandOffset = rightHandOffset;

		public readonly float rightElbowTarget = rightElbowTarget;

		public bool Equals(StoryFlowHandCorrectionParams other)
		{
						goto __obf_state_223_default;
			__obf_state_223_default:
				if (controlType == other.controlType)
				{
					goto __obf_state_223_1;
				}
				goto IL_0106;
			__obf_state_223_4:
				if ((waistCenterOffset) == (other.waistCenterOffset))
				{
					goto __obf_state_223_0;
				}
				goto IL_0106;
			__obf_state_223_6:
				if (Mathf.Approximately((leftElbowTarget), (other.leftElbowTarget)))
				{
					goto __obf_state_223_11;
				}
				goto IL_0106;
			__obf_state_223_10:
				if ((leftHandOffset) == (other.leftHandOffset))
				{
					goto __obf_state_223_6;
				}
				goto IL_0106;
			__obf_state_223_1:
				if ((breastCenterOffset) == (other.breastCenterOffset))
				{
					goto __obf_state_223_2;
				}
				goto IL_0106;
			__obf_state_223_11:
				if ((rightHandOffset) == (other.rightHandOffset))
				{
					goto __obf_state_223_7;
				}
				goto IL_0106;
			__obf_state_223_8:
				if (Mathf.Approximately((skirtRadius), (other.skirtRadius)))
				{
					goto __obf_state_223_10;
				}
				goto IL_0106;
			__obf_state_223_3:
				if ((skirtCenterOffset) == (other.skirtCenterOffset))
				{
					goto __obf_state_223_8;
				}
				goto IL_0106;
			__obf_state_223_7:
				return Mathf.Approximately((rightElbowTarget), (other.rightElbowTarget));
			__obf_state_223_0:
				if (Mathf.Approximately((waistRadius), (other.waistRadius)))
				{
					goto __obf_state_223_3;
				}
				goto IL_0106;
			__obf_state_223_2:
				if (Mathf.Approximately((breastRadius), (other.breastRadius)))
				{
					goto __obf_state_223_4;
				}
				goto IL_0106;
			__obf_state_223_9:
				{
					return (byte)(0) != 0;
				}
			IL_0106:
				goto __obf_state_223_9;


		}
	}
}
