namespace ET
{
	public static class SceneHelper
	{
		public static int DomainZone(this Entity entity)
		{
			if (WrappersManagerImpl.IsPatched(251))
			{
				return WrappersManagerImpl.GetPatch(251).__Gen_Wrap_71(entity);
			}
			return ((Scene)entity.Domain)?.Zone ?? 0;
		}

		public static Scene DomainScene(this Entity entity)
		{
			if (WrappersManagerImpl.IsPatched(252))
			{
				return WrappersManagerImpl.GetPatch(252).__Gen_Wrap_100(entity);
			}
			return (Scene)entity.Domain;
		}

		public static Scene Root(this Entity entity)
		{
			if (WrappersManagerImpl.IsPatched(253))
			{
				return WrappersManagerImpl.GetPatch(253).__Gen_Wrap_100(entity);
			}
			return entity.RootScene;
		}
	}
}
