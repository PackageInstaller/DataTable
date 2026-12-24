namespace VGame.UniScript.Impl
{
	public static class GS_TacticStopSystem
	{
		public static void OnBattlePointEvent(this GS_TacticStop self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_004a;
			IL_004a:
			num = 2;
			goto IL_000b;
			IL_000b:
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					bool flag = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1020);
					bool flag2 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1004);
					if (flag || flag2)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 2:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					GS_TacticStopSystem.OnTriggered((GS_TacticStop)(self));
					return;
				}
				break;
			}
			TraceRt.E0((158249333));
			goto IL_004a;
		}

		public static void OnPSkillUnInit(this GS_TacticStop self, Evt_PSkillUnInitEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 3;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (buffGraph.buff != argv.buff)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					GS_TacticStopSystem.OnTriggered((GS_TacticStop)(self));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1520008476), (-1271578129))));
			goto IL_0062;
		}

		private static void OnTriggered(GS_TacticStop self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0070;
			IL_0070:
			num = 5;
			goto IL_000c;
			IL_000c:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (((Entity)(entity)).GetComponent<BuffComponent>() != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((BuffComponent)(((Entity)(entity)).GetComponent<BuffComponent>())).RemoveBuff((SimpleBuff)(buffGraph.buff));
					return;
				case 7:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity != null && buffGraph != null)
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					((PassiveSkillInstance)(passiveSkillInstance)).RemoveLogic();
					return;
				case 1:
					obj = buffGraph.buff.ownerSkill;
					goto IL_0175;
				case 5:
					((FlowOutput)(self.end)).Call((default));
					if (((ValueInput<bool>)(self.destroyOnEnd)).value)
					{
						num = 0;
						continue;
					}
					return;
				case 8:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					num = ((passiveSkillInstance == null) ? 7 : 6);
					continue;
				case 0:
					{
						buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
						if (buffGraph != null)
						{
							num = 1;
							continue;
						}
						obj = null;
						goto IL_0175;
					}
					IL_0175:
					obj2 = obj;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((77440386));
			goto IL_0070;
		}
	}
}
