namespace StoryFlowSequencer
{
	public readonly struct StoryFlowFullBodyIKParams(StoryFlowFullBodyIKMode mode, bool useFullBodyIK, bool usePelvisTarget, bool useHandTarget, bool useFootTarget, StoryFlowIKTargetPose pelvis, StoryFlowIKTargetPose leftHand, StoryFlowIKTargetPose rightHand, StoryFlowIKTargetPose leftFoot, StoryFlowIKTargetPose rightFoot, string pelvisBonePath, string leftHandBonePath, string rightHandBonePath, string leftFootBonePath, string rightFootBonePath, StoryFlowIKTargetPose pelvisOffset, StoryFlowIKTargetPose leftHandOffset, StoryFlowIKTargetPose rightHandOffset, StoryFlowIKTargetPose leftFootOffset, StoryFlowIKTargetPose rightFootOffset)
	{
		public readonly StoryFlowFullBodyIKMode mode = mode;

		public readonly bool useFullBodyIK = useFullBodyIK;

		public readonly bool usePelvisTarget = usePelvisTarget;

		public readonly bool useHandTarget = useHandTarget;

		public readonly bool useFootTarget = useFootTarget;

		public readonly StoryFlowIKTargetPose pelvis = pelvis;

		public readonly StoryFlowIKTargetPose leftHand = leftHand;

		public readonly StoryFlowIKTargetPose rightHand = rightHand;

		public readonly StoryFlowIKTargetPose leftFoot = leftFoot;

		public readonly StoryFlowIKTargetPose rightFoot = rightFoot;

		public readonly string pelvisBonePath = pelvisBonePath;

		public readonly string leftHandBonePath = leftHandBonePath;

		public readonly string rightHandBonePath = rightHandBonePath;

		public readonly string leftFootBonePath = leftFootBonePath;

		public readonly string rightFootBonePath = rightFootBonePath;

		public readonly StoryFlowIKTargetPose pelvisOffset = pelvisOffset;

		public readonly StoryFlowIKTargetPose leftHandOffset = leftHandOffset;

		public readonly StoryFlowIKTargetPose rightHandOffset = rightHandOffset;

		public readonly StoryFlowIKTargetPose leftFootOffset = leftFootOffset;

		public readonly StoryFlowIKTargetPose rightFootOffset = rightFootOffset;

		public unsafe bool Equals(StoryFlowFullBodyIKParams other)
		{
						goto __obf_state_224_default;
			__obf_state_224_default:
				if (mode == other.mode)
				{
					goto __obf_state_224_0;
				}
				goto IL_01cb;
			__obf_state_224_18:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rightHand)))->Equals((other.rightHand)))
				{
					goto __obf_state_224_19;
				}
				goto IL_01cb;
			__obf_state_224_1:
				if (rightHandBonePath == other.rightHandBonePath)
				{
					goto __obf_state_224_6;
				}
				goto IL_01cb;
			__obf_state_224_9:
				if (usePelvisTarget == other.usePelvisTarget)
				{
					goto __obf_state_224_11;
				}
				goto IL_01cb;
			__obf_state_224_0:
				if (useFullBodyIK == other.useFullBodyIK)
				{
					goto __obf_state_224_9;
				}
				goto IL_01cb;
			__obf_state_224_2:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref pelvis)))->Equals((other.pelvis)))
				{
					goto __obf_state_224_12;
				}
				goto IL_01cb;
			__obf_state_224_10:
				return ((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rightFootOffset)))->Equals((other.rightFootOffset));
			__obf_state_224_17:
				if (rightFootBonePath == other.rightFootBonePath)
				{
					goto __obf_state_224_3;
				}
				goto IL_01cb;
			__obf_state_224_13:
				if (useFootTarget == other.useFootTarget)
				{
					goto __obf_state_224_2;
				}
				goto IL_01cb;
			__obf_state_224_15:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rightFoot)))->Equals((other.rightFoot)))
				{
					goto __obf_state_224_7;
				}
				goto IL_01cb;
			__obf_state_224_11:
				if (useHandTarget == other.useHandTarget)
				{
					goto __obf_state_224_13;
				}
				goto IL_01cb;
			__obf_state_224_8:
				if (leftHandBonePath == other.leftHandBonePath)
				{
					goto __obf_state_224_1;
				}
				goto IL_01cb;
			__obf_state_224_20:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rightHandOffset)))->Equals((other.rightHandOffset)))
				{
					goto __obf_state_224_14;
				}
				goto IL_01cb;
			__obf_state_224_12:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref leftHand)))->Equals((other.leftHand)))
				{
					goto __obf_state_224_18;
				}
				goto IL_01cb;
			__obf_state_224_6:
				if (leftFootBonePath == other.leftFootBonePath)
				{
					goto __obf_state_224_17;
				}
				goto IL_01cb;
			__obf_state_224_16:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref leftHandOffset)))->Equals((other.leftHandOffset)))
				{
					goto __obf_state_224_20;
				}
				goto IL_01cb;
			__obf_state_224_14:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref leftFootOffset)))->Equals((other.leftFootOffset)))
				{
					goto __obf_state_224_10;
				}
				goto IL_01cb;
			__obf_state_224_19:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref leftFoot)))->Equals((other.leftFoot)))
				{
					goto __obf_state_224_15;
				}
				goto IL_01cb;
			__obf_state_224_7:
				if (pelvisBonePath == other.pelvisBonePath)
				{
					goto __obf_state_224_8;
				}
				goto IL_01cb;
			__obf_state_224_3:
				if (((StoryFlowIKTargetPose*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref pelvisOffset)))->Equals((other.pelvisOffset)))
				{
					goto __obf_state_224_16;
				}
				goto IL_01cb;
			__obf_state_224_4:
				{
					return (byte)(0) != 0;
				}
			IL_01cb:
				goto __obf_state_224_4;


		}
	}
}
