namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowBodyAnimationClipRef : StoryFlowAnimationClipRef
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryFlowBodyAnimationOption, int> <>9__1_0;

			public static Func<StoryFlowBodyAnimationOption, string> <>9__1_1;

			internal int <ConfigOptions>b__1_0(StoryFlowBodyAnimationOption option)
			{
				return option.bodyAnimationId;
			}

			internal string <ConfigOptions>b__1_1(StoryFlowBodyAnimationOption option)
			{
				return option.displayName;
			}
		}

		protected override string ResolveConfigAssetKey(GameObject modelActor, int configId)
		{
			return StoryFlowSequencerConfigManager.GetBodyAnimationAssetKey((configId));
		}

		protected override IEnumerable ConfigOptions()
		{
			int num = 2;
			IReadOnlyList<StoryFlowBodyAnimationOption> readOnlyList4 = default;
			Func<StoryFlowBodyAnimationOption, int> func6 = default;
			Func<StoryFlowBodyAnimationOption, string> func2 = default;
			Func<StoryFlowBodyAnimationOption, int> func = default;
			IReadOnlyList<StoryFlowBodyAnimationOption> readOnlyList = default;
			while (true)
			{
				IReadOnlyList<StoryFlowBodyAnimationOption> readOnlyList3;
				Func<StoryFlowBodyAnimationOption, int> func5;
				IReadOnlyList<StoryFlowBodyAnimationOption> readOnlyList2;
				Func<StoryFlowBodyAnimationOption, int> func3;
				Func<StoryFlowBodyAnimationOption, string> func4;
				switch (num)
				{
				case 3:
					readOnlyList3 = readOnlyList4;
					func5 = (<>c.<>9__1_0 = (StoryFlowBodyAnimationOption option) => option.bodyAnimationId);
					goto IL_0090;
				case 4:
					readOnlyList2 = readOnlyList4;
					func3 = func6;
					func4 = <>c.<>9__1_1;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						readOnlyList = readOnlyList2;
						num = 1;
						break;
					}
					goto IL_00ad;
				default:
					readOnlyList3 = StoryFlowSequencerConfigManager.GetBodyAnimationOptions();
					func5 = <>c.<>9__1_0;
					if (func5 == null)
					{
						func6 = func5;
						readOnlyList4 = readOnlyList3;
						num = 3;
						break;
					}
					goto IL_0090;
				case 1:
					readOnlyList2 = readOnlyList;
					func3 = func;
					func4 = (<>c.<>9__1_1 = (StoryFlowBodyAnimationOption option) => option.displayName);
					goto IL_00ad;
				case 0:
					{
						return StoryFlowConfigurableAssetRef<AnimationClip>.BuildOptions<StoryFlowBodyAnimationOption>((IReadOnlyList<StoryFlowBodyAnimationOption>)(readOnlyList), (Func<StoryFlowBodyAnimationOption, int>)(func), (Func<StoryFlowBodyAnimationOption, string>)(func2));
					}
					IL_0090:
					func6 = func5;
					readOnlyList4 = readOnlyList3;
					num = 4;
					break;
					IL_00ad:
					func2 = func4;
					func = func3;
					readOnlyList = readOnlyList2;
					num = 0;
					break;
				}
			}
		}
	}
}
