namespace VGame.FunctionView
{
	[Event(SceneType.Process)]
	public class ShaderWarmupProgressEvent : AEvent<Evt_ShaderWarmupProgress>
	{
		protected override void Run(Scene scene, Evt_ShaderWarmupProgress args)
		{
			ShaderWarmupProgressEvent.ShowProgress((args.Percent), ((args.IsStart ? ((byte)1) : ((byte)0))) != 0);
		}

		internal static void ShowProgress(int percent, bool isStart)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			YIUIComponent yIUIComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_00a6;
				case 5:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					if (isStart)
					{
						num = 4;
						break;
					}
					goto IL_0071;
				default:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 1;
					}
					else
					{
						yIUIComponent = instance;
						num = 3;
					}
					break;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_LoadingTipText
					{
						TipText = "正在编译着色器"
					}));
					goto IL_0071;
				case 3:
					obj = ((Entity)(yIUIComponent)).GetComponent<EventDispatcherComponent>();
					goto IL_00a6;
				case 0:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_LoadingProgress
						{
							Percent = ExprUtility.Divide((percent), (-1148162845))
						}));
						return;
					}
					IL_00a6:
					obj2 = obj;
					num = 5;
					break;
					IL_0071:
					num = 0;
					break;
				}
			}
		}
	}
}
