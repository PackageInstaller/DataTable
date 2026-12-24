namespace VGame.UniScript.Impl
{
	public static class GS_CountAPConsumedSystem
	{
		public static void OnSelfEvent(this GS_CountAPConsumed self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_01dc;
			IL_01dc:
			num = 6;
			goto IL_000c;
			IL_000c:
			Entity entity2 = default;
			GS_CountAPConsumed gS_CountAPConsumed2 = default;
			NumericComponent numericComponent = default;
			GS_CountAPConsumed gS_CountAPConsumed = default;
			FP fP = default;
			GS_CountAPConsumed gS_CountAPConsumed4 = default;
			FP fP3 = default;
			object obj4 = default;
			TeamEntity teamEntity = default;
			object obj2 = default;
			CBattlePoint cBattlePoint = default;
			object obj6 = default;
			while (true)
			{
				GS_CountAPConsumed gS_CountAPConsumed3;
				FP fP2;
				GS_CountAPConsumed gS_CountAPConsumed5;
				FP fP4;
				object obj3;
				object obj;
				object obj5;
				switch (num)
				{
				case 14:
				{
					Entity entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						entity2 = entity;
						num = 1;
					}
					else
					{
						entity2 = entity;
						num = 7;
					}
					continue;
				}
				case 8:
					gS_CountAPConsumed3 = gS_CountAPConsumed2;
					fP2 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35));
					goto IL_0295;
				case 12:
					gS_CountAPConsumed5 = gS_CountAPConsumed;
					fP4 = __TraceHelpers.W_FP((fP), (160129302));
					goto IL_02b5;
				case 2:
					gS_CountAPConsumed5 = gS_CountAPConsumed4;
					fP4 = fP3;
					if (TraceRt.On)
					{
						fP = fP4;
						gS_CountAPConsumed = gS_CountAPConsumed5;
						num = 12;
						continue;
					}
					goto IL_02b5;
				case 10:
					numericComponent = (NumericComponent)obj4;
					if (numericComponent == null)
					{
						gS_CountAPConsumed2 = self;
						num = 13;
					}
					else
					{
						gS_CountAPConsumed2 = self;
						num = 8;
					}
					continue;
				case 7:
					obj3 = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_024f;
				case 13:
					gS_CountAPConsumed3 = gS_CountAPConsumed2;
					fP2 = FP.Zero;
					goto IL_0295;
				case 1:
					obj3 = null;
					goto IL_024f;
				case 15:
					teamEntity = obj2 as TeamEntity;
					if (argv.Team == teamEntity)
					{
						num = 4;
						continue;
					}
					return;
				case 11:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						num = 14;
						continue;
					}
					return;
				case 5:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_025d;
				case 6:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 11;
						continue;
					}
					return;
				case 16:
					if (obj6 != argv.Unit)
					{
						return;
					}
					goto IL_00ea;
				case 3:
					obj5 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_026b;
				case 4:
					if (((ValueInput<bool>)(self.backTrigger)).value)
					{
						goto IL_00ea;
					}
					if (teamEntity != null)
					{
						num = 5;
						continue;
					}
					obj = null;
					goto IL_025d;
				case 0:
					{
						gS_CountAPConsumed.tempAp = fP;
						((FlowOutput)(self.exec)).Call((default));
						return;
					}
					IL_024f:
					obj2 = obj3;
					num = 15;
					continue;
					IL_00ea:
					if (teamEntity == null)
					{
						obj5 = null;
						goto IL_026b;
					}
					num = 3;
					continue;
					IL_0295:
					fP3 = fP2;
					gS_CountAPConsumed4 = gS_CountAPConsumed3;
					num = 2;
					continue;
					IL_026b:
					obj4 = obj5;
					num = 10;
					continue;
					IL_025d:
					obj6 = obj;
					num = 16;
					continue;
					IL_02b5:
					fP = fP4;
					gS_CountAPConsumed = gS_CountAPConsumed5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((268048111));
			goto IL_01dc;
		}

		public static void OnEnemyEvent(this GS_CountAPConsumed self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_0232;
			IL_0232:
			num = 2;
			goto IL_000c;
			IL_000c:
			GS_CountAPConsumed gS_CountAPConsumed5 = default;
			FP fP4 = default;
			FP fP = default;
			GS_CountAPConsumed gS_CountAPConsumed = default;
			CBattlePoint cBattlePoint = default;
			TeamEntity teamEntity = default;
			object obj6 = default;
			GS_CountAPConsumed gS_CountAPConsumed4 = default;
			Entity entity2 = default;
			NumericComponent numericComponent = default;
			object obj5 = default;
			object obj3 = default;
			while (true)
			{
				GS_CountAPConsumed gS_CountAPConsumed2;
				FP fP2;
				GS_CountAPConsumed gS_CountAPConsumed3;
				FP fP3;
				object obj4;
				object obj2;
				object obj;
				switch (num)
				{
				case 0:
					gS_CountAPConsumed2 = gS_CountAPConsumed5;
					fP2 = fP4;
					if (TraceRt.On)
					{
						fP = fP2;
						gS_CountAPConsumed = gS_CountAPConsumed2;
						num = 12;
						continue;
					}
					goto IL_02f8;
				case 2:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 13;
					continue;
				case 10:
					teamEntity = obj6 as TeamEntity;
					if (argv.Team != teamEntity)
					{
						return;
					}
					num = 14;
					continue;
				case 3:
					gS_CountAPConsumed3 = gS_CountAPConsumed4;
					fP3 = FP.Zero;
					goto IL_02d8;
				case 16:
					obj4 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_02ae;
				case 11:
				{
					Entity entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						entity2 = entity;
						num = 7;
					}
					else
					{
						entity2 = entity;
						num = 5;
					}
					continue;
				}
				case 17:
					if (((ValueInput<bool>)(self.listenEnemy)).value)
					{
						if (teamEntity == null)
						{
							obj4 = null;
							goto IL_02ae;
						}
						num = 16;
						continue;
					}
					return;
				case 5:
					obj2 = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_0292;
				case 9:
					numericComponent = (NumericComponent)obj5;
					if (numericComponent == null)
					{
						gS_CountAPConsumed4 = self;
						num = 3;
					}
					else
					{
						gS_CountAPConsumed4 = self;
						num = 4;
					}
					continue;
				case 14:
					if (((ValueInput<bool>)(self.backTrigger)).value)
					{
						goto IL_0206;
					}
					if (teamEntity != null)
					{
						num = 8;
						continue;
					}
					obj = null;
					goto IL_02a0;
				case 4:
					gS_CountAPConsumed3 = gS_CountAPConsumed4;
					fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35));
					goto IL_02d8;
				case 6:
					if (obj3 != argv.Unit)
					{
						return;
					}
					goto IL_0206;
				case 7:
					obj2 = null;
					goto IL_0292;
				case 13:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1014))
					{
						num = 11;
						continue;
					}
					return;
				case 8:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_02a0;
				case 12:
					gS_CountAPConsumed2 = gS_CountAPConsumed;
					fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((960999399), (-2015147844))));
					goto IL_02f8;
				case 1:
					{
						gS_CountAPConsumed.tempAp = fP;
						((FlowOutput)(self.exec)).Call((default));
						return;
					}
					IL_02f8:
					fP = fP2;
					gS_CountAPConsumed = gS_CountAPConsumed2;
					num = 1;
					continue;
					IL_02a0:
					obj3 = obj;
					num = 6;
					continue;
					IL_0206:
					num = 17;
					continue;
					IL_02ae:
					obj5 = obj4;
					num = 9;
					continue;
					IL_0292:
					obj6 = obj2;
					num = 10;
					continue;
					IL_02d8:
					fP4 = fP3;
					gS_CountAPConsumed5 = gS_CountAPConsumed3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((152101973));
			goto IL_0232;
		}
	}
}
