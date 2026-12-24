namespace VGame.UniScript.Impl
{
	public static class GS_DefaultAPChargeSystem
	{
		public static void OnPSkillInit(this GS_DefaultAPCharge self, Evt_PSkillInitEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_009b;
			IL_009b:
			num = 4;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (buffGraph.buff != argv.buff)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					PassiveSkillInstance ownerSkill = buffGraph.buff.ownerSkill;
					if (ownerSkill == null)
					{
						passiveSkillInstance = ownerSkill;
						num = 2;
					}
					else
					{
						passiveSkillInstance = ownerSkill;
						num = 3;
					}
					continue;
				}
				case 2:
					return;
				case 4:
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph == null)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					((PassiveSkillInstance)(passiveSkillInstance)).AddCharge(((ExprUtility.Xor((-2097817526), (-2097817525)))));
					return;
				}
				break;
			}
			TraceRt.E0((360496357));
			goto IL_009b;
		}

		public static void OnSelfBattleEvent(this GS_DefaultAPCharge self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0009;
			}
			goto IL_00a0;
			IL_00a0:
			num = 8;
			goto IL_0009;
			IL_0009:
			TeamEntity teamEntity = default;
			Entity entity = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			NumericComponent numericComponent = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			CBattlePoint cBattlePoint = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj4;
				switch (num)
				{
				case 9:
					teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					if (argv.Team != teamEntity)
					{
						return;
					}
					if (teamEntity != null)
					{
						num = 2;
						continue;
					}
					obj3 = null;
					goto IL_0255;
				case 1:
					obj4 = null;
					goto IL_0247;
				case 3:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance == null)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
				{
					int num2 = (int)(long)(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1468429859), (1466438143)))));
					((PassiveSkillInstance)(passiveSkillInstance)).AddCharge(((num2)));
					((Node)(self)).LogInfo((BattleLogTag)(ExprUtility.Add((-603827156), (603827175))), (string)("技能充能"), (num2));
					return;
				}
				case 6:
					obj4 = buffGraph.buff.ownerSkill;
					goto IL_0247;
				case 2:
					obj3 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_0255;
				case 7:
				{
					VGame.Battle.Model.BuffGraph obj5 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj5 == null)
					{
						buffGraph = obj5;
						num = 1;
					}
					else
					{
						buffGraph = obj5;
						num = 6;
					}
					continue;
				}
				case 10:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						return;
					}
					num = 9;
					continue;
				case 8:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 10;
						continue;
					}
					return;
				case 5:
					{
						numericComponent = (NumericComponent)obj;
						if (numericComponent != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_0255:
					obj = obj3;
					num = 5;
					continue;
					IL_0247:
					obj2 = obj4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((395790929));
			goto IL_00a0;
		}

		public static void OnEnemyBattleEvent(this GS_DefaultAPCharge self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00e0;
			IL_00e0:
			num = 4;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent = default;
			object obj = default;
			TeamEntity teamEntity = default;
			Entity entity = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj4 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 11:
					numericComponent = (NumericComponent)obj;
					if (numericComponent != null)
					{
						num = 10;
						continue;
					}
					return;
				case 0:
					teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0) as TeamEntity;
					if (argv.Team != teamEntity)
					{
						return;
					}
					if (teamEntity != null)
					{
						num = 2;
						continue;
					}
					obj2 = null;
					goto IL_0261;
				case 6:
					passiveSkillInstance = (PassiveSkillInstance)obj4;
					if (passiveSkillInstance == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						return;
					}
					num = 0;
					continue;
				case 8:
				{
					VGame.Battle.Model.BuffGraph obj5 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj5 == null)
					{
						buffGraph = obj5;
						num = 1;
					}
					else
					{
						buffGraph = obj5;
						num = 7;
					}
					continue;
				}
				case 7:
					obj3 = buffGraph.buff.ownerSkill;
					goto IL_0253;
				case 2:
					obj2 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_0261;
				case 4:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 9;
					continue;
				case 1:
					obj3 = null;
					goto IL_0253;
				case 10:
				{
					int num2 = (int)(long)(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35)));
					((PassiveSkillInstance)(passiveSkillInstance)).AddCharge(((num2)));
					((Node)(self)).LogInfo((BattleLogTag)(19), (string)("技能充能"), (num2));
					return;
				}
				case 9:
					{
						if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
						{
							num = 8;
							continue;
						}
						return;
					}
					IL_0261:
					obj = obj2;
					num = 11;
					continue;
					IL_0253:
					obj4 = obj3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((775692376), (-360214809))));
			goto IL_00e0;
		}
	}
}
