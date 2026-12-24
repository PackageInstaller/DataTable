namespace ET
{
	public class Root : Singleton<Root>
	{
		public Scene Scene { get; }

		public Root()
		{
			Scene = EntitySceneFactory.CreateScene(0, SceneType.Process, "Process");
		}

		public override void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(240))
			{
				WrappersManagerImpl.GetPatch(240).__Gen_Wrap_4(this);
			}
			else
			{
				Scene.Dispose();
			}
		}

		public void <>iFixBaseProxy_Dispose()
		{
			Dispose();
		}
	}
}
