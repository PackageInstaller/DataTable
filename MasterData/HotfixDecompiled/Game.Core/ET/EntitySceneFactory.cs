namespace ET
{
	public static class EntitySceneFactory
	{
		[IDTag(0)]
		public static Scene CreateScene(long id, long instanceId, int zone, SceneType sceneType, string name, Entity parent = null)
		{
			if (WrappersManagerImpl.IsPatched(238))
			{
				return WrappersManagerImpl.GetPatch(238).__Gen_Wrap_105(id, instanceId, zone, sceneType, name, parent);
			}
			return new Scene(id, instanceId, zone, sceneType, name, parent);
		}

		[IDTag(1)]
		public static Scene CreateScene(int zone, SceneType sceneType, string name, Entity parent = null)
		{
			if (WrappersManagerImpl.IsPatched(239))
			{
				return WrappersManagerImpl.GetPatch(239).__Gen_Wrap_106(zone, sceneType, name, parent);
			}
			long instanceId = Singleton<IdGenerater>.Instance.GenerateInstanceId();
			return new Scene(zone, instanceId, zone, sceneType, name, parent);
		}
	}
}
