namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowFaceUpperAnimationClipRef : StoryFlowAnimationClipRef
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
			return StoryFlowSequencerConfigManager.GetFaceUpperAnimationAssetKey((GameObject)(modelActor), (configId));
		}

		protected override void CollectConfigDependencyKeys(GameObject modelActor, List<string> lstRes)
		{
			StoryFlowSequencerConfigManager.CollectFaceUpperAnimationDependencyKeys((GameObject)(modelActor), (configId), (List<string>)(lstRes));
		}

		protected override IEnumerable ConfigOptions()
		{
			int num = 1;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList3 = default;
			Func<StoryFlowAnimationAssetOption, int> func5 = default;
			Func<StoryFlowAnimationAssetOption, string> func2 = default;
			Func<StoryFlowAnimationAssetOption, int> func = default;
			IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList = default;
			while (true)
			{
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList4;
				Func<StoryFlowAnimationAssetOption, int> func6;
				IReadOnlyList<StoryFlowAnimationAssetOption> readOnlyList2;
				Func<StoryFlowAnimationAssetOption, int> func3;
				Func<StoryFlowAnimationAssetOption, string> func4;
				switch (num)
				{
				case 2:
					readOnlyList4 = readOnlyList3;
					func6 = (<>c.<>9__2_0 = (StoryFlowAnimationAssetOption option) => option.id);
					goto IL_0090;
				default:
					readOnlyList4 = StoryFlowSequencerConfigManager.GetFaceUpperAnimationOptions();
					func6 = <>c.<>9__2_0;
					if (func6 == null)
					{
						func5 = func6;
						readOnlyList3 = readOnlyList4;
						num = 2;
						break;
					}
					goto IL_0090;
				case 3:
					readOnlyList2 = readOnlyList3;
					func3 = func5;
					func4 = <>c.<>9__2_1;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						readOnlyList = readOnlyList2;
						num = 0;
						break;
					}
					goto IL_00ad;
				case 0:
					readOnlyList2 = readOnlyList;
					func3 = func;
					func4 = (<>c.<>9__2_1 = (StoryFlowAnimationAssetOption option) => option.displayName);
					goto IL_00ad;
				case 4:
					{
						return StoryFlowConfigurableAssetRef<AnimationClip>.BuildOptions<StoryFlowAnimationAssetOption>((IReadOnlyList<StoryFlowAnimationAssetOption>)(readOnlyList), (Func<StoryFlowAnimationAssetOption, int>)(func), (Func<StoryFlowAnimationAssetOption, string>)(func2));
					}
					IL_00ad:
					func2 = func4;
					func = func3;
					readOnlyList = readOnlyList2;
					num = 4;
					break;
					IL_0090:
					func5 = func6;
					readOnlyList3 = readOnlyList4;
					num = 3;
					break;
				}
			}
		}
	}
}
