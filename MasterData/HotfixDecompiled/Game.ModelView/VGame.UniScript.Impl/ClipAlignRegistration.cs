namespace VGame.UniScript.Impl
{
	internal static class ClipAlignRegistration
	{
		public static void Register(IActor actor, ref EventDispatcherComponent dispatcher, Action align)
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			UnitView unitView2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					obj = null;
					goto IL_0081;
				case 0:
					obj = ((Entity)(unitView2)).GetComponent<EventDispatcherComponent>();
					goto IL_0081;
				case 5:
				{
					UnitView unitView = BattleViewActor.ViewOf((IActor)(actor));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 3;
					}
					else
					{
						unitView2 = unitView;
						num = 0;
					}
					break;
				}
				default:
					if (dispatcher == null)
					{
						num = 5;
						break;
					}
					return;
				case 1:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_AlignAnimation>((Action)(align), (((byte)(0))) != 0);
						dispatcher = eventDispatcherComponent;
						return;
					}
					IL_0081:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		public static void Unregister(ref EventDispatcherComponent dispatcher, Action align)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Entity)(eventDispatcherComponent)).IsDisposed)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_AlignAnimation>((Action)(align));
					return;
				}
				eventDispatcherComponent = dispatcher;
				dispatcher = null;
				if (eventDispatcherComponent == null)
				{
					return;
				}
				num = 0;
			}
		}
	}
}
