namespace VGame.UniScript.Impl
{
	public class AT_FirePointEventHandler : ASimpleTaskHandler<AT_FirePointEvent>
	{
		protected unsafe override void OnExecute(AT_FirePointEvent task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 14;
				goto IL_000c;
			}
			goto IL_0342;
			IL_0342:
			num = 6;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			Scene scene = default;
			Evt_MacroBattleSkillUISwitch evt_MacroBattleSkillUISwitch = default;
			ref Evt_PointEvent reference3 = default;
			int teamId = default;
			Evt_PointEvent evt_PointEvent = default;
			Entity entity = default;
			Unit unit = default;
			FSMComponent fSMComponent = default;
			ref Evt_PointEvent reference2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				int num4;
				ref Evt_PointEvent reference;
				int num3;
				switch (num)
				{
				case 15:
					if (task.EvtID == BPDef.ParryID_Light)
					{
						return;
					}
					num = 2;
					continue;
				case 9:
					if (num2 != 0)
					{
						return;
					}
					goto IL_0079;
				case 17:
					((EventSystem)(Singleton<EventSystem>.Instance)).PublishPresentation((Scene)(scene), in *(Evt_MacroBattleSkillUISwitch*)((UIntPtr)(&evt_MacroBattleSkillUISwitch)));
					return;
				case 5:
				{
					reference3.TeamId = teamId;
					evt_PointEvent.EventID = task.EvtID;
					evt_PointEvent.IsTeam = task.IsTeamEvent;
					Evt_PointEvent evt_PointEvent2 = evt_PointEvent;
					bool flag = AT_FirePointEventHandler.TryCreateSkillUIEvent((evt_PointEvent2), out *(Evt_MacroBattleSkillUISwitch*)((UIntPtr)(&evt_MacroBattleSkillUISwitch)));
					scene = ((Entity)(entity)).DomainScene();
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (evt_PointEvent2));
					((Entity)(entity)).FireBattlePoint((evt_PointEvent2));
					if (flag)
					{
						num = 17;
						continue;
					}
					return;
				}
				case 11:
					unit = ((Task)(task)).Agent<Entity>() as Unit;
					if (unit != null)
					{
						num = 7;
						continue;
					}
					goto IL_0079;
				case 8:
					num4 = ((((FSMComponent)(fSMComponent)).CurrentLeafStateTag() == (cfg.action.EActionType)9) ? 1 : 0);
					goto IL_0382;
				case 12:
					reference = ref reference2;
					num3 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_03ac;
				case 18:
					if (task.EvtID == BPDef.BreakDefense)
					{
						return;
					}
					num = 10;
					continue;
				case 7:
				{
					FSMComponent fSMComponent2 = ((Entity)(unit)).GetComponent<FSMComponent>();
					if (fSMComponent2 == null)
					{
						fSMComponent = fSMComponent2;
						num = 0;
					}
					else
					{
						fSMComponent = fSMComponent2;
						num = 8;
					}
					continue;
				}
				case 2:
					entity = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(0))) != 0, ((task.IsEnemyEvent ? ((byte)1) : ((byte)0))) != 0);
					teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = (entity as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity)).LogicIdOrZero()
					};
					if (teamEntity == null)
					{
						reference2 = ref evt_PointEvent;
						num = 3;
					}
					else
					{
						reference2 = ref evt_PointEvent;
						num = 12;
					}
					continue;
				case 13:
					if (task.EvtID == BPDef.HurtFloatID)
					{
						return;
					}
					num = 18;
					continue;
				case 0:
					num4 = 0;
					goto IL_0382;
				case 6:
					if (task.EvtID == BPDef.DodgeID)
					{
						num = 11;
						continue;
					}
					goto IL_0079;
				case 1:
					if (task.EvtID == BPDef.HurtID)
					{
						return;
					}
					num = 13;
					continue;
				case 3:
					reference = ref reference2;
					num3 = 0;
					goto IL_03ac;
				case 4:
					if (task.EvtID == BPDef.ParryID_Mid)
					{
						return;
					}
					num = 15;
					continue;
				case 10:
					if (task.EvtID == BPDef.ParryID_Heavy)
					{
						return;
					}
					num = 4;
					continue;
				case 16:
					{
						if (task.EvtID != BPDef.SwordPlayID)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_03ac:
					teamId = num3;
					reference3 = ref reference;
					num = 5;
					continue;
					IL_0382:
					num2 = num4;
					num = 9;
					continue;
					IL_0079:
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((93143217), (917237255))));
			goto IL_0342;
		}

		private unsafe static bool TryCreateSkillUIEvent(Evt_PointEvent evt, out Evt_MacroBattleSkillUISwitch result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_0076;
			IL_0076:
			num = 16;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			object obj6 = default;
			BattleTurnInfo battleTurnInfo = default;
			Unit unit = default;
			PassiveSkillInstance overridePSkill = default;
			object obj2 = default;
			object obj5 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 12:
					return AT_FirePointEventHandler.TryCreateChangeDefSkillUIEvent((evt), ((flag ? ((byte)1) : ((byte)0))) != 0, out *(Evt_MacroBattleSkillUISwitch*)((UIntPtr)Unsafe.AsPointer(ref result)));
				case 14:
					return (byte)(0) != 0;
				case 9:
					obj3 = ((BattleScriptComponent)(obj6)).GetSkillSourceTurn((Unit)(evt.Unit), (TeamEntity)(evt.Team));
					goto IL_0300;
				case 15:
					((PassiveSkillInstance)(battleTurnInfo.PSkill)).AdvanceShowState();
					goto IL_010e;
				case 7:
				{
					flag = evt.EventID == 30001;
					Unit unit2 = evt.Unit;
					if (unit2 == null)
					{
						unit = unit2;
						num = 10;
					}
					else
					{
						unit = unit2;
						num = 0;
					}
					continue;
				}
				case 16:
					result = default;
					if (evt.EventID != 30001)
					{
						num = 2;
						continue;
					}
					goto IL_01d6;
				case 2:
					if (evt.EventID != 30004)
					{
						num = 14;
						continue;
					}
					goto IL_01d6;
				case 10:
					obj = null;
					goto IL_02d6;
				case 5:
					if (!((Entity)(overridePSkill)).IsDisposed)
					{
						num = 4;
						continue;
					}
					goto IL_0179;
				case 6:
					battleTurnInfo = (BattleTurnInfo)obj2;
					num = ((battleTurnInfo == null) ? 12 : 3);
					continue;
				case 13:
					obj3 = null;
					goto IL_0300;
				case 4:
					result.highlightSkillId = ((PassiveSkillInstance)(overridePSkill)).skillID;
					result.highlightSkillLv = ((PassiveSkillInstance)(overridePSkill)).level;
					goto IL_0179;
				case 11:
				{
					object obj4 = obj5;
					if (obj4 == null)
					{
						obj6 = obj4;
						num = 13;
					}
					else
					{
						obj6 = obj4;
						num = 9;
					}
					continue;
				}
				case 3:
					result = new Evt_MacroBattleSkillUISwitch
					{
						unit = battleTurnInfo.PerformAtker,
						UnitId = ((Unit)(battleTurnInfo.PerformAtker)).LogicId,
						skillId = ((PassiveSkillInstance)(battleTurnInfo.PSkill)).skillID,
						skillLv = ((PassiveSkillInstance)(battleTurnInfo.PSkill)).level,
						skillType = (BattleSkillType)(4),
						show = flag,
						showState = ((PassiveSkillInstance)(battleTurnInfo.PSkill)).showState
					};
					overridePSkill = battleTurnInfo.OverridePSkill;
					if (overridePSkill != null)
					{
						num = 5;
						continue;
					}
					goto IL_0179;
				case 0:
					obj = ((Entity)(unit)).GetBattleScriptComponent();
					goto IL_02d6;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0300:
					obj2 = obj3;
					num = 6;
					continue;
					IL_01d6:
					num = 7;
					continue;
					IL_0179:
					if (flag)
					{
						num = 15;
						continue;
					}
					goto IL_010e;
					IL_010e:
					num = 1;
					continue;
					IL_02d6:
					obj5 = obj;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((511931967));
			goto IL_0076;
		}

		private unsafe static bool TryCreateChangeDefSkillUIEvent(Evt_PointEvent evt, bool show, out Evt_MacroBattleSkillUISwitch result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_006a;
			IL_006a:
			num = 3;
			goto IL_000b;
			IL_000b:
			Unit unit4 = default;
			Unit unit = default;
			ChangeDefSkillInfo changeDefSkillInfo2 = default;
			int num3 = default;
			ChangeDefSkillInfo changeDefSkillInfo3 = default;
			Unit unit3 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				ChangeDefSkillInfo changeDefSkillInfo;
				int num2;
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 15:
					if (unit4 == unit)
					{
						goto IL_007a;
					}
					goto IL_01aa;
				case 17:
					changeDefSkillInfo2.bShowing = (byte)num3 != 0;
					num = (show ? 16 : 12);
					continue;
				case 13:
					if (changeDefSkillInfo3.bShowing == show)
					{
						goto IL_01c0;
					}
					if (!show)
					{
						num = 15;
						continue;
					}
					goto IL_01aa;
				case 0:
					if (AT_FirePointEventHandler.TryResolveChangeDefSkillInfo((evt), (Unit)(unit), out *(Unit*)((UIntPtr)(&unit4)), out *(ChangeDefSkillInfo*)((UIntPtr)(&changeDefSkillInfo3))))
					{
						num = 13;
						continue;
					}
					goto IL_01c0;
				case 11:
					obj = ((Unit)(unit3)).RootUnit;
					goto IL_024d;
				case 12:
					if (((Unit)(unit4)).ChangeDefSkillInfo == changeDefSkillInfo3)
					{
						num = 14;
						continue;
					}
					goto IL_019f;
				case 7:
					unit = (Unit)obj2;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_01c0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					((Unit)(unit4)).ChangeDefSkillInfo = (ChangeDefSkillInfo)(null);
					goto IL_019f;
				case 3:
				{
					result = default;
					Unit unit2 = evt.Unit;
					if (unit2 == null)
					{
						unit3 = unit2;
						num = 10;
					}
					else
					{
						unit3 = unit2;
						num = 11;
					}
					continue;
				}
				case 16:
					((PassiveSkillInstance)(changeDefSkillInfo3.PSkill)).AdvanceShowState();
					goto IL_019f;
				case 4:
					result = AT_FirePointEventHandler.CreateChangeDefSkillUIEvent((ChangeDefSkillInfo)(changeDefSkillInfo3), ((show ? ((byte)1) : ((byte)0))) != 0);
					changeDefSkillInfo = changeDefSkillInfo3;
					num2 = (show ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						changeDefSkillInfo2 = changeDefSkillInfo;
						num = 6;
						continue;
					}
					goto IL_0269;
				case 9:
					if (!AT_FirePointEventHandler.IsMatchingChangeDef((evt), (Unit)(unit), (ChangeDefSkillInfo)(changeDefSkillInfo3)))
					{
						num = 2;
						continue;
					}
					goto IL_007a;
				case 6:
					changeDefSkillInfo = changeDefSkillInfo2;
					num2 = TraceRt.WI((num3), (100850680));
					goto IL_0269;
				case 10:
					obj = null;
					goto IL_024d;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_01c0:
					num = 5;
					continue;
					IL_0269:
					num3 = num2;
					changeDefSkillInfo2 = changeDefSkillInfo;
					num = 17;
					continue;
					IL_01aa:
					num = 9;
					continue;
					IL_007a:
					num = 4;
					continue;
					IL_019f:
					num = 8;
					continue;
					IL_024d:
					obj2 = obj;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((86120369), (show ? 1 : 0));
			goto IL_006a;
		}

		private static bool TryResolveChangeDefSkillInfo(Evt_PointEvent evt, Unit unit, out Unit infoUnit, out ChangeDefSkillInfo info)
		{
			int num = 2;
			TeamEntity team = default;
			ref ChangeDefSkillInfo reference3 = default;
			Unit unit2 = default;
			object obj2 = default;
			ref ChangeDefSkillInfo reference = default;
			object obj = default;
			while (true)
			{
				object obj3;
				ref ChangeDefSkillInfo reference2;
				object obj4;
				switch (num)
				{
				case 7:
					infoUnit = null;
					team = evt.Team;
					if (team == null)
					{
						obj3 = null;
						goto IL_012b;
					}
					num = 1;
					break;
				case 4:
					reference2 = ref reference3;
					obj4 = ((Unit)(unit2)).ChangeDefSkillInfo;
					goto IL_0153;
				case 1:
					obj3 = ((TeamEntity)(team)).changeSkill;
					goto IL_012b;
				case 8:
					return (byte)(0) != 0;
				case 9:
				{
					infoUnit = ((TeamEntity)(team)).changeSkillNewMember;
					Unit obj5 = infoUnit;
					if (obj5 == null)
					{
						unit2 = obj5;
						reference3 = ref info;
						num = 5;
					}
					else
					{
						unit2 = obj5;
						reference3 = ref info;
						num = 4;
					}
					break;
				}
				case 5:
					reference2 = ref reference3;
					obj4 = null;
					goto IL_0153;
				default:
					info = ((Unit)(unit)).ChangeDefSkillInfo;
					num = ((info != null) ? 6 : 7);
					break;
				case 10:
					if (obj2 is CChangeDef)
					{
						num = 3;
						break;
					}
					goto IL_00eb;
				case 3:
					if (((TeamEntity)(team)).changeSkillOldMember != unit)
					{
						goto IL_00eb;
					}
					num = 9;
					break;
				case 6:
					infoUnit = unit;
					return (byte)(1) != 0;
				case 0:
					{
						reference = (ChangeDefSkillInfo)obj;
						return info != null;
					}
					IL_00eb:
					num = 8;
					break;
					IL_0153:
					obj = obj4;
					reference = ref reference2;
					num = 0;
					break;
					IL_012b:
					obj2 = obj3;
					num = 10;
					break;
				}
			}
		}

		private static bool IsMatchingChangeDef(Evt_PointEvent evt, Unit unit, ChangeDefSkillInfo info)
		{
			int num = 3;
			CChangeDef cChangeDef = default;
			object obj2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					cChangeDef = obj2 as CChangeDef;
					num = ((cChangeDef != null) ? 1 : 9);
					continue;
				case 5:
					if (((TeamEntity)(evt.Team)).changeSkillOldMember != unit)
					{
						num = 7;
						continue;
					}
					goto IL_0082;
				case 10:
					obj = null;
					goto IL_0136;
				case 7:
					return (byte)(0) != 0;
				case 2:
					num = ((info.ChangeDefID != 0) ? 6 : 8);
					continue;
				case 0:
					obj = ((TeamEntity)(teamEntity)).changeSkill;
					goto IL_0136;
				case 9:
					return (byte)(0) != 0;
				case 1:
					if (((TeamEntity)(evt.Team)).changeSkillNewMember != unit)
					{
						num = 5;
						continue;
					}
					goto IL_0082;
				case 6:
					return ((CChangeSkill)(cChangeDef)).Id == info.ChangeDefID;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_0136:
					obj2 = obj;
					num = 4;
					continue;
					IL_0082:
					num = 2;
					continue;
				}
				TeamEntity team = evt.Team;
				if (team == null)
				{
					teamEntity = team;
					num = 10;
				}
				else
				{
					teamEntity = team;
					num = 0;
				}
			}
		}

		private static Evt_MacroBattleSkillUISwitch CreateChangeDefSkillUIEvent(ChangeDefSkillInfo info, bool show)
		{
			return new Evt_MacroBattleSkillUISwitch
			{
				unit = info.OwnerUnit,
				UnitId = ((Unit)(info.OwnerUnit)).LogicId,
				skillId = ((PassiveSkillInstance)(info.PSkill)).skillID,
				skillLv = ((PassiveSkillInstance)(info.PSkill)).level,
				skillType = (BattleSkillType)ExprUtility.Add((2018297415), (-2018297411)),
				show = show,
				showState = ((PassiveSkillInstance)(info.PSkill)).showState
			};
		}
	}
}
