namespace VGame.UniScript.Impl
{
	public static class GS_ListenIsSupportSystem
	{
		public static void OnBattleEvent(this GS_ListenIsSupport self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0239;
			IL_0239:
			num = 8;
			goto IL_000c;
			IL_000c:
			GS_ListenIsSupport gS_ListenIsSupport7 = default;
			int num8 = default;
			GS_ListenIsSupport gS_ListenIsSupport4 = default;
			int num5 = default;
			int num2 = default;
			GS_ListenIsSupport gS_ListenIsSupport = default;
			GS_ListenIsSupport gS_ListenIsSupport3 = default;
			int num4 = default;
			GS_ListenIsSupport gS_ListenIsSupport10 = default;
			int num11 = default;
			CBattlePoint cBattlePoint = default;
			while (true)
			{
				GS_ListenIsSupport gS_ListenIsSupport6;
				int num7;
				GS_ListenIsSupport gS_ListenIsSupport5;
				int num6;
				GS_ListenIsSupport gS_ListenIsSupport2;
				int num3;
				GS_ListenIsSupport gS_ListenIsSupport8;
				int num9;
				GS_ListenIsSupport gS_ListenIsSupport9;
				int num10;
				switch (num)
				{
				case 10:
					gS_ListenIsSupport6 = gS_ListenIsSupport7;
					num7 = TraceRt.WI((num8), (ExprUtility.Xor((-1745370283), (-1673494249))));
					goto IL_035b;
				case 3:
					gS_ListenIsSupport4.isSupport = (byte)num5 != 0;
					return;
				case 16:
					gS_ListenIsSupport5 = self;
					num6 = 0;
					if (TraceRt.On)
					{
						num2 = num6;
						gS_ListenIsSupport = gS_ListenIsSupport5;
						num = 9;
						continue;
					}
					goto IL_039b;
				case 2:
					gS_ListenIsSupport2 = gS_ListenIsSupport3;
					num3 = TraceRt.WI((num4), (ExprUtility.Xor((1268926848), (1525428679))));
					goto IL_03bb;
				case 6:
					if (!self.atkEndActive)
					{
						return;
					}
					num = 16;
					continue;
				case 9:
					gS_ListenIsSupport5 = gS_ListenIsSupport;
					num6 = TraceRt.WI((num2), (ExprUtility.Xor((-902124188), (-887220753))));
					goto IL_039b;
				case 12:
					gS_ListenIsSupport10.isSupport = (byte)num11 != 0;
					((FlowOutput)(self.updateValue)).Call((default));
					gS_ListenIsSupport6 = self;
					num7 = 1;
					if (TraceRt.On)
					{
						num8 = num7;
						gS_ListenIsSupport7 = gS_ListenIsSupport6;
						num = 10;
						continue;
					}
					goto IL_035b;
				case 1:
					gS_ListenIsSupport8 = self;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num5 = num9;
						gS_ListenIsSupport4 = gS_ListenIsSupport8;
						num = 0;
						continue;
					}
					goto IL_037b;
				case 13:
					gS_ListenIsSupport3.isSupport = (byte)num4 != 0;
					((FlowOutput)(self.updateValue)).Call((default));
					return;
				case 11:
					gS_ListenIsSupport9 = self;
					num10 = 1;
					if (TraceRt.On)
					{
						num11 = num10;
						gS_ListenIsSupport10 = gS_ListenIsSupport9;
						num = 7;
						continue;
					}
					goto IL_033b;
				case 7:
					gS_ListenIsSupport9 = gS_ListenIsSupport10;
					num10 = TraceRt.WI((num11), (146073375));
					goto IL_033b;
				case 15:
					gS_ListenIsSupport7.atkEndActive = (byte)num8 != 0;
					return;
				case 8:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					gS_ListenIsSupport8 = gS_ListenIsSupport4;
					num9 = TraceRt.WI((num5), (ExprUtility.Multiply((935752083), (699619952))));
					goto IL_037b;
				case 4:
				{
					bool flag = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)32);
					bool flag2 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(1001));
					bool flag3 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1010);
					if (!flag)
					{
						if (!flag2)
						{
							if (!flag3)
							{
								return;
							}
							num = 6;
						}
						else
						{
							num = 1;
						}
					}
					else
					{
						num = 11;
					}
					continue;
				}
				case 14:
					{
						gS_ListenIsSupport.atkEndActive = (byte)num2 != 0;
						gS_ListenIsSupport2 = self;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						if (TraceRt.On)
						{
							num4 = num3;
							gS_ListenIsSupport3 = gS_ListenIsSupport2;
							num = 2;
							continue;
						}
						goto IL_03bb;
					}
					IL_03bb:
					num4 = num3;
					gS_ListenIsSupport3 = gS_ListenIsSupport2;
					num = 13;
					continue;
					IL_035b:
					num8 = num7;
					gS_ListenIsSupport7 = gS_ListenIsSupport6;
					num = 15;
					continue;
					IL_033b:
					num11 = num10;
					gS_ListenIsSupport10 = gS_ListenIsSupport9;
					num = 12;
					continue;
					IL_039b:
					num2 = num6;
					gS_ListenIsSupport = gS_ListenIsSupport5;
					num = 14;
					continue;
					IL_037b:
					num5 = num9;
					gS_ListenIsSupport4 = gS_ListenIsSupport8;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((130599335));
			goto IL_0239;
		}
	}
}
