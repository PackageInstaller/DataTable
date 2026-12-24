namespace VGame.UniScript.Impl
{
	public class AT_SwitchCharacterShowHandler : ASimpleTaskHandler<AT_SwitchCharacterShow>
	{
		protected override void OnExecute(AT_SwitchCharacterShow task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0083;
			IL_0083:
			num = 2;
			goto IL_0009;
			IL_0009:
			TeamEntity teamEntity6 = default;
			AT_SwitchCharacterShow aT_SwitchCharacterShow2 = default;
			Unit unit = default;
			TeamEntity teamEntity4 = default;
			TeamEntity teamEntity3 = default;
			object obj4 = default;
			TeamComponent teamComponent = default;
			Unit unit4 = default;
			Unit unit2 = default;
			Entity entity2 = default;
			TeamEntity teamEntity = default;
			AT_SwitchCharacterShow aT_SwitchCharacterShow = default;
			object obj = default;
			while (true)
			{
				TeamEntity teamEntity7;
				AT_SwitchCharacterShow aT_SwitchCharacterShow3;
				object obj3;
				TeamEntity teamEntity2;
				object obj2;
				Entity entity3;
				Unit unit3;
				switch (num)
				{
				case 6:
					teamEntity7 = teamEntity6;
					aT_SwitchCharacterShow3 = aT_SwitchCharacterShow2;
					obj3 = unit;
					goto IL_01b8;
				case 7:
					teamEntity7 = teamEntity6;
					aT_SwitchCharacterShow3 = aT_SwitchCharacterShow2;
					obj3 = null;
					goto IL_01b8;
				case 5:
				{
					TeamEntity teamEntity5 = teamEntity4;
					if (!task.bMyTeam)
					{
						aT_SwitchCharacterShow2 = task;
						teamEntity6 = teamEntity5;
						num = 7;
					}
					else
					{
						aT_SwitchCharacterShow2 = task;
						teamEntity6 = teamEntity5;
						num = 6;
					}
					continue;
				}
				case 0:
					teamEntity3 = (TeamEntity)obj4;
					if (!task.bMyTeam)
					{
						num = 10;
						continue;
					}
					teamEntity2 = teamEntity3;
					goto IL_018a;
				case 3:
					obj2 = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					goto IL_017c;
				case 2:
					entity3 = ((Task)(task)).Agent<Entity>();
					unit4 = entity3 as Unit;
					unit3 = ((Unit)(unit4)).RootUnit;
					if (unit3 == null)
					{
						unit2 = unit3;
						entity2 = entity3;
						num = 4;
						continue;
					}
					goto IL_016c;
				case 4:
					entity3 = entity2;
					unit3 = unit4;
					goto IL_016c;
				case 8:
				{
					Entity entity = entity2;
					unit = unit2;
					teamComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>();
					if (teamComponent == null)
					{
						obj2 = null;
						goto IL_017c;
					}
					num = 3;
					continue;
				}
				case 10:
					teamEntity2 = ((TeamComponent)(teamComponent)).GetOtherTeam((((TeamEntity)(teamEntity3)).TeamId));
					goto IL_018a;
				case 9:
					{
						AT_SwitchCharacterShowHandler.SwitchTeamShow((TeamEntity)(teamEntity), (AT_SwitchCharacterShow)(aT_SwitchCharacterShow), (Unit)(obj));
						return;
					}
					IL_018a:
					teamEntity4 = teamEntity2;
					num = 5;
					continue;
					IL_016c:
					unit2 = unit3;
					entity2 = entity3;
					num = 8;
					continue;
					IL_017c:
					obj4 = obj2;
					num = 0;
					continue;
					IL_01b8:
					obj = obj3;
					aT_SwitchCharacterShow = aT_SwitchCharacterShow3;
					teamEntity = teamEntity7;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1705139499), (-1743033233))));
			goto IL_0083;
		}

		private static void SwitchTeamShow(TeamEntity team, AT_SwitchCharacterShow task, Unit self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_01a0;
			IL_01a0:
			num = 9;
			goto IL_000b;
			IL_000b:
			Unit unit2 = default;
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					AT_SwitchCharacterShowHandler.SetShowState((TeamEntity)(team), (Unit)(unit2), (((byte)(1))) != 0, (AT_SwitchCharacterShow)(task));
					return;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0126;
				case 11:
					if (!task.bIncludeOwner)
					{
						num = 5;
						continue;
					}
					goto IL_00a6;
				case 8:
					if (num2 < ((TeamEntity)(team)).TeamMember.Count)
					{
						num = 10;
						continue;
					}
					return;
				case 6:
					if (AT_SwitchCharacterShowHandler.IsOwner((Unit)(unit2), (Unit)(self)))
					{
						return;
					}
					goto IL_00bc;
				case 9:
					num = ((!task.bOpen) ? 4 : 2);
					continue;
				case 10:
					unit = ((TeamEntity)(team)).TeamMember[num2];
					if (self != null)
					{
						num = 11;
						continue;
					}
					goto IL_00a6;
				case 2:
					unit2 = ((TeamEntity)(team)).GetCurMainMember();
					if (unit2 != null)
					{
						if (self != null)
						{
							num = 0;
							continue;
						}
						goto IL_00bc;
					}
					return;
				case 12:
					AT_SwitchCharacterShowHandler.SetShowState((TeamEntity)(team), (Unit)(unit), (((byte)(0))) != 0, (AT_SwitchCharacterShow)(task));
					goto IL_0195;
				case 5:
					if (!AT_SwitchCharacterShowHandler.IsOwner((Unit)(unit), (Unit)(self)))
					{
						goto IL_00a6;
					}
					goto IL_0195;
				case 7:
					num2 += 1;
					goto IL_0126;
				case 0:
					{
						if (!task.bIncludeOwner)
						{
							num = 6;
							continue;
						}
						goto IL_00bc;
					}
					IL_0195:
					num = 7;
					continue;
					IL_0126:
					num = 8;
					continue;
					IL_00a6:
					num = 12;
					continue;
					IL_00bc:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((80545441));
			goto IL_01a0;
		}

		private static bool IsOwner(Unit member, Unit owner)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((Unit)(member)).RootUnit == owner;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((member != owner) ? 1 : 2);
			}
		}

		private static void SetShowState(TeamEntity team, Unit member, bool bShow, AT_SwitchCharacterShow task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00e4;
			IL_00e4:
			num = 1;
			goto IL_0008;
			IL_0008:
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PuppetOwnerComponent)(puppetOwnerComponent)).ShowAllPuppet(((task.bIgnoreEff ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
					return;
				case 1:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(team)).CurrentScene()), (new Evt_SetGoShowState
					{
						unit = member,
						bShow = bShow,
						IgnoreTS = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
						bIgnoreEff = task.bIgnoreEff
					}));
					puppetOwnerComponent = ((Entity)(member)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = ((!bShow) ? 0 : 3);
						continue;
					}
					return;
				case 0:
					((PuppetOwnerComponent)(puppetOwnerComponent)).HiddenAllPuppetWithCheckAssistantState(((task.bIgnoreEff ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
					return;
				}
				break;
			}
			TraceRt.E1((327969092), (bShow ? 1 : 0));
			goto IL_00e4;
		}
	}
}
