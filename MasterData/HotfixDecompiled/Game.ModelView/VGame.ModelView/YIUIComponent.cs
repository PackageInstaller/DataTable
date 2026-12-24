namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	public class YIUIComponent : Entity, IAwake
	{
		public static YIUIComponent Instance;

		public static ET.Scene ClientScene;

		public static ET.Scene scene;

		private static EventDispatcherComponent eventDispatcher;

		public static EventDispatcherComponent EventDispatcher
		{
			get
			{
				int num = 0;
				object obj2 = default;
				object result = default;
				ET.Scene scene = default;
				while (true)
				{
					EventDispatcherComponent eventDispatcherComponent;
					object obj;
					switch (num)
					{
					case 4:
						eventDispatcherComponent = (eventDispatcher = (EventDispatcherComponent)obj2);
						goto IL_0083;
					default:
						eventDispatcherComponent = eventDispatcher;
						if (eventDispatcherComponent == null)
						{
							result = eventDispatcherComponent;
							num = 2;
							break;
						}
						goto IL_0083;
					case 5:
						obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
						goto IL_007a;
					case 2:
					{
						ET.Scene clientScene = ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 1;
						}
						else
						{
							scene = clientScene;
							num = 5;
						}
						break;
					}
					case 1:
						obj = null;
						goto IL_007a;
					case 3:
						{
							return (EventDispatcherComponent)result;
						}
						IL_0083:
						result = eventDispatcherComponent;
						num = 3;
						break;
						IL_007a:
						obj2 = obj;
						num = 4;
						break;
					}
				}
			}
		}
	}
}
