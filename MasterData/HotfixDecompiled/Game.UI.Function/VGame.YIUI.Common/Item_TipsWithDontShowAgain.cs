namespace VGame.YIUI.Common
{
	public sealed class Item_TipsWithDontShowAgain : Item_TipsWithDontShowAgainBase
	{
		public Action<bool> OnCheckedChanged;

		public bool IsChecked { get; private set; }

		protected override void Initialize()
		{
			((Item_TipsWithDontShowAgain)(this)).SetChecked((((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			OnCheckedChanged = null;
		}

		protected override void OnEventClickDontShowAgainAction()
		{
			int num = 2;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(((Item_TipsWithDontShowAgain)(this)).IsChecked);
					return;
				}
				((Item_TipsWithDontShowAgain)(this)).SetChecked(((((((Item_TipsWithDontShowAgain)(this)).IsChecked ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
				Action<bool> onCheckedChanged = OnCheckedChanged;
				if (onCheckedChanged == null)
				{
					action = onCheckedChanged;
					num = 0;
				}
				else
				{
					action = onCheckedChanged;
					num = 1;
				}
			}
		}

		public void SetData(string content)
		{
			((TMP_Text)(((Item_TipsWithDontShowAgainBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(content);
		}

		public void SetChecked(bool isChecked)
		{
			int num = 3;
			Item_TipsWithDontShowAgain item_TipsWithDontShowAgain3 = default;
			Item_TipsWithDontShowAgain item_TipsWithDontShowAgain = default;
			int num2 = default;
			while (true)
			{
				Item_TipsWithDontShowAgain item_TipsWithDontShowAgain2;
				int num3;
				switch (num)
				{
				case 0:
					item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain3;
					num3 = 0;
					goto IL_0066;
				case 1:
					item_TipsWithDontShowAgain2 = item_TipsWithDontShowAgain3;
					num3 = 1;
					goto IL_0066;
				case 2:
					{
						((Item_TipsWithDontShowAgainBase)(item_TipsWithDontShowAgain)).ApplyStateIsChecked((Item_TipsWithDontShowAgainBase.EIsChecked)(num2));
						return;
					}
					IL_0066:
					num2 = num3;
					item_TipsWithDontShowAgain = item_TipsWithDontShowAgain2;
					num = 2;
					continue;
				}
				((Item_TipsWithDontShowAgain)(this)).IsChecked = ((isChecked ? ((byte)1) : ((byte)0))) != 0;
				if (!isChecked)
				{
					item_TipsWithDontShowAgain3 = this;
					num = 1;
				}
				else
				{
					item_TipsWithDontShowAgain3 = this;
					num = 0;
				}
			}
		}
	}
}
