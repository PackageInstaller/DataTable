namespace VGame.Battle.Model
{
	public static class CurrentScenesComponentSystem
	{
		[LogTrackIgnore]
		public static Scene CurrentScene(this Scene clientScene)
		{
			if (clientScene != null)
			{
				int num = 2;
				CurrentScenesComponent currentScenesComponent = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 1:
						return ((CurrentScenesComponent)(currentScenesComponent)).Scene;
					}
					CurrentScenesComponent currentScenesComponent2 = ((Entity)(clientScene)).GetComponent<CurrentScenesComponent>();
					if (currentScenesComponent2 == null)
					{
						currentScenesComponent = currentScenesComponent2;
						num = 0;
					}
					else
					{
						currentScenesComponent = currentScenesComponent2;
						num = 1;
					}
				}
			}
			return null;
		}

		[LogTrackIgnore]
		public static Scene CurrentScene(this Entity entity)
		{
			if (entity != null)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((((Scene)((Scene)((Entity)(entity)).Domain)).SceneType == (SceneType)(1)) ? 1 : 0);
						continue;
					case 1:
						return ((Scene)(((Entity)(entity)).DomainScene())).CurrentScene();
					case 0:
						return ((Entity)(entity)).DomainScene();
					}
					if (((Entity)(entity)).Domain != null)
					{
						num = 2;
						continue;
					}
					break;
				}
			}
			return null;
		}
	}
}
