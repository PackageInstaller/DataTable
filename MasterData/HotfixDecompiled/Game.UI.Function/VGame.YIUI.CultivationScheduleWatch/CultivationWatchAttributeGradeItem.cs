namespace VGame.YIUI.CultivationScheduleWatch
{
	public sealed class CultivationWatchAttributeGradeItem : CultivationWatchAttributeGradeItemBase, ICultivationWatchItem, IUIElement<ICultivationWatchItemData>
	{
		public bool isShowAnim;

		public ICultivationWatchItemData Data { get; set; }

		public GameObject Owner => OwnerGameObject;

		public void Update(int idx)
		{
			int num = 1;
			CultivationWatchAttributeGradeData cultivationWatchAttributeGradeData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					CultivationWatchItemAnimHelper.PlayItemShowAnim((Animator)(((CultivationWatchAttributeGradeItemBase)(this)).u_ComCultivationWatchAttributeGradeItemAnimator), (idx));
					isShowAnim = (byte)(1) != 0;
					return;
				default:
					cultivationWatchAttributeGradeData = ((CultivationWatchAttributeGradeItem)(this)).Data as CultivationWatchAttributeGradeData;
					num = ((cultivationWatchAttributeGradeData == null) ? 0 : 3);
					break;
				case 0:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationWatchAttributeGradeItem)(this)).Update((CultivationWatchAttributeGradeData)(cultivationWatchAttributeGradeData));
					if (!isShowAnim)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		private void Update(CultivationWatchAttributeGradeData data)
		{
			int num = 3;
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
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0106;
				case 1:
					uIDataValueInt2 = uIDataValueInt3;
					num3 = 0;
					goto IL_0106;
				case 2:
					{
						((UIDataValueBase<int>)(uIDataValueInt)).SetValue((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_0106:
					num2 = num3;
					uIDataValueInt = uIDataValueInt2;
					num = 2;
					continue;
				}
				((HeadSmallItem)(((CultivationWatchAttributeGradeItemBase)(this)).u_UIHeadSmallItem)).SetIcon((cfg.ip_character.IPCharacterEnum)((int)data.IP), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				string text = CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)data.AttributeType));
				((TMP_Text)(((CultivationWatchAttributeGradeItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(text);
				((TMP_Text)(((CultivationWatchAttributeGradeItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}<color=#F28925FF>→{1}</color>"), (cfg.Cultivation.EAttributeGradeType)((int)data.PrevGradeType), (cfg.Cultivation.EAttributeGradeType)((int)data.NextGradeType)));
				UIDataValueInt uIDataValueInt4 = ((CultivationWatchAttributeGradeItemBase)(this)).u_DataExtra;
				if (!((CultivationWatchAttributeGradeData)(data)).GreatSuccess)
				{
					uIDataValueInt3 = uIDataValueInt4;
					num = 1;
				}
				else
				{
					uIDataValueInt3 = uIDataValueInt4;
					num = 0;
				}
			}
		}

		public void SetData(ICultivationWatchItemData data, int idx)
		{
			((CultivationWatchAttributeGradeItem)(this)).Data = (ICultivationWatchItemData)(data);
			((CultivationWatchAttributeGradeItem)(this)).Update((idx));
		}
	}
}
