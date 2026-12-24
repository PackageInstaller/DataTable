namespace VGame.YIUI.ActivityCenter
{
	internal static class ZoneAct2BatchInfoExt
	{
		public static long GetBeginTimeSec(this ZoneAct2BatchInfo batch)
		{
			int num;
			if (batch != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 2:
					return ((CActivityInfo)(((ZoneAct2BatchInfo)(batch)).ActivityInfo)).ThisBatchBeginTime;
				}
				if (((ZoneAct2BatchInfo)(batch)).ActivityInfo == null)
				{
					break;
				}
				num = 2;
			}
			goto IL_004d;
		}

		public static bool CanEnterByOpenTime(this ZoneAct2BatchInfo batch)
		{
			int num = ((batch == null) ? 4 : 7);
			long num5 = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num5 = ((ZoneAct2BatchInfo)(batch)).GetBeginTimeSec();
					num = ((ExprUtility.Multiply((num5), (1000)) - TimeHelper.ServerNow() <= 0) ? 3 : 8);
					break;
				case 5:
					num2 = ((CActivityInfo)(((ZoneAct2BatchInfo)(batch)).ActivityInfo)).ThisBatchEndTime;
					goto IL_0117;
				case 0:
					if (num2 * ExprUtility.Multiply((654786763), (-1431824712)) - TimeHelper.ServerNow() <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_012e;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAct2BatchInfo)(batch)).ActivityInfo != null)
					{
						num = 5;
						break;
					}
					goto IL_0117;
				default:
					return (byte)(0) != 0;
				case 8:
				{
					string text2 = UnlockCountdown.GetUnlockDaysTips((num5));
					int num6 = 0;
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((224950758));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				case 2:
				{
					string text = Lang.GetText((1500004), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((477275824));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return (byte)(0) != 0;
				}
				case 6:
					if (num2 > 0)
					{
						num = 0;
						break;
					}
					goto IL_012e;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0117:
					num = 6;
					break;
					IL_012e:
					num = 1;
					break;
				}
			}
		}
	}
}
