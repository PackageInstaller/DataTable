namespace VGame.UniScript.Impl
{
	public static class GS_OnTurnSystem
	{
		public static void OnBattleEvent(this GS_OnTurn self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_026c;
			IL_026c:
			num = 14;
			goto IL_000c;
			IL_000c:
			BattleScriptComponent battleScriptComponent2 = default;
			CBattlePoint cBattlePoint = default;
			BattleTurnInfo battleTurnInfo = default;
			Entity entity2 = default;
			Entity entity = default;
			int num2 = default;
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity2 = default;
			Unit unit = default;
			Unit unit4 = default;
			object obj = default;
			Unit unit3 = default;
			while (true)
			{
				Unit unit2;
				object obj2;
				object obj3;
				switch (num)
				{
				case 5:
					if (((BattleScriptComponent)(battleScriptComponent2)).IsRealStartBattle())
					{
						num = 19;
						continue;
					}
					goto IL_00d0;
				case 7:
					if (!((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(1077267027 ^ 0x4035CE43)))
					{
						return;
					}
					num = 8;
					continue;
				case 18:
					unit2 = ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent2)).GetTeam((battleTurnInfo.AttackerTeamID)))).GetCurMainMember();
					goto IL_037f;
				case 3:
				{
					bool flag = entity2 == entity;
					bool flag2 = ((ValueInput<bool>)(self.listenFriend)).value;
					if (flag | flag2)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 10:
					num2 = ((BattleScriptComponent)(battleScriptComponent)).GetCurExecutant();
					if (num2 == -1)
					{
						return;
					}
					num = 6;
					continue;
				case 17:
					entity = ((Node)(self)).GraphAgent<Entity>();
					battleScriptComponent2 = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					entity2 = null;
					if (battleScriptComponent2 != null)
					{
						num = 5;
						continue;
					}
					goto IL_00d0;
				case 16:
					obj2 = ((Entity)(teamEntity2)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0363;
				case 0:
					obj2 = null;
					goto IL_0363;
				case 12:
					unit = unit4;
					if (unit != null)
					{
						num = 15;
						continue;
					}
					return;
				case 1:
					((FlowOutput)(self.exec)).Call((default));
					return;
				case 19:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent2)).GetTurnInfo();
					num = ((!((BattleTurnInfo)(battleTurnInfo)).bPerform) ? 18 : 2);
					continue;
				case 8:
					obj3 = ((Node)(self)).GraphAgent<Unit>();
					if (obj3 == null)
					{
						unit4 = (Unit)obj3;
						num = 13;
						continue;
					}
					goto IL_0371;
				case 13:
				{
					TeamEntity teamEntity = ((Node)(self)).GraphAgent<TeamEntity>();
					if (teamEntity == null)
					{
						teamEntity2 = teamEntity;
						num = 0;
					}
					else
					{
						teamEntity2 = teamEntity;
						num = 16;
					}
					continue;
				}
				case 15:
					battleScriptComponent = ((Entity)(unit)).GetBattleScriptComponent();
					if (battleScriptComponent == null)
					{
						return;
					}
					num = 10;
					continue;
				case 11:
					obj3 = obj as Unit;
					goto IL_0371;
				case 4:
					entity2 = unit3;
					goto IL_00d0;
				case 2:
					unit2 = battleTurnInfo.PerformAtker;
					goto IL_037f;
				case 14:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					{
						if (num2 == ((BattleScriptComponent)(battleScriptComponent)).GetTeamIdxFromEntity((Entity)(unit)))
						{
							num = 17;
							continue;
						}
						return;
					}
					IL_0363:
					obj = obj2;
					num = 11;
					continue;
					IL_00d0:
					num = 3;
					continue;
					IL_0371:
					unit4 = (Unit)obj3;
					num = 12;
					continue;
					IL_037f:
					unit3 = unit2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((425411919));
			goto IL_026c;
		}
	}
}
