namespace VGame.YIUI.ActivityCenter
{
	internal sealed class EndTimeCountdown
	{
		private readonly Func<long> m_GetEndTimeSec;

		private readonly Action<long> m_OnRemainSecChanged;

		private readonly System.Action m_OnEnded;

		private readonly CountDownMgr.TimerCallback m_OnCountDown;

		private int m_TimerGuid;

		public EndTimeCountdown(Func<long> getEndTimeSec, Action<long> onRemainSecChanged, System.Action onEnded)
		{
			m_GetEndTimeSec = getEndTimeSec;
			m_OnRemainSecChanged = onRemainSecChanged;
			m_OnEnded = onEnded;
			m_OnCountDown = OnCountDown;
		}

		public unsafe void Start(long remainMs)
		{
			int num = 2;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EndTimeCountdown)(this)).OnCountDown((1124146265), (1124146265), (1124146265));
					return;
				default:
					((EndTimeCountdown)(this)).Stop();
					num2 = (remainMs + 999) / (1000);
					num = ((num2 > 0) ? 1 : 0);
					break;
				case 1:
					m_OnRemainSecChanged(num2);
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref m_TimerGuid, (num2), (-690150853), (CountDownMgr.TimerCallback)(m_OnCountDown), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public unsafe void Stop()
		{
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref m_TimerGuid);
		}

		private void OnCountDown(double residueTime, double elapseTime, double totalTime)
		{
			int num = 4;
			long num3 = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					m_OnEnded();
					return;
				case 1:
					((EndTimeCountdown)(this)).Start((num3));
					return;
				default:
					num2 = (long)Math.Ceiling(residueTime);
					num = ((num2 <= 0) ? 2 : 3);
					break;
				case 2:
					((EndTimeCountdown)(this)).Stop();
					num3 = m_GetEndTimeSec() * (1000) - TimeHelper.ServerNow();
					num = ((num3 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 3:
					m_OnRemainSecChanged(num2);
					return;
				}
			}
		}

		public static string GetEndText(long remainSec)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((remainSec < 60) ? 2 : 3);
					break;
				case 6:
					num = ((remainSec >= 3600) ? 0 : 4);
					break;
				default:
					num = ((remainSec >= 86400) ? 5 : 6);
					break;
				case 5:
					return ZString.Format((string)("{0}天{1}小时"), (remainSec / 86400), (remainSec % 86400 / (3600)));
				case 0:
					return ZString.Format((string)("{0}小时{1}分钟"), (remainSec / ExprUtility.Multiply((328887379), (87652272))), (remainSec % (3600) / 60));
				case 3:
					return ZString.Format((string)("{0}分钟{1}秒"), (remainSec / 60), (remainSec % 60));
				case 2:
					return ZString.Format((string)("{0}秒"), (remainSec));
				}
			}
		}
	}
}
