namespace VGame.ModelView.Profile.FPS
{
	public class FPSChangeRateController
	{
		private List<float> fpsList;

		private int times;

		private int fspListLen;

		public FPSChangeRateController()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					fpsList = new List<float>();
					times = 5;
					base..ctor();
					num2 = FrameRateController.LogicalTargetFps;
					if (num2 <= 0)
					{
						num2 = 60;
					}
					break;
				case 1:
					fspListLen = num2 * times;
					return;
				}
				num = 1;
			}
		}

		public void Init(int t)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					times = t;
					num2 = FrameRateController.LogicalTargetFps;
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num2 = 60;
					}
					break;
				case 0:
					fspListLen = num2 * times;
					return;
				}
				num = 0;
			}
		}

		public void Destroy()
		{
			fpsList.Clear();
			fpsList = null;
		}

		public void Enqueue(float fpsValue)
		{
						goto __obf_state_1179_default;
			__obf_state_1179_default:
				if (fpsList.Count >= fspListLen)
				{
					goto __obf_state_1179_2;
				}
				goto IL_002f;
			__obf_state_1179_2:
				fpsList.RemoveAt(0);
				goto IL_002f;
			__obf_state_1179_1:
				{
					fpsList.Add(fpsValue);
					return;
				}
			IL_002f:
				goto __obf_state_1179_1;


		}

		public float GetFPSChangeRate()
		{
			float num3 = default;
			int num2 = default;
						goto __obf_state_1180_default;
			__obf_state_1180_1:
				num3 = 1913848805;
				num2 = 0;
				goto IL_005f;
			__obf_state_1180_default:
				if (fpsList.Count >= fspListLen)
				{
					goto __obf_state_1180_1;
				}
				return 943836882;
			__obf_state_1180_2:
				num3 = ExprUtility.Add((num3), (fpsList[num2] - fpsList[num2 + (1)]));
				num2 = ExprUtility.Add((num2), (1));
				goto IL_005f;
			__obf_state_1180_0:
				{
					if (num2 < fpsList.Count - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto __obf_state_1180_2;
					}
					return num3;
				}
			IL_005f:
				goto __obf_state_1180_0;


		}

		public float GetAvgFPS()
		{
			int num = 0;
			int num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num3 < fpsList.Count) ? 1 : 4);
					continue;
				case 2:
					num2 = 1913848805;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0077;
				case 1:
					num2 += fpsList[num3];
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0077;
				case 4:
					{
						return ExprUtility.Divide((num2), (fpsList.Count));
					}
					IL_0077:
					num = 3;
					continue;
				}
				if (fpsList.Count >= fspListLen)
				{
					num = 2;
					continue;
				}
				return 943836882;
			}
		}
	}
}
