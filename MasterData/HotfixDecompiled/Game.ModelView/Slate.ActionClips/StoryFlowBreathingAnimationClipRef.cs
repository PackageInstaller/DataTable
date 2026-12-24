namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowBreathingAnimationClipRef : StoryFlowAnimationClipRef
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryFlowAnimationAssetOption, int> <>9__1_0;

			public static Func<StoryFlowAnimationAssetOption, string> <>9__1_1;

			internal int <ConfigOptions>b__1_0(StoryFlowAnimationAssetOption option)
			{
				return option.id;
			}

			internal string <ConfigOptions>b__1_1(StoryFlowAnimationAssetOption option)
			{
				return option.displayName;
			}
		}

		protected override string ResolveConfigAssetKey(GameObject modelActor, int configId)
		{
			return StoryFlowSequencerConfigManager.GetBreathingAnimationAssetKey((configId));
		}

		protected override IEnumerable ConfigOptions()
		{
			int num = 4;
			Func<StoryFlowAnimationAssetOption, int> func6 = default;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList4 = default;
			Func<StoryFlowAnimationAssetOption, string> func2 = default;
			Func<StoryFlowAnimationAssetOption, int> func = default;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList = default;
			while (true)
			{
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList3;
				Func<StoryFlowAnimationAssetOption, int> func5;
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList2;
				Func<StoryFlowAnimationAssetOption, int> func3;
				Func<StoryFlowAnimationAssetOption, string> func4;
				switch (num)
				{
				default:
					readOnlyList3 = StoryFlowSequencerConfigManager.GetBreathingAnimationOptions();
					func5 = <>c.<>9__1_0;
					if (func5 == null)
					{
						func6 = func5;
						readOnlyList4 = readOnlyList3;
						num = 3;
						break;
					}
					goto IL_0090;
				case 2:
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
				case 3:
					readOnlyList3 = readOnlyList4;
					func5 = (<>c.<>9__1_0 = (StoryFlowAnimationAssetOption option) => option.id);
					goto IL_0090;
				case 1:
					readOnlyList2 = readOnlyList;
					func3 = func;
					func4 = (<>c.<>9__1_1 = (StoryFlowAnimationAssetOption option) => option.displayName);
					goto IL_00ad;
				case 0:
					{
						return StoryFlowConfigurableAssetRef<AnimationClip>.BuildOptions<StoryFlowAnimationAssetOption>((IReadOnlyList<StoryFlowAnimationAssetOption>)(readOnlyList), (Func<StoryFlowAnimationAssetOption, int>)(func), (Func<StoryFlowAnimationAssetOption, string>)(func2));
					}
					IL_0090:
					func6 = func5;
					readOnlyList4 = readOnlyList3;
					num = 2;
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
