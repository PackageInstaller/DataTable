namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowFaceMouthAnimationClipRef : StoryFlowAnimationClipRef
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryFlowAnimationAssetOption, int> <>9__2_0;

			public static Func<StoryFlowAnimationAssetOption, string> <>9__2_1;

			internal int <ConfigOptions>b__2_0(StoryFlowAnimationAssetOption option)
			{
				return option.id;
			}

			internal string <ConfigOptions>b__2_1(StoryFlowAnimationAssetOption option)
			{
				return option.displayName;
			}
		}

		protected override string ResolveConfigAssetKey(GameObject modelActor, int configId)
		{
			return StoryFlowSequencerConfigManager.GetFaceMouthAnimationAssetKey((GameObject)(modelActor), (configId));
		}

		protected override void CollectConfigDependencyKeys(GameObject modelActor, List<string> lstRes)
		{
			StoryFlowSequencerConfigManager.CollectFaceMouthAnimationDependencyKeys((GameObject)(modelActor), (configId), (List<string>)(lstRes));
		}

		protected override IEnumerable ConfigOptions()
		{
			int num = 4;
			Func<StoryFlowAnimationAssetOption, int> func6 = default;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList3 = default;
			Func<StoryFlowAnimationAssetOption, string> func2 = default;
			Func<StoryFlowAnimationAssetOption, int> func = default;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList = default;
			while (true)
			{
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList2;
				Func<StoryFlowAnimationAssetOption, int> func3;
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList4;
				Func<StoryFlowAnimationAssetOption, int> func4;
				Func<StoryFlowAnimationAssetOption, string> func5;
				switch (num)
				{
				default:
					readOnlyList2 = StoryFlowSequencerConfigManager.GetFaceMouthAnimationOptions();
					func3 = <>c.<>9__2_0;
					if (func3 == null)
					{
						func6 = func3;
						readOnlyList3 = readOnlyList2;
						num = 2;
						break;
					}
					goto IL_0090;
				case 1:
					readOnlyList4 = readOnlyList3;
					func4 = func6;
					func5 = <>c.<>9__2_1;
					if (func5 == null)
					{
						func2 = func5;
						func = func4;
						readOnlyList = readOnlyList4;
						num = 3;
						break;
					}
					goto IL_00ad;
				case 3:
					readOnlyList4 = readOnlyList;
					func4 = func;
					func5 = (<>c.<>9__2_1 = (StoryFlowAnimationAssetOption option) => option.displayName);
					goto IL_00ad;
				case 2:
					readOnlyList2 = readOnlyList3;
					func3 = (<>c.<>9__2_0 = (StoryFlowAnimationAssetOption option) => option.id);
					goto IL_0090;
				case 0:
					{
						return StoryFlowConfigurableAssetRef<AnimationClip>.BuildOptions<StoryFlowAnimationAssetOption>((IReadOnlyList<StoryFlowAnimationAssetOption>)(readOnlyList), (Func<StoryFlowAnimationAssetOption, int>)(func), (Func<StoryFlowAnimationAssetOption, string>)(func2));
					}
					IL_0090:
					func6 = func3;
					readOnlyList3 = readOnlyList2;
					num = 1;
					break;
					IL_00ad:
					func2 = func5;
					func = func4;
					readOnlyList = readOnlyList4;
					num = 0;
					break;
				}
			}
		}
	}
}
