namespace VGame.YIUI.ActivityCenter
{
	public sealed class ActivityRemainTime : MonoBehaviour
	{
		private const string EndedText = "活动已结束";

		private TextMeshProUGUI timeText;

		private CActConfig cfg;

		private int countdownGuid;

		private CountDownMgr.TimerCallback countdownTick;

		private void Awake()
		{
			timeText = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
			countdownTick = OnCountdown;
		}

		private void OnEnable()
		{
			((ActivityRemainTime)(this)).ReadConfig();
			((ActivityRemainTime)(this)).StartCountdown();
		}

		private void OnDisable()
		{
			((ActivityRemainTime)(this)).StopCountdown();
		}

		private void ReadConfig()
		{
			int num = 0;
			ActivityData activityData = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
					if (activityData == null)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					cfg = activityData.Cfg;
					return;
				}
				cfg = null;
				activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
				if (activityCenterComponent == null)
				{
					return;
				}
				num = 1;
			}
		}

		private unsafe void StartCountdown()
		{
			long num3 = default;
						goto __obf_state_1099_default;
			__obf_state_1099_default:
				((ActivityRemainTime)(this)).StopCountdown();
				if (cfg == null)
				{
					return;
				}
				goto __obf_state_1099_0;
			__obf_state_1099_0:
				num3 = ((ActivityRemainTime)(this)).RefreshText();
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1099_1;
			__obf_state_1099_1:
				{
					long num2 = ExprUtility.Add((num3), (999)) / (1000);
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref countdownGuid, (num2), (-690150853), (CountDownMgr.TimerCallback)(countdownTick), (((byte)(0))) != 0);
					return;
				}


		}

		private unsafe void StopCountdown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (countdownGuid == 0)
					{
						return;
					}
					break;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref countdownGuid);
					return;
				}
				num = 1;
			}
		}

		private void OnCountdown(double residueTime, double elapseTime, double totalTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ActivityRemainTime)(this)).RefreshText() <= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					return;
				case 0:
					((ActivityRemainTime)(this)).StopCountdown();
					return;
				}
				num = 0;
			}
		}

		private unsafe long RefreshText()
		{
			int num = 4;
			string text = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					text = "活动已结束";
					num2 = 0;
					goto IL_0086;
				case 0:
					text = ActivityRemainTime.FormatRemain((num2));
					goto IL_0086;
				default:
					num2 = 0;
					text = string.Empty;
					if (ActivityRemainTime.TryGetRemainMs((CActConfig)(cfg), out num2))
					{
						num = 1;
						break;
					}
					goto IL_0086;
				case 1:
					num = ((num2 > 0) ? 0 : 2);
					break;
				case 3:
					{
						((TMP_Text)(timeText)).text = (string)(text);
						return num2;
					}
					IL_0086:
					num = 3;
					break;
				}
			}
		}

		private static bool TryGetRemainMs(CActConfig config, out long remainMs)
		{
						goto __obf_state_1100_default;
			__obf_state_1100_3:
				if (((CActConfig)(config)).EndTime > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1100_0;
				}
				goto IL_006d;
			__obf_state_1100_default:
				remainMs = 0;
				if (config != null)
				{
					goto __obf_state_1100_3;
				}
				goto IL_006d;
			__obf_state_1100_1:
				return (byte)(0) != 0;
			__obf_state_1100_0:
				{
					remainMs = ((CActConfig)(config)).EndTime * (1000) - TimeHelper.ServerNow();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_006d:
				goto __obf_state_1100_1;


		}

		private static string FormatRemain(long remainMs)
		{
			int num = 2;
			long num3 = default;
			long num5 = default;
			long num4 = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return ZString.Format((string)("0小时{0}分钟"), (num3));
				case 0:
					return ZString.Format((string)("{0}天{1}小时"), (num5), (num4));
				case 1:
					num = ((num4 > 0) ? 5 : 4);
					continue;
				case 5:
					return ZString.Format((string)("0天{0}小时"), (num4));
				case 4:
					num = ((num3 > 0) ? 6 : 3);
					continue;
				case 3:
					return ZString.Format((string)("0分钟{0}秒"), (num2));
				}
				long num6 = ExprUtility.Divide((remainMs), (1000));
				num5 = num6 / 86400;
				num4 = ExprUtility.Divide((ExprUtility.Rem((num6), (86400))), (3600));
				num3 = num6 % (3600) / 60;
				num2 = ExprUtility.Rem((num6), (60));
				num = ((num5 <= 0) ? 1 : 0);
			}
		}
	}
}
