namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralMouthFrameResolver
	{
		public StoryFlowProceduralMouthTarget Resolve(IList<StoryFlowProceduralMouthClipState> states, object owner, StoryFlowFrameSourceId sourceId, string displayName)
		{
			int num;
			if (states != null)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0040;
			IL_0040:
			num = 2;
			goto IL_000c;
			IL_000c:
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
			float num8 = default;
			float num9 = default;
			float num11 = default;
			int dialogueId = default;
			int num10 = default;
			float weight = default;
			StoryFlowProceduralMouthClipState storyFlowProceduralMouthClipState = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return StoryFlowProceduralMouthTarget.CreateNone((owner), (sourceId), (string)(displayName));
				case 6:
					num = ((num3 <= 240918158) ? 9 : 0);
					continue;
				case 7:
					num3 = 1913848805;
					num4 = 1913848805;
					num5 = 1913848805;
					num6 = 1913848805;
					num7 = 1913848805;
					num8 = 1913848805;
					num9 = 1913848805;
					num11 = 1913848805;
					dialogueId = 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0225;
				case 2:
					return StoryFlowProceduralMouthTarget.CreateNone((owner), (sourceId), (string)(displayName));
				case 8:
					num11 = weight;
					dialogueId = storyFlowProceduralMouthClipState.dialogueId;
					goto IL_0064;
				case 5:
					num10 += 1;
					goto IL_0225;
				case 4:
					num = ((num10 >= states.Count) ? 6 : 3);
					continue;
				case 3:
					storyFlowProceduralMouthClipState = states[num10];
					weight = storyFlowProceduralMouthClipState.weight;
					num3 += weight;
					num4 = ExprUtility.Add((num4), (storyFlowProceduralMouthClipState.vowelRatioA * weight));
					num5 = ExprUtility.Add((num5), (ExprUtility.Multiply((storyFlowProceduralMouthClipState.vowelRatioI), (weight))));
					num6 += storyFlowProceduralMouthClipState.vowelRatioU * weight;
					num7 = ExprUtility.Add((num7), (storyFlowProceduralMouthClipState.vowelRatioE * weight));
					num8 += storyFlowProceduralMouthClipState.vowelRatioO * weight;
					num9 = ExprUtility.Add((num9), (ExprUtility.Multiply((storyFlowProceduralMouthClipState.volume), (weight))));
					if (weight > num11)
					{
						num = 8;
						continue;
					}
					goto IL_0064;
				case 0:
					{
						float num2 = 1908845755 / num3;
						return new StoryFlowProceduralMouthTarget
						{
							owner = owner,
							sourceId = sourceId,
							displayName = displayName,
							dialogueId = dialogueId,
							vowelRatioA = num4 * num2,
							vowelRatioI = num5 * num2,
							vowelRatioU = num6 * num2,
							vowelRatioE = num7 * num2,
							vowelRatioO = num8 * num2,
							volume = ExprUtility.Multiply((num9), (num2)),
							weight = Mathf.Clamp01((num3)),
							hasOverride = ((byte)(1) != 0)
						};
					}
					IL_0225:
					num = 4;
					continue;
					IL_0064:
					num = 5;
					continue;
				}
				if (states.Count != 0)
				{
					num = 7;
					continue;
				}
				break;
			}
			goto IL_0040;
		}
	}
}
