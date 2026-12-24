namespace StoryFlowSequencer
{
	internal static class StoryFlowTransformSubmissionEquivalence
	{
		internal static bool AreEquivalent(StoryFlowMotionSubmission left, StoryFlowMotionSubmission right)
		{
						goto __obf_state_127_default;
			__obf_state_127_9:
				if (StoryFlowTransformSubmissionEquivalence.AreStatesEquivalent((left.originState), (right.originState)))
				{
					goto __obf_state_127_2;
				}
				goto IL_0096;
			__obf_state_127_default:
				if (left.characterId == right.characterId)
				{
					goto __obf_state_127_4;
				}
				goto IL_0096;
			__obf_state_127_7:
				if (left.transitionMode == right.transitionMode)
				{
					goto __obf_state_127_5;
				}
				goto IL_0096;
			__obf_state_127_8:
				if (StoryFlowTransformSubmissionEquivalence.AreProvidersEquivalent((StoryFlowRootMotionDeltaProvider)(left.rootMotionDeltaProvider), (StoryFlowRootMotionDeltaProvider)(right.rootMotionDeltaProvider)))
				{
					goto __obf_state_127_9;
				}
				goto IL_0096;
			__obf_state_127_3:
				if (Mathf.Approximately((left.previousRootTime), (right.previousRootTime)))
				{
					goto __obf_state_127_7;
				}
				goto IL_0096;
			__obf_state_127_2:
				return StoryFlowTransformSubmissionEquivalence.AreStatesEquivalent((left.targetState), (right.targetState));
			__obf_state_127_5:
				if (left.lifecyclePolicy == right.lifecyclePolicy)
				{
					goto __obf_state_127_8;
				}
				goto IL_0096;
			__obf_state_127_1:
				if (Mathf.Approximately((left.rootTime), (right.rootTime)))
				{
					goto __obf_state_127_3;
				}
				goto IL_0096;
			__obf_state_127_4:
				if ((left.sourceId) == (right.sourceId))
				{
					goto __obf_state_127_1;
				}
				goto IL_0096;
			__obf_state_127_6:
				{
					return (byte)(0) != 0;
				}
			IL_0096:
				goto __obf_state_127_6;


		}

		internal static bool AreProvidersEquivalent(StoryFlowRootMotionDeltaProvider left, StoryFlowRootMotionDeltaProvider right)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					return ((StoryFlowRootMotionDeltaProvider)(left)).IsEquivalentTo((StoryFlowRootMotionDeltaProvider)(right));
				case 0:
					return (byte)(1) != 0;
				}
				if (left == right)
				{
					num = 0;
				}
				else
				{
					num = ((left == null || right == null) ? 2 : 3);
				}
			}
		}

		internal static bool AreStatesEquivalent(StoryFlowTransformState left, StoryFlowTransformState right)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (left.rotation) == (right.rotation);
				default:
					if (left.isValid == right.isValid)
					{
						num = 1;
						break;
					}
					goto IL_0088;
				case 2:
					if (left.hasPosition)
					{
						num = 5;
						break;
					}
					goto IL_00ce;
				case 5:
					if (!(left.position) == (right.position))
					{
						goto IL_0088;
					}
					goto IL_00ce;
				case 7:
					num = ((!left.hasRotation) ? 8 : 4);
					break;
				case 3:
					if (left.hasRotation == right.hasRotation)
					{
						num = 2;
						break;
					}
					goto IL_0088;
				case 1:
					if (left.hasPosition == right.hasPosition)
					{
						num = 3;
						break;
					}
					goto IL_0088;
				case 8:
					return (byte)(1) != 0;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0088:
					num = 0;
					break;
					IL_00ce:
					num = 7;
					break;
				}
			}
		}
	}
}
