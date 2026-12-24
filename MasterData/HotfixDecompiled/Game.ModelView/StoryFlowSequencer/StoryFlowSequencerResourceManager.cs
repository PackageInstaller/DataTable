namespace StoryFlowSequencer
{
	public static class StoryFlowSequencerResourceManager
	{
		private static readonly IStoryFlowSequencerResourceLoader DefaultResourceLoader = new StoryFlowSequencerDefaultResourceLoader();

		private static IStoryFlowSequencerResourceLoader _resourceLoader;

		public static bool HasRegister { get; private set; }

		public static void RegisterResourceLoader(IStoryFlowSequencerResourceLoader loader)
		{
			_resourceLoader = loader;
			StoryFlowSequencerResourceManager.HasRegister = (((loader != null) ? ((byte)1) : ((byte)0))) != 0;
		}

		public static void UnregisterResourceLoader()
		{
			_resourceLoader = null;
			StoryFlowSequencerResourceManager.HasRegister = (((byte)(0))) != 0;
		}

		public static T LoadSync<T>(string path) where T : class
		{
			return StoryFlowSequencerResourceManager.GetCurrentLoader().LoadSync<T>(path);
		}

		public static Task<T> LoadAsync<T>(string path) where T : class
		{
			return StoryFlowSequencerResourceManager.GetCurrentLoader().LoadAsync<T>(path);
		}

		public static void UnloadAsset(UnityEngine.Object asset)
		{
			((IStoryFlowSequencerResourceLoader)(StoryFlowSequencerResourceManager.GetCurrentLoader())).UnloadAsset((UnityEngine.Object)(asset));
		}

		private static IStoryFlowSequencerResourceLoader GetCurrentLoader()
		{
			int num = 1;
			IStoryFlowSequencerResourceLoader result = default;
			while (true)
			{
				IStoryFlowSequencerResourceLoader storyFlowSequencerResourceLoader;
				switch (num)
				{
				default:
					storyFlowSequencerResourceLoader = _resourceLoader;
					if (storyFlowSequencerResourceLoader == null)
					{
						result = storyFlowSequencerResourceLoader;
						num = 2;
						break;
					}
					goto IL_003e;
				case 2:
					storyFlowSequencerResourceLoader = DefaultResourceLoader;
					goto IL_003e;
				case 0:
					{
						return result;
					}
					IL_003e:
					result = storyFlowSequencerResourceLoader;
					num = 0;
					break;
				}
			}
		}
	}
}
