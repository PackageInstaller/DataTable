namespace VGame.UniScript.Impl
{
	public static class GS_StatAPConsumedSystem
	{
		public static void OnSelfBattleEvent(this GS_StatAPConsumed self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0085;
			IL_0085:
			num = 9;
			goto IL_0009;
			IL_0009:
			CBattlePoint cBattlePoint = default;
			NumericComponent numericComponent = default;
			object obj = default;
			TeamEntity teamEntity = default;
			object obj4 = default;
			GS_StatAPConsumed gS_StatAPConsumed2 = default;
			FP fP2 = default;
			Entity entity2 = default;
			while (true)
			{
				object obj2;
				GS_StatAPConsumed gS_StatAPConsumed;
				FP fP;
				object obj3;
				switch (num)
				{
				case 6:
					if (!((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						return;
					}
					num = 3;
					continue;
				case 9:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					numericComponent = (NumericComponent)obj;
					if (numericComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0112;
				case 12:
					teamEntity = obj4 as TeamEntity;
					if (argv.Team != teamEntity)
					{
						return;
					}
					if (teamEntity != null)
					{
						num = 7;
						continue;
					}
					obj2 = null;
					goto IL_020b;
				case 10:
					gS_StatAPConsumed2.tempAp = fP2;
					goto IL_0112;
				case 1:
				{
					FP fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35));
					gS_StatAPConsumed = self;
					fP = (gS_StatAPConsumed.tempAp) + (fP3);
					if (TraceRt.On)
					{
						fP2 = fP;
						gS_StatAPConsumed2 = gS_StatAPConsumed;
						num = 2;
						continue;
					}
					goto IL_0229;
				}
				case 4:
					obj3 = ((Entity)(entity2)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					goto IL_01fd;
				case 8:
					obj3 = null;
					goto IL_01fd;
				case 7:
					obj2 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_020b;
				case 2:
					gS_StatAPConsumed = gS_StatAPConsumed2;
					fP = __TraceHelpers.W_FP((fP2), (439290766));
					goto IL_0229;
				case 3:
				{
					Entity entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						entity2 = entity;
						num = 8;
					}
					else
					{
						entity2 = entity;
						num = 4;
					}
					continue;
				}
				case 11:
					{
						((FlowOutput)(self.exec)).Call((default));
						return;
					}
					IL_020b:
					obj = obj2;
					num = 0;
					continue;
					IL_01fd:
					obj4 = obj3;
					num = 12;
					continue;
					IL_0229:
					fP2 = fP;
					gS_StatAPConsumed2 = gS_StatAPConsumed;
					num = 10;
					continue;
					IL_0112:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-265393409), (-1731335285))));
			goto IL_0085;
		}

		public static void OnEnemyBattleEvent(this GS_StatAPConsumed self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_01c6;
			IL_01c6:
			num = 6;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			CBattlePoint cBattlePoint = default;
			GS_StatAPConsumed gS_StatAPConsumed2 = default;
			FP fP2 = default;
			NumericComponent numericComponent = default;
			object obj4 = default;
			Entity entity = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				GS_StatAPConsumed gS_StatAPConsumed;
				FP fP;
				object obj;
				switch (num)
				{
				case 10:
					obj3 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_0245;
				case 0:
					if (((ValueInput<bool>)(self.listenEnemy)).value)
					{
						if (teamEntity == null)
						{
							obj3 = null;
							goto IL_0245;
						}
						num = 10;
						continue;
					}
					return;
				case 6:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 9;
					continue;
				case 4:
					gS_StatAPConsumed = gS_StatAPConsumed2;
					fP = __TraceHelpers.W_FP((fP2), (505826522));
					goto IL_0263;
				case 11:
					numericComponent = (NumericComponent)obj4;
					if (numericComponent != null)
					{
						num = 12;
						continue;
					}
					goto IL_01ea;
				case 3:
					obj = null;
					goto IL_0237;
				case 9:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						num = 1;
						continue;
					}
					return;
				case 12:
				{
					FP fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1468429859), (1466438143))));
					gS_StatAPConsumed = self;
					fP = (gS_StatAPConsumed.tempAp) + (fP3);
					if (TraceRt.On)
					{
						fP2 = fP;
						gS_StatAPConsumed2 = gS_StatAPConsumed;
						num = 4;
						continue;
					}
					goto IL_0263;
				}
				case 1:
				{
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 3;
					}
					else
					{
						entity = entity2;
						num = 13;
					}
					continue;
				}
				case 5:
					gS_StatAPConsumed2.tempAp = fP2;
					goto IL_01ea;
				case 8:
					teamEntity = obj2 as TeamEntity;
					if (argv.Team == teamEntity)
					{
						num = 0;
						continue;
					}
					return;
				case 13:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_0237;
				case 7:
					{
						((FlowOutput)(self.exec)).Call((default));
						return;
					}
					IL_0263:
					fP2 = fP;
					gS_StatAPConsumed2 = gS_StatAPConsumed;
					num = 5;
					continue;
					IL_0237:
					obj2 = obj;
					num = 8;
					continue;
					IL_0245:
					obj4 = obj3;
					num = 11;
					continue;
					IL_01ea:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((413577521));
			goto IL_01c6;
		}
	}
}
