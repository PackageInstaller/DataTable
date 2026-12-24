namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class LogicLateUpdateEvent : AEvent<Evt_LateUpdate>
	{
		protected unsafe override void Run(Scene scene, Evt_LateUpdate evt)
		{
			int num = 2;
			float num2 = default;
			float num4 = default;
			EffectSystem effectSystem = default;
			Scene scene2 = default;
			while (true)
			{
				FP fP;
				float num3;
				switch (num)
				{
				case 0:
				{
					num2 = num4;
					EffectSystem effectSystem2 = ET.Singleton<EffectSystem>.Instance;
					if (effectSystem2 == null)
					{
						effectSystem = effectSystem2;
						num = 4;
					}
					else
					{
						effectSystem = effectSystem2;
						num = 5;
					}
					break;
				}
				case 4:
					return;
				default:
					scene2 = ((Scene)(scene)).CurrentScene();
					num = ((scene2 == null) ? 3 : 1);
					break;
				case 3:
					fP = EngineTime.deltaTime;
					num3 = ((FP*)((nint)(&fP)))->AsFloat();
					goto IL_00a4;
				case 1:
					fP = LogicUpdateEvent.PresentationDeltaTime((Scene)(scene2));
					num3 = ((FP*)((nint)(&fP)))->AsFloat();
					goto IL_00a4;
				case 5:
					{
						((EffectSystem)(effectSystem)).Update((num2));
						return;
					}
					IL_00a4:
					num4 = num3;
					num = 0;
					break;
				}
			}
		}
	}
}
