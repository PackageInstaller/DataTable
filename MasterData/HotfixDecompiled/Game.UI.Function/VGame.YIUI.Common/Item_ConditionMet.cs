namespace VGame.YIUI.Common
{
	public sealed class Item_ConditionMet : Item_ConditionMetBase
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

		public void SetData(ConditionMetLineData data)
		{
			int num = 2;
			Item_ConditionMet item_ConditionMet2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			int num3 = default;
			object obj = default;
			Item_ConditionMet item_ConditionMet = default;
			int num4 = default;
			while (true)
			{
				Item_ConditionMet item_ConditionMet3;
				int num5;
				TextMeshProUGUI textMeshProUGUI;
				int num2;
				string text;
				switch (num)
				{
				case 6:
					item_ConditionMet3 = item_ConditionMet2;
					num5 = 0;
					goto IL_0137;
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					num2 = num3;
					text = string.Empty;
					goto IL_010f;
				case 5:
					((TMP_Text)(textMeshProUGUI2)).SetTextWithStyle((ETextStyle)(num3), (string)(obj), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_ConditionMetBase)(this)).u_ComConditionMetRectTransform)).gameObject)).SetActive(((data.IsCondition ? ((byte)1) : ((byte)0))) != 0);
					if (data.IsCondition)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					item_ConditionMet3 = item_ConditionMet2;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0137;
				case 0:
					if (!data.IsMet)
					{
						item_ConditionMet2 = this;
						num = 4;
					}
					else
					{
						item_ConditionMet2 = this;
						num = 6;
					}
					break;
				case 1:
					((Item_ConditionMetBase)(item_ConditionMet)).ApplyStateIsConditionMet((Item_ConditionMetBase.EIsConditionMet)(num4));
					return;
				default:
					{
						textMeshProUGUI = ((Item_ConditionMetBase)(this)).u_ComTxtTextMeshProUGUI;
						num2 = 1;
						text = data.Text;
						if (text == null)
						{
							obj = text;
							num3 = num2;
							textMeshProUGUI2 = textMeshProUGUI;
							num = 3;
							break;
						}
						goto IL_010f;
					}
					IL_010f:
					obj = text;
					num3 = num2;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 5;
					break;
					IL_0137:
					num4 = num5;
					item_ConditionMet = item_ConditionMet3;
					num = 1;
					break;
				}
			}
		}
	}
}
