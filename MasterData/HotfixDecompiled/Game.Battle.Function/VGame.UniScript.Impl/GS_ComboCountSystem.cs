namespace VGame.UniScript.Impl
{
	public static class GS_ComboCountSystem
	{
		public static void OnTurnCDEvent(this GS_ComboCount self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_007d;
			IL_007d:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_ComboCount gS_ComboCount2 = default;
			int num3 = default;
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				GS_ComboCount gS_ComboCount;
				int num2;
				switch (num)
				{
				case 5:
					gS_ComboCount2.turnCnt = num3;
					return;
				case 2:
					gS_ComboCount = self;
					num2 = gS_ComboCount.turnCnt + ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						gS_ComboCount2 = gS_ComboCount;
						num = 0;
						continue;
					}
					goto IL_011b;
				case 1:
					if (((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(29)))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					{
						gS_ComboCount = gS_ComboCount2;
						num2 = TraceRt.WI((num3), (213230877));
						goto IL_011b;
					}
					IL_011b:
					num3 = num2;
					gS_ComboCount2 = gS_ComboCount;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((472974305));
			goto IL_007d;
		}

		public static void OnBattleEvent(this GS_ComboCount self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0215;
			IL_0215:
			num = 14;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			GS_ComboCount gS_ComboCount2 = default;
			GS_ComboCount gS_ComboCount4 = default;
			int num5 = default;
			int num7 = default;
			GS_ComboCount gS_ComboCount6 = default;
			bool flag = default;
			CBattlePoint cBattlePoint = default;
			bool flag2 = default;
			bool flag3 = default;
			int num2 = default;
			GS_ComboCount gS_ComboCount = default;
			while (true)
			{
				GS_ComboCount gS_ComboCount7;
				int num8;
				GS_ComboCount gS_ComboCount5;
				int num6;
				GS_ComboCount gS_ComboCount3;
				int num4;
				GS_ComboCount gS_ComboCount8;
				int num10;
				switch (num)
				{
				case 8:
					gS_ComboCount7 = self;
					num8 = 0;
					if (TraceRt.On)
					{
						num3 = num8;
						gS_ComboCount2 = gS_ComboCount7;
						num = 3;
						continue;
					}
					goto IL_0308;
				case 0:
					if (self.turnCnt < (1))
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					gS_ComboCount4.turnCnt = num5;
					gS_ComboCount5 = self;
					num6 = gS_ComboCount5.execCount + (1);
					if (TraceRt.On)
					{
						num7 = num6;
						gS_ComboCount6 = gS_ComboCount5;
						num = 12;
						continue;
					}
					goto IL_0348;
				case 2:
					flag = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(12));
					flag2 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)5);
					flag3 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(10));
					if (flag || flag2 || flag3)
					{
						num = 15;
						continue;
					}
					return;
				case 12:
					gS_ComboCount5 = gS_ComboCount6;
					num6 = TraceRt.WI((num7), (230442994));
					goto IL_0348;
				case 4:
					gS_ComboCount3 = self;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						gS_ComboCount4 = gS_ComboCount3;
						num = 7;
						continue;
					}
					goto IL_0328;
				case 15:
					if (!(flag2 | flag3))
					{
						if (!flag)
						{
							return;
						}
						num = 0;
					}
					else
					{
						num = 8;
					}
					continue;
				case 11:
					((FlowOutput)(self.trigger)).Call((default));
					gS_ComboCount8 = self;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num10;
						gS_ComboCount = gS_ComboCount8;
						num = 10;
						continue;
					}
					goto IL_0368;
				case 10:
					gS_ComboCount8 = gS_ComboCount;
					num10 = TraceRt.WI((num2), (248978679));
					goto IL_0368;
				case 1:
				{
					gS_ComboCount6.execCount = num7;
					int num9 = ((ValueInput<int>)(self.triggerTime)).value;
					if (self.execCount == num9)
					{
						num = 11;
						continue;
					}
					return;
				}
				case 3:
					gS_ComboCount7 = gS_ComboCount2;
					num8 = TraceRt.WI((num3), (460181521));
					goto IL_0308;
				case 14:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 2;
					continue;
				case 7:
					gS_ComboCount3 = gS_ComboCount4;
					num4 = TraceRt.WI((num5), (502325241));
					goto IL_0328;
				case 9:
					gS_ComboCount2.execCount = num3;
					return;
				case 5:
					{
						gS_ComboCount.execCount = num2;
						return;
					}
					IL_0368:
					num2 = num10;
					gS_ComboCount = gS_ComboCount8;
					num = 5;
					continue;
					IL_0308:
					num3 = num8;
					gS_ComboCount2 = gS_ComboCount7;
					num = 9;
					continue;
					IL_0348:
					num7 = num6;
					gS_ComboCount6 = gS_ComboCount5;
					num = 1;
					continue;
					IL_0328:
					num5 = num4;
					gS_ComboCount4 = gS_ComboCount3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((179515939));
			goto IL_0215;
		}
	}
}
