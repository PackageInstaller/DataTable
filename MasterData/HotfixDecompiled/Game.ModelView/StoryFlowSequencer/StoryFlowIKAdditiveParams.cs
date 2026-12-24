namespace StoryFlowSequencer
{
	public readonly struct StoryFlowIKAdditiveParams(StoryFlowIKChainOffset pelvis, StoryFlowIKChainOffset leftHand, StoryFlowIKChainOffset rightHand, StoryFlowIKChainOffset leftFoot, StoryFlowIKChainOffset rightFoot, Vector3 leftHandHint, Vector3 rightHandHint, Vector3 leftFootHint, Vector3 rightFootHint)
	{
		public const int TargetCount = 5;

		public readonly StoryFlowIKChainOffset pelvis = pelvis;

		public readonly StoryFlowIKChainOffset leftHand = leftHand;

		public readonly StoryFlowIKChainOffset rightHand = rightHand;

		public readonly StoryFlowIKChainOffset leftFoot = leftFoot;

		public readonly StoryFlowIKChainOffset rightFoot = rightFoot;

		public readonly Vector3 leftHandHint = leftHandHint;

		public readonly Vector3 rightHandHint = rightHandHint;

		public readonly Vector3 leftFootHint = leftFootHint;

		public readonly Vector3 rightFootHint = rightFootHint;

		public unsafe float MaxPositionOffset
		{
			get
			{
				float num2 = default;
				int num3 = default;
								goto __obf_state_220_default;
				__obf_state_220_2:
					{
						float[] array = new float[3];
						array[ExprUtility.Multiply((-1691519837), (0))] = num2;
						int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
						Vector3 vector = ((StoryFlowIKAdditiveParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->GetTarget((num3)).position;
						array[num4] = ((Vector3*)((nint)(&vector)))->magnitude;
						int num5 = 2;
						vector = ((StoryFlowIKAdditiveParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->GetHint((num3));
						array[num5] = ((Vector3*)((nint)(&vector)))->magnitude;
						num2 = Mathf.Max((array));
						num3 = ExprUtility.Add((num3), (1));
						goto IL_00b6;
					}
				__obf_state_220_1:
					if (num3 < 5)
					{
						goto __obf_state_220_2;
					}
					return num2;
				__obf_state_220_default:
					{
						num2 = 1913848805;
						num3 = 0;
						goto IL_00b6;
					}
				IL_00b6:
					goto __obf_state_220_1;


			}
		}

		public StoryFlowIKChainOffset GetTarget(int chainIndex)
		{
			return (chainIndex switch
			{
				3 => 0, 
				0 => 1, 
				1 => 3, 
				2 => 4, 
				_ => 2, 
			}) switch
			{
				3 => leftHand, 
				4 => rightHand, 
				0 => leftFoot, 
				2 => rightFoot, 
				_ => pelvis, 
			};
		}

		public Vector3 GetHint(int chainIndex)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					return leftFootHint;
				case 4:
					return rightHandHint;
				case 1:
					return rightFootHint;
				case 5:
					return leftHandHint;
				case 0:
					return Vector3.zero;
				}
				num = ExprUtility.Subtract((chainIndex), (1)) switch
				{
					0 => 5, 
					3 => 1, 
					2 => 2, 
					1 => 4, 
					_ => 0, 
				};
			}
		}

		public unsafe static StoryFlowIKAdditiveParams LerpUnclamped(in StoryFlowIKAdditiveParams a, in StoryFlowIKAdditiveParams b, float t)
		{
			return new StoryFlowIKAdditiveParams(StoryFlowIKChainOffset.LerpUnclamped(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref a.pelvis)), in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref b.pelvis)), (t)), StoryFlowIKChainOffset.LerpUnclamped(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref a.leftHand)), in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref b.leftHand)), (t)), StoryFlowIKChainOffset.LerpUnclamped(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref a.rightHand)), in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref b.rightHand)), (t)), StoryFlowIKChainOffset.LerpUnclamped(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref a.leftFoot)), in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref b.leftFoot)), (t)), StoryFlowIKChainOffset.LerpUnclamped(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref a.rightFoot)), in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref b.rightFoot)), (t)), Vector3.LerpUnclamped((a.leftHandHint), (b.leftHandHint), (t)), Vector3.LerpUnclamped((a.rightHandHint), (b.rightHandHint), (t)), Vector3.LerpUnclamped((a.leftFootHint), (b.leftFootHint), (t)), Vector3.LerpUnclamped((a.rightFootHint), (b.rightFootHint), (t)));
		}

		public unsafe StoryFlowIKAdditiveParams Scale(float weight)
		{
			StoryFlowIKAdditiveParams storyFlowIKAdditiveParams = default;
			return StoryFlowIKAdditiveParams.LerpUnclamped(in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&storyFlowIKAdditiveParams)), in *(StoryFlowIKAdditiveParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)), (weight));
		}

		public unsafe bool Equals(in StoryFlowIKAdditiveParams other)
		{
						goto __obf_state_221_default;
			__obf_state_221_1:
				return (rightFootHint) == (other.rightFootHint);
			__obf_state_221_6:
				if (((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref leftFoot)))->Equals(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other.leftFoot))))
				{
					goto __obf_state_221_5;
				}
				goto IL_006d;
			__obf_state_221_4:
				if (((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref leftHand)))->Equals(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other.leftHand))))
				{
					goto __obf_state_221_3;
				}
				goto IL_006d;
			__obf_state_221_7:
				if ((leftHandHint) == (other.leftHandHint))
				{
					goto __obf_state_221_9;
				}
				goto IL_006d;
			__obf_state_221_0:
				if ((leftFootHint) == (other.leftFootHint))
				{
					goto __obf_state_221_1;
				}
				goto IL_006d;
			__obf_state_221_9:
				if ((rightHandHint) == (other.rightHandHint))
				{
					goto __obf_state_221_0;
				}
				goto IL_006d;
			__obf_state_221_5:
				if (((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rightFoot)))->Equals(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other.rightFoot))))
				{
					goto __obf_state_221_7;
				}
				goto IL_006d;
			__obf_state_221_3:
				if (((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rightHand)))->Equals(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other.rightHand))))
				{
					goto __obf_state_221_6;
				}
				goto IL_006d;
			__obf_state_221_default:
				if (((StoryFlowIKChainOffset*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref pelvis)))->Equals(in *(StoryFlowIKChainOffset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref other.pelvis))))
				{
					goto __obf_state_221_4;
				}
				goto IL_006d;
			__obf_state_221_2:
				{
					return (byte)(0) != 0;
				}
			IL_006d:
				goto __obf_state_221_2;


		}
	}
}
