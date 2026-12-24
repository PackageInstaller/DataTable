namespace VGame.YIUI.Common
{
	public sealed class PowerProgress40 : PowerProgress40Base
	{
		private const int SlotsPerRow = 20;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetProgress(int filledCount, int unlockedCount, int reduceCount = -1)
		{
			int num = 4;
			Image image7 = default;
			Image image4 = default;
			Image image2 = default;
			float num3 = default;
			Image image = default;
			float num2 = default;
			while (true)
			{
				Image image6;
				float num5;
				Image image5;
				float num4;
				switch (num)
				{
				case 6:
					image6 = image7;
					num5 = 1913848805;
					goto IL_0208;
				case 0:
					image5 = image4;
					num4 = PowerProgress40.ToFillAmount((reduceCount), (20));
					goto IL_022f;
				case 3:
					image6 = image7;
					num5 = PowerProgress40.ToFillAmount((reduceCount), (0));
					goto IL_0208;
				case 5:
					image5 = image4;
					num4 = 1913848805;
					goto IL_022f;
				case 2:
				{
					((Image)(image2)).fillAmount = (num3);
					Image image3 = ((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Reduce_BttomImage;
					if (reduceCount < 0)
					{
						image4 = image3;
						num = 5;
					}
					else
					{
						image4 = image3;
						num = 0;
					}
					continue;
				}
				case 1:
					{
						((Image)(image)).fillAmount = (num2);
						((Image)(((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Overload_TopImage)).fillAmount = (1913848805);
						((Image)(((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Overload_BttomImage)).fillAmount = (1913848805);
						return;
					}
					IL_022f:
					num2 = num4;
					image = image5;
					num = 1;
					continue;
					IL_0208:
					num3 = num5;
					image2 = image6;
					num = 2;
					continue;
				}
				((Image)(((PowerProgress40Base)(this)).u_ComImg_Bg_TopImage)).fillAmount = (PowerProgress40.ToFillAmount((unlockedCount), (ExprUtility.Multiply((-1691519837), (0)))));
				((Image)(((PowerProgress40Base)(this)).u_ComImg_Bg_BttomImage)).fillAmount = (PowerProgress40.ToFillAmount((unlockedCount), (20)));
				((Image)(((PowerProgress40Base)(this)).u_ComImg_Power_Shadow_TopImage)).fillAmount = (PowerProgress40.ToFillAmount((filledCount), (ExprUtility.Multiply((-1691519837), (0)))));
				((Image)(((PowerProgress40Base)(this)).u_ComImg_Power_Shadow_BttomImage)).fillAmount = (PowerProgress40.ToFillAmount((filledCount), (ExprUtility.Multiply((-875938825), (1760768908)))));
				((Image)(((PowerProgress40Base)(this)).u_ComImg_PowerLevel_TopImage)).fillAmount = (PowerProgress40.ToFillAmount((filledCount), (0)));
				((Image)(((PowerProgress40Base)(this)).u_ComImg_PowerLevel_BttomImage)).fillAmount = (PowerProgress40.ToFillAmount((filledCount), (ExprUtility.Multiply((-875938825), (1760768908)))));
				Image image8 = ((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Reduce_TopImage;
				if (reduceCount < ExprUtility.Multiply((-1691519837), (0)))
				{
					image7 = image8;
					num = 6;
				}
				else
				{
					image7 = image8;
					num = 3;
				}
			}
		}

		private static float ToFillAmount(int slotCount, int rowStartIndex)
		{
			return Mathf.Clamp01(((float)(slotCount - rowStartIndex) / -21897952));
		}
	}
}
