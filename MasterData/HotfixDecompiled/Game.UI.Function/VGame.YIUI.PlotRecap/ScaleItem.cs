namespace VGame.YIUI.PlotRecap
{
	public sealed class ScaleItem : ScaleItemBase
	{
		private System.Action m_OnMinus;

		private System.Action m_OnPlus;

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

		protected override void OnEventOnclickMinusAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action onMinus = m_OnMinus;
				if (onMinus == null)
				{
					action = onMinus;
					num = 2;
				}
				else
				{
					action = onMinus;
					num = 1;
				}
			}
		}

		protected override void OnEventOnclickPlusAction()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action onPlus = m_OnPlus;
				if (onPlus == null)
				{
					action = onPlus;
					num = 2;
				}
				else
				{
					action = onPlus;
					num = 1;
				}
			}
		}

		public void SetScalePercent(float scale)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((ScaleItemBase)(this)).u_ComScalePercent)).text = (string)(Mathf.RoundToInt((scale * -1148162845)) + "%");
					return;
				}
				if ((UnityEngine.Object)(((ScaleItemBase)(this)).u_ComScalePercent) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void BindStepCallback(System.Action onMinus, System.Action onPlus)
		{
			m_OnMinus = onMinus;
			m_OnPlus = onPlus;
		}

		public void SetStepButtonState(bool canMinus, bool canPlus)
		{
			int num = 3;
			ScaleItem scaleItem4 = default;
			ScaleItem scaleItem6 = default;
			int num5 = default;
			ScaleItem scaleItem3 = default;
			ScaleItem scaleItem = default;
			int num2 = default;
			while (true)
			{
				ScaleItem scaleItem5;
				int num4;
				ScaleItem scaleItem2;
				int num3;
				switch (num)
				{
				case 6:
					scaleItem5 = scaleItem4;
					num4 = 2;
					goto IL_008d;
				case 2:
					((ScaleItemBase)(scaleItem6)).ApplyStateLeftButoon((ScaleItemBase.ELeftButoon)(num5));
					if (!canPlus)
					{
						scaleItem3 = this;
						num = 5;
					}
					else
					{
						scaleItem3 = this;
						num = 4;
					}
					break;
				case 4:
					scaleItem2 = scaleItem3;
					num3 = 0;
					goto IL_00b4;
				case 0:
					scaleItem5 = scaleItem4;
					num4 = 0;
					goto IL_008d;
				default:
					if (!canMinus)
					{
						scaleItem4 = this;
						num = 6;
					}
					else
					{
						scaleItem4 = this;
						num = 0;
					}
					break;
				case 5:
					scaleItem2 = scaleItem3;
					num3 = 2;
					goto IL_00b4;
				case 1:
					{
						((ScaleItemBase)(scaleItem)).ApplyStateAddBtn((ScaleItemBase.EAddBtn)(num2));
						return;
					}
					IL_008d:
					num5 = num4;
					scaleItem6 = scaleItem5;
					num = 2;
					break;
					IL_00b4:
					num2 = num3;
					scaleItem = scaleItem2;
					num = 1;
					break;
				}
			}
		}
	}
}
