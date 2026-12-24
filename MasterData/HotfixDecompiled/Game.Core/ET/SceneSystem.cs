namespace ET
{
	public static class SceneSystem
	{
		[EntitySystem]
		public class ET_Scene_DestroySystem : DestroySystem<Scene>
		{
			protected override void Destroy(Scene self)
			{
				if (WrappersManagerImpl.IsPatched(245))
				{
					WrappersManagerImpl.GetPatch(245).__Gen_Wrap_23(this, self);
				}
				else
				{
					self.Destroy();
				}
			}
		}

		[EntitySystem]
		private static void Destroy(this Scene self)
		{
			if (WrappersManagerImpl.IsPatched(242))
			{
				WrappersManagerImpl.GetPatch(242).__Gen_Wrap_4(self);
				return;
			}
			Log.Info($"scene dispose: {self.SceneType} {self.Name} {self.Id} {self.InstanceId} {self.Zone}");
		}
	}
}
