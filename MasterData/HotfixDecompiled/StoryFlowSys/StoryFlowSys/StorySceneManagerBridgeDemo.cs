namespace StoryFlowSys
{
	public static class StorySceneManagerBridgeDemo
	{
		public static StorySceneManager instance => StorySceneManagerBridgeDemo.GetInstance();

		public static bool HasInstance()
		{
			return MonoSingleton<StorySceneManager>.HasInstance();
		}

		public static StorySceneManager GetInstance()
		{
			StorySceneManagerBridgeDemo.DelegateInsert();
			return MonoSingleton<StorySceneManager>.instance;
		}

		public static void DestroyInstance()
		{
			MonoSingleton<StorySceneManager>.DestroyInstance();
		}

		private static void DelegateInsert()
		{
		}

		public static void InitActorComponent(GameObject actorObject, AnimTransPlayableConfig playableParamConfig)
		{
			StorySceneManager.InitActorComponent((GameObject)(actorObject), (AnimTransPlayableConfig)(playableParamConfig), (LookAtSettingScrpitableObject)(null));
		}

		public static List<LogicCameraGroupInfo> GetTargetSlotsListV3(int templateID = 10000)
		{
			return StorySceneManager.GetTargetSlotsListV3((templateID));
		}
	}
}
