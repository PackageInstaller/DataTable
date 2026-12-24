namespace VGame.FunctionView
{
	public sealed class ProgressSink : IProgress<float>
	{
		public void Report(float value)
		{
			int num = 0;
			YIUIComponent yIUIComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 4;
					}
					else
					{
						yIUIComponent = instance;
						num = 1;
					}
					break;
				}
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(yIUIComponent)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 4:
					return;
				case 3:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_LoadingProgress
					{
						Percent = value
					}));
					return;
				}
			}
		}
	}
}
