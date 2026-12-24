namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class TeamShowUnitEvent_Member : AEvent<Evt_TeamShowUnit>
	{
		protected override void Run(Scene scene, Evt_TeamShowUnit argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 16;
				goto IL_000c;
			}
			goto IL_03b7;
			IL_03b7:
			num = 13;
			goto IL_000c;
			IL_000c:
			ref Evt_TeamMemberStateChange reference11 = default;
			int unitId = default;
			Evt_TeamMemberStateChange evt_TeamMemberStateChange = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			ref Evt_TeamMemberStateChange reference9 = default;
			ref Evt_TeamMemberStateChange reference10 = default;
			int teamId2 = default;
			Unit unit = default;
			ref Evt_TeamMemberStateChange reference2 = default;
			Unit unit2 = default;
			object obj = default;
			object obj3 = default;
			Scene scene5 = default;
			EventSystem eventSystem8 = default;
			Scene scene10 = default;
			ref Evt_ResumeUnitLogic reference12 = default;
			int unitId2 = default;
			Evt_ResumeUnitLogic evt_ResumeUnitLogic = default;
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity2 = default;
			EventSystem eventSystem2 = default;
			Scene scene3 = default;
			ref Evt_ResumeUnitLogic reference4 = default;
			EventSystem eventSystem5 = default;
			Scene scene7 = default;
			ref Evt_ResumeUnitLogic reference6 = default;
			EventSystem eventSystem7 = default;
			Scene scene9 = default;
			ref Evt_ResumeUnitLogic reference7 = default;
			int teamId = default;
			Unit unit3 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				ref Evt_TeamMemberStateChange reference8;
				int num5;
				object obj4;
				object obj2;
				EventSystem eventSystem;
				Scene scene2;
				ref Evt_ResumeUnitLogic reference3;
				int num3;
				EventSystem eventSystem4;
				Scene scene6;
				ref Evt_ResumeUnitLogic reference5;
				int num4;
				ref Evt_TeamMemberStateChange reference;
				int num2;
				switch (num)
				{
				case 14:
				{
					reference11.UnitId = unitId;
					evt_TeamMemberStateChange.bShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					Evt_TeamMemberStateChange evt_TeamMemberStateChange2 = evt_TeamMemberStateChange;
					((EventDispatcherComponent)(eventDispatcherComponent)).FireLogicAndViewEvent((evt_TeamMemberStateChange2));
					goto IL_03ab;
				}
				case 15:
					reference8 = ref reference9;
					num5 = 0;
					goto IL_0435;
				case 4:
				{
					reference10.TeamId = teamId2;
					evt_TeamMemberStateChange.Unit = argv.unit;
					Unit unit5 = argv.unit;
					if (unit5 == null)
					{
						unit = unit5;
						reference2 = ref evt_TeamMemberStateChange;
						num = 12;
					}
					else
					{
						unit = unit5;
						reference2 = ref evt_TeamMemberStateChange;
						num = 22;
					}
					continue;
				}
				case 21:
					obj4 = ((Entity)(unit2)).RootDispatcher();
					goto IL_0407;
				case 23:
					obj4 = obj;
					if (obj4 == null)
					{
						obj3 = obj4;
						num = 21;
						continue;
					}
					goto IL_0407;
				case 13:
				{
					unit2 = argv.unit;
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_SetGoShowState
					{
						unit = unit2,
						bShow = ((byte)(1) != 0),
						IgnoreTS = ((TeamEntity)(argv.team)).bInForceChange,
						bIgnoreEff = argv.bIgnoreEff
					}));
					Scene scene4 = ((Entity)(unit2)).ClientScene();
					if (scene4 == null)
					{
						scene5 = scene4;
						num = 5;
					}
					else
					{
						scene5 = scene4;
						num = 11;
					}
					continue;
				}
				case 11:
					obj2 = ((Entity)(scene5)).GetComponent<EventDispatcherComponent>();
					goto IL_03eb;
				case 9:
				{
					EventSystem eventSystem9 = eventSystem8;
					Scene scene11 = scene10;
					reference12.UnitId = unitId2;
					((EventSystem)(eventSystem9)).Publish((Scene)(scene11), (evt_ResumeUnitLogic));
					battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				case 17:
					((BattleScriptComponent)(battleScriptComponent)).RecordCharacterOnStage((TeamEntity)(argv.team), (Unit)(unit2));
					return;
				case 19:
					reference8 = ref reference9;
					num5 = ((TeamEntity)(teamEntity2)).TeamId;
					goto IL_0435;
				case 3:
					eventSystem = eventSystem2;
					scene2 = scene3;
					reference3 = ref reference4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_049d;
				case 5:
					obj2 = null;
					goto IL_03eb;
				case 1:
					eventSystem4 = eventSystem5;
					scene6 = scene7;
					reference5 = ref reference6;
					num4 = 0;
					goto IL_04d9;
				case 0:
				{
					evt_TeamMemberStateChange = new Evt_TeamMemberStateChange
					{
						team = argv.team
					};
					TeamEntity team2 = argv.team;
					if (team2 == null)
					{
						teamEntity2 = team2;
						reference9 = ref evt_TeamMemberStateChange;
						num = 15;
					}
					else
					{
						teamEntity2 = team2;
						reference9 = ref evt_TeamMemberStateChange;
						num = 19;
					}
					continue;
				}
				case 12:
					reference = ref reference2;
					num2 = 0;
					goto IL_0465;
				case 7:
					if (!((BattleScriptComponent)(battleScriptComponent)).BWaitRoundStart)
					{
						num = 17;
						continue;
					}
					return;
				case 2:
					if (((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
					{
						num = 7;
						continue;
					}
					return;
				case 20:
				{
					EventSystem eventSystem6 = eventSystem7;
					Scene scene8 = scene9;
					reference7.TeamId = teamId;
					evt_ResumeUnitLogic.unit = argv.unit;
					Unit unit4 = argv.unit;
					if (unit4 == null)
					{
						unit3 = unit4;
						reference6 = ref evt_ResumeUnitLogic;
						scene7 = scene8;
						eventSystem5 = eventSystem6;
						num = 1;
					}
					else
					{
						unit3 = unit4;
						reference6 = ref evt_ResumeUnitLogic;
						scene7 = scene8;
						eventSystem5 = eventSystem6;
						num = 10;
					}
					continue;
				}
				case 8:
					eventDispatcherComponent = (EventDispatcherComponent)obj3;
					if (eventDispatcherComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_03ab;
				case 10:
					eventSystem4 = eventSystem5;
					scene6 = scene7;
					reference5 = ref reference6;
					num4 = ((Unit)(unit3)).LogicId;
					goto IL_04d9;
				case 6:
				{
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					evt_ResumeUnitLogic = new Evt_ResumeUnitLogic
					{
						team = argv.team
					};
					TeamEntity team = argv.team;
					if (team == null)
					{
						teamEntity = team;
						reference4 = ref evt_ResumeUnitLogic;
						scene3 = scene;
						eventSystem2 = eventSystem3;
						num = 3;
					}
					else
					{
						teamEntity = team;
						reference4 = ref evt_ResumeUnitLogic;
						scene3 = scene;
						eventSystem2 = eventSystem3;
						num = 18;
					}
					continue;
				}
				case 18:
					eventSystem = eventSystem2;
					scene2 = scene3;
					reference3 = ref reference4;
					num3 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_049d;
				case 22:
					{
						reference = ref reference2;
						num2 = ((Unit)(unit)).LogicId;
						goto IL_0465;
					}
					IL_03eb:
					obj = obj2;
					num = 23;
					continue;
					IL_03ab:
					num = 6;
					continue;
					IL_0435:
					teamId2 = num5;
					reference10 = ref reference8;
					num = 4;
					continue;
					IL_0465:
					unitId = num2;
					reference11 = ref reference;
					num = 14;
					continue;
					IL_0407:
					obj3 = obj4;
					num = 8;
					continue;
					IL_04d9:
					unitId2 = num4;
					reference12 = ref reference5;
					scene10 = scene6;
					eventSystem8 = eventSystem4;
					num = 9;
					continue;
					IL_049d:
					teamId = num3;
					reference7 = ref reference3;
					scene9 = scene2;
					eventSystem7 = eventSystem;
					num = 20;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1337227407), (1657506100))));
			goto IL_03b7;
		}
	}
}
