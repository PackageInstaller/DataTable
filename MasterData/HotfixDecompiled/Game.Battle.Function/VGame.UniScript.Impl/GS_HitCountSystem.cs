namespace VGame.UniScript.Impl
{
	public static class GS_HitCountSystem
	{
		public static void OnTurnCDEvent(this GS_HitCount self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_007c;
			IL_007c:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_HitCount gS_HitCount = default;
			int num2 = default;
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				GS_HitCount gS_HitCount2;
				int num3;
				switch (num)
				{
				case 4:
					gS_HitCount2 = gS_HitCount;
					num3 = TraceRt.WI((num2), (287480057));
					goto IL_0118;
				case 5:
					gS_HitCount2 = self;
					num3 = gS_HitCount2.turnCnt + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						gS_HitCount = gS_HitCount2;
						num = 4;
						continue;
					}
					goto IL_0118;
				case 0:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)ExprUtility.Xor((886044102), (886044123))))
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					{
						gS_HitCount.turnCnt = num2;
						return;
					}
					IL_0118:
					num2 = num3;
					gS_HitCount = gS_HitCount2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((422439913));
			goto IL_007c;
		}

		public static void OnHitEvent(this GS_HitCount self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_022a;
			IL_022a:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_HitCount gS_HitCount5 = default;
			int num7 = default;
			GS_HitCount gS_HitCount2 = default;
			int num3 = default;
			GS_HitCount gS_HitCount4 = default;
			int num5 = default;
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				GS_HitCount gS_HitCount6;
				int num8;
				GS_HitCount gS_HitCount;
				int num2;
				GS_HitCount gS_HitCount3;
				int num4;
				switch (num)
				{
				case 5:
					gS_HitCount6 = gS_HitCount5;
					num8 = TraceRt.WI((num7), (31064745));
					goto IL_0280;
				case 1:
					gS_HitCount5.execCount = num7;
					return;
				case 3:
					gS_HitCount = gS_HitCount2;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((-443814621), (699371101))));
					goto IL_0244;
				case 6:
					gS_HitCount3 = gS_HitCount4;
					num4 = TraceRt.WI((num5), (473175687));
					goto IL_0262;
				case 7:
					if (self.turnCnt < (1))
					{
						return;
					}
					num = 4;
					continue;
				case 9:
					((FlowOutput)(self.trigger)).Call((default));
					gS_HitCount6 = self;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num7 = num8;
						gS_HitCount5 = gS_HitCount6;
						num = 5;
						continue;
					}
					goto IL_0280;
				case 10:
				{
					gS_HitCount4.execCount = num5;
					int num6 = ((ValueInput<int>)(self.triggerTime)).value;
					if (self.execCount == num6)
					{
						num = 9;
						continue;
					}
					return;
				}
				case 2:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 8;
						continue;
					}
					return;
				case 11:
					gS_HitCount2.turnCnt = num3;
					gS_HitCount3 = self;
					num4 = gS_HitCount3.execCount + (1);
					if (TraceRt.On)
					{
						num5 = num4;
						gS_HitCount4 = gS_HitCount3;
						num = 6;
						continue;
					}
					goto IL_0262;
				case 8:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)ExprUtility.Xor((-2121671537), (-2121671549))))
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					{
						gS_HitCount = self;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							gS_HitCount2 = gS_HitCount;
							num = 3;
							continue;
						}
						goto IL_0244;
					}
					IL_0262:
					num5 = num4;
					gS_HitCount4 = gS_HitCount3;
					num = 10;
					continue;
					IL_0244:
					num3 = num2;
					gS_HitCount2 = gS_HitCount;
					num = 11;
					continue;
					IL_0280:
					num7 = num8;
					gS_HitCount5 = gS_HitCount6;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((204641088));
			goto IL_022a;
		}
	}
}
