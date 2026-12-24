namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowPlacementPresetRef : StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryFlowAnimationAssetOption, int> <>9__3_0;

			public static Func<StoryFlowAnimationAssetOption, string> <>9__3_1;

			internal int <ConfigOptions>b__3_0(StoryFlowAnimationAssetOption option)
			{
				return option.id;
			}

			internal string <ConfigOptions>b__3_1(StoryFlowAnimationAssetOption option)
			{
				return option.displayName;
			}
		}

		protected override string ConfigIdFieldLabel => "站位预设ID";

		protected override string ResolveConfigAssetKey(GameObject modelActor, int configId)
		{
			return StoryFlowSequencerConfigManager.GetPlacementPresetAssetKey((configId));
		}

		protected override IEnumerable ConfigOptions()
		{
			int num = 2;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList = default;
			Func<StoryFlowAnimationAssetOption, int> func = default;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList3 = default;
			Func<StoryFlowAnimationAssetOption, int> func4 = default;
			Func<StoryFlowAnimationAssetOption, string> func2 = default;
			while (true)
			{
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList4;
				Func<StoryFlowAnimationAssetOption, int> func5;
				Func<StoryFlowAnimationAssetOption, string> func6;
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList2;
				Func<StoryFlowAnimationAssetOption, int> func3;
				switch (num)
				{
				case 1:
					readOnlyList4 = readOnlyList;
					func5 = func;
					func6 = (<>c.<>9__3_1 = (StoryFlowAnimationAssetOption option) => option.displayName);
					goto IL_00ad;
				case 0:
					readOnlyList4 = readOnlyList3;
					func5 = func4;
					func6 = <>c.<>9__3_1;
					if (func6 == null)
					{
						func2 = func6;
						func = func5;
						readOnlyList = readOnlyList4;
						num = 1;
						break;
					}
					goto IL_00ad;
				case 4:
					readOnlyList2 = readOnlyList3;
					func3 = (<>c.<>9__3_0 = (StoryFlowAnimationAssetOption option) => option.id);
					goto IL_0090;
				default:
					readOnlyList2 = StoryFlowSequencerConfigManager.GetPlacementPresetOptions();
					func3 = <>c.<>9__3_0;
					if (func3 == null)
					{
						func4 = func3;
						readOnlyList3 = readOnlyList2;
						num = 4;
						break;
					}
					goto IL_0090;
				case 3:
					{
						return StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>.BuildOptions<StoryFlowAnimationAssetOption>((IReadOnlyList<StoryFlowAnimationAssetOption>)(readOnlyList), (Func<StoryFlowAnimationAssetOption, int>)(func), (Func<StoryFlowAnimationAssetOption, string>)(func2));
					}
					IL_0090:
					func4 = func3;
					readOnlyList3 = readOnlyList2;
					num = 0;
					break;
					IL_00ad:
					func2 = func6;
					func = func5;
					readOnlyList = readOnlyList4;
					num = 3;
					break;
				}
			}
		}
	}
}
