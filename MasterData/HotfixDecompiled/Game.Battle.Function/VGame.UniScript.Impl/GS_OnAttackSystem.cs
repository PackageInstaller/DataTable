namespace VGame.UniScript.Impl
{
	public static class GS_OnAttackSystem
	{
		public static void OnBattleEvent(this GS_OnAttack self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000c;
			}
			goto IL_036e;
			IL_036e:
			num = 4;
			goto IL_000c;
			IL_000c:
			CBattlePoint cBattlePoint = default;
			Unit unit2 = default;
			TeamEntity teamEntity = default;
			object obj5 = default;
			BattleScriptComponent battleScriptComponent2 = default;
			Unit unit = default;
			int num2 = default;
			BattleScriptComponent battleScriptComponent = default;
			Entity entity2 = default;
			BattleTurnInfo battleTurnInfo = default;
			Entity entity = default;
			object obj7 = default;
			object obj3 = default;
			Unit unit4 = default;
			while (true)
			{
				object obj6;
				object obj;
				object obj2;
				object obj4;
				Unit unit3;
				switch (num)
				{
				case 4:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 21;
					continue;
				case 21:
					if (!((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(1077267027 ^ 0x4035CE43)))
					{
						return;
					}
					num = 18;
					continue;
				case 14:
					obj6 = ((Node)(self)).GraphAgent<Unit>();
					if (obj6 == null)
					{
						unit2 = (Unit)obj6;
						num = 23;
						continue;
					}
					goto IL_0441;
				case 7:
					if (((ValueInput<bool>)(self.backTrigger)).value)
					{
						goto IL_0393;
					}
					if (teamEntity == null)
					{
						obj = null;
						goto IL_0417;
					}
					num = 11;
					continue;
				case 13:
					obj6 = obj5 as Unit;
					goto IL_0441;
				case 0:
					battleScriptComponent2 = ((Entity)(unit)).GetBattleScriptComponent();
					if (battleScriptComponent2 == null)
					{
						return;
					}
					num = 19;
					continue;
				case 19:
					num2 = ((BattleScriptComponent)(battleScriptComponent2)).GetCurExecutant();
					if (num2 != -1)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					obj2 = ((Entity)(teamEntity)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_0433;
				case 12:
					if (((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
					{
						num = 22;
						continue;
					}
					goto IL_01d7;
				case 16:
					obj4 = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_0409;
				case 10:
					unit3 = battleTurnInfo.PerformAtker;
					goto IL_044f;
				case 9:
					battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					entity = null;
					if (battleScriptComponent != null)
					{
						num = 12;
						continue;
					}
					goto IL_01d7;
				case 1:
					teamEntity = obj7 as TeamEntity;
					if (argv.Team != teamEntity)
					{
						return;
					}
					num = 7;
					continue;
				case 8:
				{
					bool flag = entity == entity2;
					bool flag2 = ((ValueInput<bool>)(self.listenFriend)).value;
					if (flag | flag2)
					{
						num = 24;
						continue;
					}
					return;
				}
				case 22:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					num = (((BattleTurnInfo)(battleTurnInfo)).bPerform ? 10 : 20);
					continue;
				case 3:
					if (num2 != ((BattleScriptComponent)(battleScriptComponent2)).GetTeamIdxFromEntity((Entity)(unit)))
					{
						return;
					}
					num = 9;
					continue;
				case 23:
					if (teamEntity != null)
					{
						num = 5;
						continue;
					}
					obj2 = null;
					goto IL_0433;
				case 24:
					((FlowOutput)(self.exec)).Call((default));
					return;
				case 18:
					entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						obj4 = null;
						goto IL_0409;
					}
					num = 16;
					continue;
				case 2:
					if (obj3 != argv.Unit)
					{
						return;
					}
					goto IL_0393;
				case 6:
					entity = unit4;
					goto IL_01d7;
				case 20:
					unit3 = ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((battleTurnInfo.AttackerTeamID)))).GetCurMainMember();
					goto IL_044f;
				case 15:
					unit = unit2;
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				case 11:
					{
						obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
						goto IL_0417;
					}
					IL_0433:
					obj5 = obj2;
					num = 13;
					continue;
					IL_0393:
					num = 14;
					continue;
					IL_0441:
					unit2 = (Unit)obj6;
					num = 15;
					continue;
					IL_0417:
					obj3 = obj;
					num = 2;
					continue;
					IL_044f:
					unit4 = unit3;
					num = 6;
					continue;
					IL_0409:
					obj7 = obj4;
					num = 1;
					continue;
					IL_01d7:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((254054335));
			goto IL_036e;
		}
	}
}
