namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class MacroBattleSkillUISwitchEvent : AEvent<Evt_MacroBattleSkillUISwitch>
	{
		protected override void Run(Scene scene, Evt_MacroBattleSkillUISwitch evt)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num = ((!evt.show) ? 2 : 3);
					break;
				case 3:
					num3 = 1;
					goto IL_0063;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 0:
					{
						int state = num2;
						((EventDispatcherComponent)(((Entity)(((Entity)(scene)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BattleSkillUIItemSwitch
						{
							LogicId = evt.UnitId,
							state = state,
							skillId = evt.skillId,
							skillLv = evt.skillLv,
							showState = evt.showState,
							highlightSkillId = evt.highlightSkillId,
							highlightSkillLv = evt.highlightSkillLv,
							isStrategyTips = evt.isStrategyTips
						}));
						return;
					}
					IL_0063:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}
	}
}
