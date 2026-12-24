namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class TeamHiddenUnitEvent_Member : AEvent<Evt_TeamHiddenUnit>
	{
		protected override void Run(Scene scene, Evt_TeamHiddenUnit argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_01ac;
			IL_01ac:
			num = 9;
			goto IL_000c;
			IL_000c:
			ref Evt_TeamMemberStateChange reference4 = default;
			Unit unit2 = default;
			ref Evt_TeamMemberStateChange reference2 = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			Scene scene3 = default;
			object obj4 = default;
			object obj = default;
			ref Evt_TeamMemberStateChange reference5 = default;
			int teamId = default;
			Evt_TeamMemberStateChange evt_TeamMemberStateChange = default;
			ref Evt_TeamMemberStateChange reference = default;
			int unitId = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				ref Evt_TeamMemberStateChange reference3;
				int num2;
				ref Evt_TeamMemberStateChange reference6;
				int num3;
				object obj2;
				object obj3;
				switch (num)
				{
				case 7:
					reference3 = ref reference4;
					num2 = ((Unit)(unit2)).LogicId;
					goto IL_02fd;
				case 10:
					reference6 = ref reference2;
					num3 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_02cd;
				case 3:
					reference6 = ref reference2;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02cd;
				case 9:
				{
					unit = argv.unit;
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_SetGoShowState
					{
						unit = unit,
						bShow = ((byte)(0) != 0),
						IgnoreTS = ((TeamEntity)(argv.team)).bInForceChange,
						bIgnoreEff = argv.bIgnoreEff
					}));
					Scene scene2 = ((Entity)(unit)).ClientScene();
					if (scene2 == null)
					{
						scene3 = scene2;
						num = 1;
					}
					else
					{
						scene3 = scene2;
						num = 0;
					}
					continue;
				}
				case 4:
					obj2 = obj4;
					if (obj2 == null)
					{
						obj = obj2;
						num = 6;
						continue;
					}
					goto IL_029f;
				case 1:
					obj3 = null;
					goto IL_0283;
				case 12:
					reference3 = ref reference4;
					num2 = 0;
					goto IL_02fd;
				case 11:
				{
					reference5.TeamId = teamId;
					evt_TeamMemberStateChange.Unit = argv.unit;
					Unit unit3 = argv.unit;
					if (unit3 == null)
					{
						unit2 = unit3;
						reference4 = ref evt_TeamMemberStateChange;
						num = 12;
					}
					else
					{
						unit2 = unit3;
						reference4 = ref evt_TeamMemberStateChange;
						num = 7;
					}
					continue;
				}
				case 0:
					obj3 = ((Entity)(scene3)).GetComponent<EventDispatcherComponent>();
					goto IL_0283;
				case 6:
					obj2 = ((Entity)(unit)).RootDispatcher();
					goto IL_029f;
				case 5:
				{
					evt_TeamMemberStateChange = new Evt_TeamMemberStateChange
					{
						team = argv.team
					};
					TeamEntity team = argv.team;
					if (team == null)
					{
						teamEntity = team;
						reference2 = ref evt_TeamMemberStateChange;
						num = 3;
					}
					else
					{
						teamEntity = team;
						reference2 = ref evt_TeamMemberStateChange;
						num = 10;
					}
					continue;
				}
				case 2:
					PauseUnitLogicEvent_Member.Apply((Unit)(argv.unit));
					goto IL_0130;
				case 14:
				{
					reference.UnitId = unitId;
					evt_TeamMemberStateChange.bShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Evt_TeamMemberStateChange evt_TeamMemberStateChange2 = evt_TeamMemberStateChange;
					((EventDispatcherComponent)(eventDispatcherComponent)).FireLogicAndViewEvent((evt_TeamMemberStateChange2));
					return;
				}
				case 13:
					{
						eventDispatcherComponent = (EventDispatcherComponent)obj;
						if (argv.bPauseLogic)
						{
							num = 2;
							continue;
						}
						goto IL_0130;
					}
					IL_029f:
					obj = obj2;
					num = 13;
					continue;
					IL_0130:
					if (eventDispatcherComponent != null)
					{
						num = 5;
						continue;
					}
					return;
					IL_02fd:
					unitId = num2;
					reference = ref reference3;
					num = 14;
					continue;
					IL_0283:
					obj4 = obj3;
					num = 4;
					continue;
					IL_02cd:
					teamId = num3;
					reference5 = ref reference6;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((28768954));
			goto IL_01ac;
		}
	}
}
