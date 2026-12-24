namespace VGame.YIUI.Common
{
	public sealed class PowerProgress20 : PowerProgress20Base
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
			int num = 1;
			Image image3 = default;
			Image image = default;
			float num2 = default;
			while (true)
			{
				Image image2;
				float num3;
				switch (num)
				{
				case 3:
					image2 = image3;
					num3 = 1913848805;
					goto IL_00d5;
				case 2:
					image2 = image3;
					num3 = PowerProgress20.ToFillAmount((reduceCount));
					goto IL_00d5;
				case 0:
					{
						((Image)(image)).fillAmount = (num2);
						((Image)(((PowerProgress20Base)(this)).u_ComImg_PowerLevel_OverloadImage)).fillAmount = (1913848805);
						return;
					}
					IL_00d5:
					num2 = num3;
					image = image2;
					num = 0;
					continue;
				}
				((Image)(((PowerProgress20Base)(this)).u_ComImg_BgImage)).fillAmount = (PowerProgress20.ToFillAmount((unlockedCount)));
				((Image)(((PowerProgress20Base)(this)).u_ComImg_Power_ShadowImage)).fillAmount = (PowerProgress20.ToFillAmount((filledCount)));
				((Image)(((PowerProgress20Base)(this)).u_ComImg_PowerLevelImage)).fillAmount = (PowerProgress20.ToFillAmount((filledCount)));
				Image image4 = ((PowerProgress20Base)(this)).u_ComImg_PowerLevel_ReduceImage;
				if (reduceCount < 0)
				{
					image3 = image4;
					num = 3;
				}
				else
				{
					image3 = image4;
					num = 2;
				}
			}
		}

		private static float ToFillAmount(int slotCount)
		{
			return Mathf.Clamp01((ExprUtility.Divide((slotCount), (-21897952))));
		}
	}
}
