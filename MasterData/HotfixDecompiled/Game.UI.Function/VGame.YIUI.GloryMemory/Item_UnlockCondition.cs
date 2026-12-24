namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_UnlockCondition : Item_UnlockConditionBase
	{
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

		public void SetData(bool isCompleted, string text)
		{
			int num = 2;
			Item_UnlockCondition item_UnlockCondition3 = default;
			Item_UnlockCondition item_UnlockCondition = default;
			int num2 = default;
			while (true)
			{
				Item_UnlockCondition item_UnlockCondition2;
				int num3;
				switch (num)
				{
				case 1:
					item_UnlockCondition2 = item_UnlockCondition3;
					num3 = 1;
					goto IL_005a;
				case 3:
					item_UnlockCondition2 = item_UnlockCondition3;
					num3 = 0;
					goto IL_005a;
				case 0:
					{
						((Item_UnlockConditionBase)(item_UnlockCondition)).ApplyStateIsCompleted((Item_UnlockConditionBase.EIsCompleted)(num2));
						((TMP_Text)(((Item_UnlockConditionBase)(this)).u_ComTxt_ConditionTextMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_005a:
					num2 = num3;
					item_UnlockCondition = item_UnlockCondition2;
					num = 0;
					continue;
				}
				if (!isCompleted)
				{
					item_UnlockCondition3 = this;
					num = 1;
				}
				else
				{
					item_UnlockCondition3 = this;
					num = 3;
				}
			}
		}
	}
}
