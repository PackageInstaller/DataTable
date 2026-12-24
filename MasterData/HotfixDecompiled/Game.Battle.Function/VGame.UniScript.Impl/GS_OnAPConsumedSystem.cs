namespace VGame.UniScript.Impl
{
	public static class GS_OnAPConsumedSystem
	{
		public static void OnSelfBattleEvent(this GS_OnAPConsumed self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_01cd;
			IL_01cd:
			num = 14;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent = default;
			FP fP2 = default;
			GS_OnAPConsumed gS_OnAPConsumed2 = default;
			object obj3 = default;
			TeamEntity teamEntity = default;
			CBattlePoint cBattlePoint = default;
			object obj5 = default;
			Entity entity = default;
			object obj2 = default;
			while (true)
			{
				GS_OnAPConsumed gS_OnAPConsumed;
				FP fP;
				object obj;
				object obj6;
				object obj4;
				switch (num)
				{
				case 6:
					gS_OnAPConsumed = self;
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1468429859), (1466438143))));
					if (TraceRt.On)
					{
						fP2 = fP;
						gS_OnAPConsumed2 = gS_OnAPConsumed;
						num = 3;
						continue;
					}
					goto IL_02b2;
				case 4:
					numericComponent = (NumericComponent)obj3;
					if (numericComponent != null)
					{
						num = 6;
						continue;
					}
					goto IL_0250;
				case 7:
					gS_OnAPConsumed2.lastApConsumed = fP2;
					goto IL_0250;
				case 9:
					obj = null;
					goto IL_0278;
				case 5:
					if (((ValueInput<bool>)(self.backTrigger)).value)
					{
						goto IL_0055;
					}
					if (teamEntity == null)
					{
						obj6 = null;
						goto IL_0286;
					}
					num = 1;
					continue;
				case 13:
					obj4 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_0294;
				case 3:
					gS_OnAPConsumed = gS_OnAPConsumed2;
					fP = __TraceHelpers.W_FP((fP2), (492965499));
					goto IL_02b2;
				case 14:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 15;
					continue;
				case 15:
					if (!((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						return;
					}
					num = 8;
					continue;
				case 1:
					obj6 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_0286;
				case 11:
					teamEntity = obj5 as TeamEntity;
					if (argv.Team == teamEntity)
					{
						num = 5;
						continue;
					}
					return;
				case 8:
				{
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 9;
					}
					else
					{
						entity = entity2;
						num = 2;
					}
					continue;
				}
				case 10:
					if (obj2 != argv.Unit)
					{
						return;
					}
					goto IL_0055;
				case 2:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_0278;
				case 12:
					{
						((FlowOutput)(self.exec)).Call((default));
						return;
					}
					IL_0250:
					num = 12;
					continue;
					IL_0294:
					obj3 = obj4;
					num = 4;
					continue;
					IL_0278:
					obj5 = obj;
					num = 11;
					continue;
					IL_0286:
					obj2 = obj6;
					num = 10;
					continue;
					IL_02b2:
					fP2 = fP;
					gS_OnAPConsumed2 = gS_OnAPConsumed;
					num = 7;
					continue;
					IL_0055:
					if (teamEntity == null)
					{
						obj4 = null;
						goto IL_0294;
					}
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1248372322), (1559140923))));
			goto IL_01cd;
		}

		public static void OnEnemyBattleEvent(this GS_OnAPConsumed self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_0009;
			}
			goto IL_0064;
			IL_0064:
			num = 1;
			goto IL_0009;
			IL_0009:
			GS_OnAPConsumed gS_OnAPConsumed2 = default;
			FP fP2 = default;
			TeamEntity teamEntity = default;
			Entity entity2 = default;
			CBattlePoint cBattlePoint = default;
			object obj4 = default;
			NumericComponent numericComponent = default;
			object obj6 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj5;
				GS_OnAPConsumed gS_OnAPConsumed;
				FP fP;
				object obj2;
				switch (num)
				{
				case 8:
					gS_OnAPConsumed2.lastApConsumed = fP2;
					goto IL_01cd;
				case 0:
					obj3 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_028a;
				case 11:
					if (!((ValueInput<bool>)(self.listenEnemy)).value)
					{
						return;
					}
					num = 4;
					continue;
				case 15:
					obj5 = null;
					goto IL_027c;
				case 10:
				{
					Entity entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						entity2 = entity;
						num = 15;
					}
					else
					{
						entity2 = entity;
						num = 14;
					}
					continue;
				}
				case 3:
					if (!((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						return;
					}
					num = 10;
					continue;
				case 13:
					if (obj4 != argv.Unit)
					{
						return;
					}
					goto IL_00f9;
				case 5:
					gS_OnAPConsumed = self;
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35));
					if (TraceRt.On)
					{
						fP2 = fP;
						gS_OnAPConsumed2 = gS_OnAPConsumed;
						num = 16;
						continue;
					}
					goto IL_02b6;
				case 6:
					teamEntity = obj6 as TeamEntity;
					if (argv.Team == teamEntity)
					{
						num = 11;
						continue;
					}
					return;
				case 1:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 3;
					continue;
				case 14:
					obj5 = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_027c;
				case 4:
					if (((ValueInput<bool>)(self.backTrigger)).value)
					{
						goto IL_00f9;
					}
					if (teamEntity != null)
					{
						num = 0;
						continue;
					}
					obj3 = null;
					goto IL_028a;
				case 9:
					obj2 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_0298;
				case 16:
					gS_OnAPConsumed = gS_OnAPConsumed2;
					fP = __TraceHelpers.W_FP((fP2), (442752491));
					goto IL_02b6;
				case 7:
					numericComponent = (NumericComponent)obj;
					if (numericComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_01cd;
				case 2:
					{
						((FlowOutput)(self.exec)).Call((default));
						return;
					}
					IL_028a:
					obj4 = obj3;
					num = 13;
					continue;
					IL_027c:
					obj6 = obj5;
					num = 6;
					continue;
					IL_02b6:
					fP2 = fP;
					gS_OnAPConsumed2 = gS_OnAPConsumed;
					num = 8;
					continue;
					IL_00f9:
					if (teamEntity != null)
					{
						num = 9;
						continue;
					}
					obj2 = null;
					goto IL_0298;
					IL_0298:
					obj = obj2;
					num = 7;
					continue;
					IL_01cd:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((155349443));
			goto IL_0064;
		}
	}
}
