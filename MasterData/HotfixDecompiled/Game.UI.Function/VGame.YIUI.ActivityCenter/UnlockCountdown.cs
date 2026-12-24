namespace VGame.YIUI.ActivityCenter
{
	internal sealed class UnlockCountdown
	{
		private readonly Func<long> m_GetBeginTimeSec;

		private readonly Action<long> m_OnRemainSecChanged;

		private readonly System.Action m_OnUnlocked;

		private readonly CountDownMgr.TimerCallback m_OnCountDown;

		private int m_TimerGuid;

		public UnlockCountdown(Func<long> getBeginTimeSec, Action<long> onRemainSecChanged, System.Action onUnlocked)
		{
			m_GetBeginTimeSec = getBeginTimeSec;
			m_OnRemainSecChanged = onRemainSecChanged;
			m_OnUnlocked = onUnlocked;
			m_OnCountDown = OnCountDown;
		}

		public unsafe void Start(long remainMs)
		{
			int num = 0;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref m_TimerGuid, (num2), (-690150853), (CountDownMgr.TimerCallback)(m_OnCountDown), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num2 = ExprUtility.Divide((ExprUtility.Add((remainMs), (999))), (1000));
				m_OnRemainSecChanged(num2);
				if (num2 > 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe void Stop()
		{
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref m_TimerGuid);
		}

		private void OnCountDown(double residueTime, double elapseTime, double totalTime)
		{
			int num = 0;
			long num3 = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_OnUnlocked();
					return;
				case 4:
					((UnlockCountdown)(this)).Stop();
					num3 = m_GetBeginTimeSec() * ExprUtility.Multiply((654786763), (-1431824712)) - TimeHelper.ServerNow();
					num = ((num3 <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 3);
					break;
				default:
					num2 = (long)Math.Ceiling(residueTime);
					num = ((num2 > 0) ? 2 : 4);
					break;
				case 3:
					((UnlockCountdown)(this)).Start((num3));
					return;
				case 2:
					m_OnRemainSecChanged(num2);
					return;
				}
			}
		}

		public static string GetUnlockText(long remainSec)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((remainSec < 60) ? 4 : 2);
					break;
				default:
					num = ((remainSec >= 86400) ? 6 : 3);
					break;
				case 1:
					return ZString.Format((string)("{0}小时后解锁"), (UnlockCountdown.CeilDiv((remainSec), (ExprUtility.Multiply((328887379), (87652272))))));
				case 2:
					return ZString.Format((string)("{0}分后解锁"), (UnlockCountdown.CeilDiv((remainSec), (60))));
				case 6:
					return ZString.Format((string)(Lang.GetText((1500073), (((byte)(0))) != 0)), (UnlockCountdown.CeilDiv((remainSec), (86400))));
				case 3:
					num = ((remainSec >= ExprUtility.Multiply((328887379), (87652272))) ? 1 : 5);
					break;
				case 4:
					return ZString.Format((string)("{0}秒后解锁"), (remainSec));
				}
			}
		}

		public static string GetUnlockDaysTips(long beginTimeSec)
		{
			long num2 = default;
						goto __obf_state_1131_default;
			__obf_state_1131_default:
				num2 = UnlockCountdown.CeilDiv(((ExprUtility.Subtract((beginTimeSec * (1000)), (TimeHelper.ServerNow())) + 999) / (1000)), (86400));
				if (num2 < (1))
				{
					goto __obf_state_1131_0;
				}
				goto IL_0022;
			__obf_state_1131_0:
				num2 = ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0022;
			__obf_state_1131_1:
				{
					return ZString.Format((string)(Lang.GetText((1500073), (((byte)(0))) != 0)), (num2));
				}
			IL_0022:
				goto __obf_state_1131_1;


		}

		private static long CeilDiv(long value, long divisor)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Subtract((ExprUtility.Add((value), (divisor))), (1)) / divisor;
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				num = ((value > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
			}
		}

		public static string GetOpenDateText(long beginTimeSec)
		{
			DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(beginTimeSec).ToOffset(TimeSpan.FromHours(249066162));
			return ZString.Format((string)(Lang.GetText((1500074), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (dateTimeOffset.Month), (dateTimeOffset.Day));
		}
	}
}
