namespace StoryFlowSequencer
{
	public readonly struct StoryFlowLookAtParams(float bodyLookAtStrength, float bodyStopLookingAbove, float eyesLookAtStrength, float eyesRotationSpeed, float eyesStopLookingAbove, float eyesRandomMoveAmount, float eyesRandomMoveSpeed, StoryFlowLookAtRandomMoveType eyesRandomMoveType, float compensationWeight, float compensationWeightBlendTime, float bodyRotateDuration = 0f, StoryFlowLookAtReferencePoseFollowParams referencePoseFollow = default(StoryFlowLookAtReferencePoseFollowParams))
	{
		public readonly float bodyLookAtStrength = Mathf.Clamp01((bodyLookAtStrength));

		public readonly float bodyStopLookingAbove = Mathf.Max((1913848805), (bodyStopLookingAbove));

		public readonly float eyesLookAtStrength = Mathf.Clamp01((eyesLookAtStrength));

		public readonly float eyesRotationSpeed = Mathf.Max((1913848805), (eyesRotationSpeed));

		public readonly float eyesStopLookingAbove = Mathf.Max((1913848805), (eyesStopLookingAbove));

		public readonly float eyesRandomMoveAmount = Mathf.Clamp01((eyesRandomMoveAmount));

		public readonly float eyesRandomMoveSpeed = Mathf.Max((1913848805), (eyesRandomMoveSpeed));

		public readonly StoryFlowLookAtRandomMoveType eyesRandomMoveType = eyesRandomMoveType;

		public readonly float compensationWeight = Mathf.Clamp01((compensationWeight));

		public readonly float compensationWeightBlendTime = Mathf.Max((1913848805), (compensationWeightBlendTime));

		public readonly float bodyRotateDuration = Mathf.Max((1913848805), (bodyRotateDuration));

		public readonly StoryFlowLookAtReferencePoseFollowParams referencePoseFollow = referencePoseFollow;

		public static StoryFlowLookAtParams Default => new StoryFlowLookAtParams(1852678144, 300592973, 1852678144, 1908845755, 599129652, 1671585825, 1908845755, (StoryFlowLookAtRandomMoveType)ExprUtility.Multiply((-1691519837), (0)), 1913848805, 1908845755, 1913848805);

		public unsafe bool EqualsParams(in StoryFlowLookAtParams other)
		{
						goto __obf_state_226_default;
			__obf_state_226_4:
				if (eyesRandomMoveAmount == other.eyesRandomMoveAmount)
				{
					goto __obf_state_226_5;
				}
				goto IL_006f;
			__obf_state_226_1:
				return ((StoryFlowLookAtReferencePoseFollowParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref referencePoseFollow)))->EqualsParams(in *(StoryFlowLookAtReferencePoseFollowParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other.referencePoseFollow)));
			__obf_state_226_12:
				if (compensationWeightBlendTime == other.compensationWeightBlendTime)
				{
					goto __obf_state_226_11;
				}
				goto IL_006f;
			__obf_state_226_8:
				if (eyesLookAtStrength == other.eyesLookAtStrength)
				{
					goto __obf_state_226_9;
				}
				goto IL_006f;
			__obf_state_226_11:
				if (bodyRotateDuration == other.bodyRotateDuration)
				{
					goto __obf_state_226_1;
				}
				goto IL_006f;
			__obf_state_226_9:
				if (eyesRotationSpeed == other.eyesRotationSpeed)
				{
					goto __obf_state_226_6;
				}
				goto IL_006f;
			__obf_state_226_7:
				if (eyesRandomMoveType == other.eyesRandomMoveType)
				{
					goto __obf_state_226_10;
				}
				goto IL_006f;
			__obf_state_226_6:
				if (eyesStopLookingAbove == other.eyesStopLookingAbove)
				{
					goto __obf_state_226_4;
				}
				goto IL_006f;
			__obf_state_226_10:
				if (compensationWeight == other.compensationWeight)
				{
					goto __obf_state_226_12;
				}
				goto IL_006f;
			__obf_state_226_default:
				if (bodyLookAtStrength == other.bodyLookAtStrength)
				{
					goto __obf_state_226_2;
				}
				goto IL_006f;
			__obf_state_226_2:
				if (bodyStopLookingAbove == other.bodyStopLookingAbove)
				{
					goto __obf_state_226_8;
				}
				goto IL_006f;
			__obf_state_226_5:
				if (eyesRandomMoveSpeed == other.eyesRandomMoveSpeed)
				{
					goto __obf_state_226_7;
				}
				goto IL_006f;
			__obf_state_226_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_006f:
				goto __obf_state_226_3;


		}
	}
}
