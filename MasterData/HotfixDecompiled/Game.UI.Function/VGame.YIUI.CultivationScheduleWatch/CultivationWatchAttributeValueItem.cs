namespace VGame.YIUI.CultivationScheduleWatch
{
	public sealed class CultivationWatchAttributeValueItem : CultivationWatchAttributeValueItemBase, ICultivationWatchItem, IUIElement<ICultivationWatchItemData>
	{
		public bool isShowAnim;

		public ICultivationWatchItemData Data { get; set; }

		public GameObject Owner => OwnerGameObject;

		public void Update(int idx)
		{
			int num = 3;
			CultivationWatchAttributeValueData cultivationWatchAttributeValueData = default;
			CultivationWatchPressureData cultivationWatchPressureData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!isShowAnim)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationWatchAttributeValueItem)(this)).UpdateA((CultivationWatchAttributeValueData)(cultivationWatchAttributeValueData));
					goto IL_00e4;
				case 0:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				default:
					cultivationWatchAttributeValueData = ((CultivationWatchAttributeValueItem)(this)).Data as CultivationWatchAttributeValueData;
					num = ((cultivationWatchAttributeValueData == null) ? 5 : 6);
					break;
				case 2:
					CultivationWatchItemAnimHelper.PlayItemShowAnim((Animator)(((CultivationWatchAttributeValueItemBase)(this)).u_ComCultivationWatchAttributeValueItemAnimator), (idx));
					isShowAnim = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 4:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationWatchAttributeValueItem)(this)).UpdateP((CultivationWatchPressureData)(cultivationWatchPressureData));
					goto IL_00e4;
				case 5:
					{
						cultivationWatchPressureData = ((CultivationWatchAttributeValueItem)(this)).Data as CultivationWatchPressureData;
						num = ((cultivationWatchPressureData == null) ? 0 : 4);
						break;
					}
					IL_00e4:
					num = 1;
					break;
				}
			}
		}

		private void UpdateA(CultivationWatchAttributeValueData data)
		{
			int num = 2;
			UIDataValueInt uIDataValueInt3 = default;
			UIDataValueInt uIDataValueInt = default;
			int num2 = default;
			while (true)
			{
				UIDataValueInt uIDataValueInt2;
				int num3;
				switch (num)
				{
				case 0:
					uIDataValueInt2 = uIDataValueInt3;
					num3 = 0;
					goto IL_014f;
				case 1:
					uIDataValueInt2 = uIDataValueInt3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_014f;
				case 3:
					{
						((UIDataValueBase<int>)(uIDataValueInt)).SetValue((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_014f:
					num2 = num3;
					uIDataValueInt = uIDataValueInt2;
					num = 3;
					continue;
				}
				((HeadSmallItem)(((CultivationWatchAttributeValueItemBase)(this)).u_UIHeadSmallItem)).SetIcon((cfg.ip_character.IPCharacterEnum)((int)data.IP), (((byte)(0))) != 0);
				string text = CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)data.AttributeType));
				((TMP_Text)(((CultivationWatchAttributeValueItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(text);
				((TMP_Text)(((CultivationWatchAttributeValueItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (data.AddedAttributeValue)));
				((UIBase)(((CultivationWatchAttributeValueItemBase)(this)).u_UICommonGrowthItem)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((CultivationAttributeGrowthItem)(((CultivationWatchAttributeValueItemBase)(this)).u_UICommonGrowthItem)).Update((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (cfg.Cultivation.EAttributeGrowthLevelType)((int)data.GrowthLevelTypeType));
				UIDataValueInt uIDataValueInt4 = ((CultivationWatchAttributeValueItemBase)(this)).u_DataExtra;
				if (!((CultivationWatchAttributeValueData)(data)).GreatSuccess)
				{
					uIDataValueInt3 = uIDataValueInt4;
					num = 0;
				}
				else
				{
					uIDataValueInt3 = uIDataValueInt4;
					num = 1;
				}
			}
		}

		private void UpdateP(CultivationWatchPressureData data)
		{
			int num = 1;
			UIDataValueInt uIDataValueInt3 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			UIDataValueInt uIDataValueInt = default;
			int num2 = default;
			while (true)
			{
				UIDataValueInt uIDataValueInt4;
				int num3;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				default:
				{
					((HeadSmallItem)(((CultivationWatchAttributeValueItemBase)(this)).u_UIHeadSmallItem)).SetIcon((cfg.ip_character.IPCharacterEnum)((int)data.IP), (((byte)(0))) != 0);
					string text2 = "压力";
					((TMP_Text)(((CultivationWatchAttributeValueItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(text2);
					num = ((data.Pressure == 0) ? 4 : 3);
					break;
				}
				case 6:
				{
					UIDataValueInt uIDataValueInt2 = ((CultivationWatchAttributeValueItemBase)(this)).u_DataExtra;
					if (!((CultivationWatchPressureData)(data)).GreatSuccess)
					{
						uIDataValueInt3 = uIDataValueInt2;
						num = 8;
					}
					else
					{
						uIDataValueInt3 = uIDataValueInt2;
						num = 5;
					}
					break;
				}
				case 5:
					uIDataValueInt4 = uIDataValueInt3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a1;
				case 7:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj);
					goto IL_013e;
				case 8:
					uIDataValueInt4 = uIDataValueInt3;
					num3 = 0;
					goto IL_01a1;
				case 9:
					textMeshProUGUI = textMeshProUGUI2;
					text = data.Pressure.ToString();
					goto IL_0179;
				case 4:
					((TMP_Text)(((CultivationWatchAttributeValueItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)("-0");
					goto IL_013e;
				case 3:
				{
					TextMeshProUGUI textMeshProUGUI3 = ((CultivationWatchAttributeValueItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI;
					if (!data.Increase)
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 9;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 0;
					}
					break;
				}
				case 0:
					textMeshProUGUI = textMeshProUGUI2;
					text = ZString.Format((string)("+{0}"), (data.Pressure));
					goto IL_0179;
				case 2:
					{
						((UIDataValueBase<int>)(uIDataValueInt)).SetValue((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_0179:
					obj = text;
					textMeshProUGUI4 = textMeshProUGUI;
					num = 7;
					break;
					IL_013e:
					num = 6;
					break;
					IL_01a1:
					num2 = num3;
					uIDataValueInt = uIDataValueInt4;
					num = 2;
					break;
				}
			}
		}

		public void SetData(ICultivationWatchItemData data, int idx)
		{
			((CultivationWatchAttributeValueItem)(this)).Data = (ICultivationWatchItemData)(data);
			((CultivationWatchAttributeValueItem)(this)).Update((idx));
		}
	}
}
