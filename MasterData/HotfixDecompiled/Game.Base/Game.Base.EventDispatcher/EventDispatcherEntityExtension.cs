namespace Game.Base.EventDispatcher
{
	public static class EventDispatcherEntityExtension
	{
		public static EventDispatcherComponent RootDispatcher(this Entity self)
		{
			int num = 0;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
				}
				Scene scene2 = ((Entity)(self)).RootScene;
				if (scene2 == null)
				{
					scene = scene2;
					num = 2;
				}
				else
				{
					scene = scene2;
					num = 1;
				}
			}
		}
	}
}
