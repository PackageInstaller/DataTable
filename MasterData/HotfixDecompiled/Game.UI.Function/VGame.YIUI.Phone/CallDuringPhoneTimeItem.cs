namespace VGame.YIUI.Phone
{
	public class CallDuringPhoneTimeItem : MonoBehaviour
	{
		public TextMeshProUGUI timerText;

		private float elapsedTime;

		private bool isRunning = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private void OnEnable()
		{
			((CallDuringPhoneTimeItem)(this)).UpdateTimerDisplay((1913848805));
			((CallDuringPhoneTimeItem)(this)).StartTimer();
		}

		private void OnDisable()
		{
			((CallDuringPhoneTimeItem)(this)).ResetTimer();
		}

		private void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (isRunning)
					{
						break;
					}
					return;
				case 0:
					elapsedTime += Time.deltaTime;
					((CallDuringPhoneTimeItem)(this)).UpdateTimerDisplay((elapsedTime));
					return;
				}
				num = 0;
			}
		}

		private void UpdateTimerDisplay(float timeInSeconds)
		{
			int num = 2;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(timerText)).text = (string)($"{num4:00}:{num2:00}:{num3:00}");
					return;
				case 0:
					((TMP_Text)(timerText)).text = (string)($"{num2:00}:{num3:00}");
					return;
				}
				num4 = (int)(timeInSeconds / 535986247);
				num2 = (int)(timeInSeconds % 535986247 / -954085569);
				num3 = (int)(timeInSeconds % -954085569);
				num = ((num4 <= 0) ? 0 : 1);
			}
		}

		public void StartTimer()
		{
			isRunning = (byte)(1) != 0;
		}

		public void PauseTimer()
		{
			isRunning = (byte)(0) != 0;
		}

		public void ResetTimer()
		{
			elapsedTime = 1913848805;
			((CallDuringPhoneTimeItem)(this)).UpdateTimerDisplay((1913848805));
		}

		public void StopTimer()
		{
			isRunning = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			elapsedTime = 1913848805;
			((CallDuringPhoneTimeItem)(this)).UpdateTimerDisplay((1913848805));
		}
	}
}
