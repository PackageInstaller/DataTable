namespace VGame.UniScript.Impl
{
	public static class GS_RandAndCdSystem
	{
		public static void OnSelfBattleEvent(this GS_RandAndCd self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_00f5;
			IL_00f5:
			num = 13;
			goto IL_000c;
			IL_000c:
			Entity entity2 = default;
			NumericComponent numericComponent = default;
			object obj4 = default;
			CBattlePoint cBattlePoint = default;
			TeamEntity teamEntity = default;
			object obj7 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				object obj;
				object obj5;
				switch (num)
				{
				case 3:
					obj2 = ((Entity)(entity2)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					goto IL_027c;
				case 9:
					obj = null;
					goto IL_0252;
				case 11:
					numericComponent = (NumericComponent)obj4;
					if (numericComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					if (!((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						return;
					}
					num = 8;
					continue;
				case 2:
					teamEntity = obj7 as TeamEntity;
					if (argv.Team == teamEntity)
					{
						if (teamEntity != null)
						{
							num = 7;
							continue;
						}
						obj5 = null;
						goto IL_028a;
					}
					return;
				case 8:
				{
					VGame.Battle.Model.BuffGraph obj6 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj6 == null)
					{
						buffGraph = obj6;
						num = 9;
					}
					else
					{
						buffGraph = obj6;
						num = 12;
					}
					continue;
				}
				case 7:
					obj5 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_028a;
				case 13:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 6;
						continue;
					}
					return;
				case 10:
				{
					Entity entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						entity2 = entity;
						num = 5;
					}
					else
					{
						entity2 = entity;
						num = 3;
					}
					continue;
				}
				case 4:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (passiveSkillInstance == null)
					{
						return;
					}
					num = 10;
					continue;
				case 5:
					obj2 = null;
					goto IL_027c;
				case 0:
				{
					int num2 = (int)(long)(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1468429859), (1466438143)))));
					((PassiveSkillInstance)(passiveSkillInstance)).AddCharge(((num2)));
					((Node)(self)).LogInfo((BattleLogTag)(ExprUtility.Add((-603827156), (603827175))), (string)("技能充能"), (num2));
					return;
				}
				case 12:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_0252;
					}
					IL_028a:
					obj4 = obj5;
					num = 11;
					continue;
					IL_0252:
					obj3 = obj;
					num = 4;
					continue;
					IL_027c:
					obj7 = obj2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((146961911));
			goto IL_00f5;
		}

		public static void OnEnemyBattleEvent(this GS_RandAndCd self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_021c;
			IL_021c:
			num = 4;
			goto IL_000c;
			IL_000c:
			PassiveSkillInstance passiveSkillInstance = default;
			object obj5 = default;
			CBattlePoint cBattlePoint = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			Entity entity = default;
			NumericComponent numericComponent = default;
			object obj2 = default;
			TeamEntity teamEntity = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				object obj4;
				object obj6;
				switch (num)
				{
				case 12:
					passiveSkillInstance = (PassiveSkillInstance)obj5;
					if (passiveSkillInstance == null)
					{
						return;
					}
					num = 8;
					continue;
				case 4:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 0;
					continue;
				case 13:
				{
					VGame.Battle.Model.BuffGraph obj7 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj7 == null)
					{
						buffGraph = obj7;
						num = 9;
					}
					else
					{
						buffGraph = obj7;
						num = 5;
					}
					continue;
				}
				case 10:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_029d;
				case 2:
					numericComponent = (NumericComponent)obj2;
					if (numericComponent != null)
					{
						num = 11;
						continue;
					}
					return;
				case 11:
				{
					int num2 = (int)(long)(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35)));
					((PassiveSkillInstance)(passiveSkillInstance)).AddCharge(((num2)));
					((Node)(self)).LogInfo((BattleLogTag)(ExprUtility.Add((-603827156), (603827175))), (string)("技能充能"), (num2));
					return;
				}
				case 8:
				{
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 1;
					}
					else
					{
						entity = entity2;
						num = 10;
					}
					continue;
				}
				case 7:
					obj4 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_02ab;
				case 5:
					obj6 = buffGraph.buff.ownerSkill;
					goto IL_0273;
				case 9:
					obj6 = null;
					goto IL_0273;
				case 6:
					teamEntity = obj3 as TeamEntity;
					if (argv.Team == teamEntity)
					{
						if (teamEntity == null)
						{
							obj4 = null;
							goto IL_02ab;
						}
						num = 7;
						continue;
					}
					return;
				case 0:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						num = 13;
						continue;
					}
					return;
				case 1:
					{
						obj = null;
						goto IL_029d;
					}
					IL_029d:
					obj3 = obj;
					num = 6;
					continue;
					IL_0273:
					obj5 = obj6;
					num = 12;
					continue;
					IL_02ab:
					obj2 = obj4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((0x26E26734 ^ 926021007));
			goto IL_021c;
		}
	}
}
