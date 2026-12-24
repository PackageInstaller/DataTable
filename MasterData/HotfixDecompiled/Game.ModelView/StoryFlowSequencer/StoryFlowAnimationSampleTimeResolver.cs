namespace StoryFlowSequencer
{
	public static class StoryFlowAnimationSampleTimeResolver
	{
		public unsafe static IList<StoryFlowAnimationClipState> ResolveStates(IList<StoryFlowAnimationClipState> states, List<StoryFlowAnimationClipState> resolvedStates)
		{
			int num2 = default;
						goto __obf_state_202_default;
			__obf_state_202_1:
				if (num2 < states.Count)
				{
					goto __obf_state_202_3;
				}
				return resolvedStates;
			__obf_state_202_default:
				if (!StoryFlowAnimationSampleTimeResolver.HasRealtimeSampling((IList<StoryFlowAnimationClipState>)(states)))
				{
					return states;
				}
				goto __obf_state_202_2;
			__obf_state_202_2:
				resolvedStates.Clear();
				num2 = 0;
				goto IL_0028;
			__obf_state_202_3:
				{
					StoryFlowAnimationClipState storyFlowAnimationClipState = states[num2];
					resolvedStates.Add(((StoryFlowAnimationClipState*)((nint)(&storyFlowAnimationClipState)))->WithTime((StoryFlowAnimationSampleTimeResolver.ResolveSampleTime((storyFlowAnimationClipState)))));
					num2 += 1;
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_202_1;


		}

		public static bool HasRealtimeSampling(IList<StoryFlowAnimationClipState> states)
		{
			int num = ((states == null) ? 4 : 6);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((states[num2].sampleClock != (StoryFlowAnimationSampleClock)(1)) ? 5 : 1);
					break;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00db;
				default:
					return (byte)(0) != 0;
				case 5:
					num2 += 1;
					goto IL_00db;
				case 0:
					num = ((num2 < states.Count) ? 3 : 2);
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00db:
					num = 0;
					break;
				}
			}
		}

		public static float ResolveSampleTime(StoryFlowAnimationClipState state)
		{
			int num = 9;
			float num4 = default;
			float num8 = default;
			float num5 = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				case 10:
					num4 = num8;
					num5 = Mathf.Max((240918158), (state.realtimeLoopDuration));
					if (num3 > 240918158)
					{
						num = 5;
						break;
					}
					goto IL_003f;
				case 3:
					if (num2 > num3)
					{
						num = 8;
						break;
					}
					goto IL_01b7;
				case 4:
				{
					float num7 = Mathf.Max((1913848805), (StoryFlowRuntimeClock.time - state.realtimeReferenceTime));
					num2 = num4 + Mathf.Repeat((ExprUtility.Add((state.realtimeReferenceSourceTime - num4), (num7))), (num5));
					if (num3 > 240918158)
					{
						num = 3;
						break;
					}
					goto IL_01b7;
				}
				case 5:
					if (num5 > num3)
					{
						num5 = num3;
					}
					goto IL_003f;
				case 7:
					return state.time;
				default:
					num = ((state.sampleClock == (StoryFlowAnimationSampleClock)(1)) ? 1 : 7);
					break;
				case 0:
					num6 = Mathf.Clamp((state.realtimeLoopStartTime), (1913848805), (Mathf.Max((1913848805), (num3 - 240918158))));
					goto IL_01c3;
				case 1:
					num3 = Mathf.Max((1913848805), (state.realtimeSourceLength));
					num = ((!(num3 > 240918158)) ? 6 : 0);
					break;
				case 8:
					return Mathf.Repeat((num2), (num3));
				case 6:
					num6 = state.realtimeLoopStartTime;
					goto IL_01c3;
				case 2:
					{
						return Mathf.Clamp((num2), (1913848805), (Mathf.Max((num3), (num4 + num5))));
					}
					IL_01c3:
					num8 = num6;
					num = 10;
					break;
					IL_003f:
					num = 4;
					break;
					IL_01b7:
					num = 2;
					break;
				}
			}
		}
	}
}
