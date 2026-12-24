namespace StoryFlowSequencer
{
	public static class StoryFlowCharacterPerformConfigProvider
	{
		private const string DefaultConfigPath = "StoryFlowCharacterPerformConfig";

		private static StoryFlowCharacterPerformConfig _cachedConfig;

		public static Func<StoryFlowCharacterPerformConfig> GetPerformConfigOverwrite { get; set; }

		public static StoryFlowCharacterPerformConfig GetPerformConfig()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return StoryFlowCharacterPerformConfigProvider.GetPerformConfigOverwrite();
				default:
					num = ((StoryFlowCharacterPerformConfigProvider.GetPerformConfigOverwrite == null) ? 1 : 0);
					break;
				case 1:
					if ((UnityEngine.Object)(_cachedConfig) == (UnityEngine.Object)(null))
					{
						StoryFlowCharacterPerformConfigProvider.LoadDefaultConfig();
					}
					return _cachedConfig;
				}
			}
		}

		public static StoryFlowFaceBlendShapeMaskProfile GetFaceBlendShapeMaskProfile(StoryFlowFaceAssetVersion version)
		{
			int num = 0;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((version == (StoryFlowFaceAssetVersion)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 1);
					continue;
				case 1:
					if (version == (StoryFlowFaceAssetVersion)2)
					{
						num = 2;
						continue;
					}
					return null;
				case 4:
					return storyFlowCharacterPerformConfig.oldFaceBlendShapeMaskProfile;
				case 2:
					return storyFlowCharacterPerformConfig.newFaceBlendShapeMaskProfile;
				}
				storyFlowCharacterPerformConfig = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
				if (!(UnityEngine.Object)(storyFlowCharacterPerformConfig) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return null;
			}
		}

		public static StoryFlowBlendShapeCompositionConfig GetBlendShapeCompositionConfig()
		{
			int num = 1;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterPerformConfig = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
					if (!(UnityEngine.Object)(storyFlowCharacterPerformConfig) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return storyFlowCharacterPerformConfig.blendShapeCompositionConfig;
				}
				num = 0;
			}
		}

		public static StoryFlowMirrorTable GetMirrorTable()
		{
			int num = 1;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterPerformConfig = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
					if (!(UnityEngine.Object)(storyFlowCharacterPerformConfig) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return storyFlowCharacterPerformConfig.mirrorTable;
				}
				num = 0;
			}
		}

		public static void ClearCache()
		{
			_cachedConfig = null;
		}

		private static void LoadDefaultConfig()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					StoryFlowSequencerDebug.LogError((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlowCharacterPerformConfigProvider] 角色表现总配置加载失败。Path="), (string)("StoryFlowCharacterPerformConfig"))), (UnityEngine.Object)(null));
					return;
				}
				_cachedConfig = StoryFlowSequencerResourceManager.LoadSync<StoryFlowCharacterPerformConfig>((string)("StoryFlowCharacterPerformConfig"));
				if ((UnityEngine.Object)(_cachedConfig) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
