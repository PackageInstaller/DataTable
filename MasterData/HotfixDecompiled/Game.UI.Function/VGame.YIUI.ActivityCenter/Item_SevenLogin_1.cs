namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_SevenLogin_1 : Item_SevenLogin_1Base, ISevenLoginItem
	{
		private const int ClaimTextId = 1500014;

		private SevenLoginDayData m_Data;

		private Action<int> m_Click;

		public void SetData(SevenLoginDayData data, Action<int> onClick)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					m_Data = data;
					m_Click = onClick;
					num = ((data == null) ? 2 : 0);
					break;
				case 2:
					((Item_SevenLogin_1)(this)).SetQuantity((0), (((byte)(0))) != 0);
					((Item_SevenLogin_1Base)(this)).ApplyStateRewardState((Item_SevenLogin_1Base.ERewardState)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 0:
				{
					ERewardState eRewardState = Item_SevenLogin_1.ToRewardState((EnumComRewardStatus)((int)data.State));
					((TMP_Text)(((Item_SevenLogin_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(data.Day.ToString());
					((TMP_Text)(((Item_SevenLogin_1Base)(this)).u_ComTxt_Num_1TextMeshProUGUI)).text = (string)(data.Day.ToString());
					((TMP_Text)(((Item_SevenLogin_1Base)(this)).u_ComTxt_LabelTextMeshProUGUI)).text = (string)(Lang.GetText((1500014), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					((Item_SevenLogin_1)(this)).SetIcon((data.ItemId));
					((Item_SevenLogin_1)(this)).SetQuantity((data.ItemCount), (((eRewardState == (ERewardState)2) ? ((byte)1) : ((byte)0))) != 0);
					((Item_SevenLogin_1Base)(this)).ApplyStateRewardState((Item_SevenLogin_1Base.ERewardState)((int)eRewardState));
					return;
				}
				}
			}
		}

		protected override void OnEventClickAction()
		{
			int num = 4;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					Action<int> click = m_Click;
					if (click == null)
					{
						action = click;
						num = 3;
					}
					else
					{
						action = click;
						num = 1;
					}
					break;
				}
				case 3:
					return;
				case 1:
					action(m_Data.TaskId);
					return;
				default:
					if (m_Data != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					num = ((m_Data.State != (EnumComRewardStatus)(1)) ? 0 : 5);
					break;
				case 0:
					((Item_SevenLogin_1)(this)).ShowItemTips();
					return;
				}
			}
		}

		private void ShowItemTips()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					UITipsPanelHelper.ShowItemTips((RectTransform)(OwnerRectTransform), (m_Data.ItemId), (TipsAlignCorner)(1), (TipsAlignDir)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (default));
					return;
				}
				num = 0;
			}
		}

		private void SetIcon(int itemId)
		{
			int num = 2;
			CItemConf cItemConf = default;
			string text = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((CItemConf)(cItemConf)).ItemIconName;
					goto IL_008a;
				case 3:
					obj2 = null;
					goto IL_008a;
				case 4:
					text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						((ETTask)(((Image)(((Item_SevenLogin_1Base)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						((ETTask)(((Image)(((Item_SevenLogin_1Base)(this)).u_ComImg_Item_1Image)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_008a:
					obj = obj2;
					num = 4;
					continue;
				}
				CItemConf cItemConf2 = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				if (cItemConf2 == null)
				{
					cItemConf = cItemConf2;
					num = 3;
				}
				else
				{
					cItemConf = cItemConf2;
					num = 0;
				}
			}
		}

		private void SetQuantity(long count, bool claimed)
		{
			int num = 0;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 2:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d8;
				case 3:
					gameObject2 = gameObject3;
					num3 = (((claimed ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00d8;
				case 1:
					((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_SevenLogin_1Base)(this)).u_ComQuantity_1RectTransform)).gameObject)).SetActive((((flag & claimed) ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					{
						string text = count.ToString();
						((TMP_Text)(((Item_SevenLogin_1Base)(this)).u_ComTxt_QuantityTextMeshProUGUI)).text = (string)(text);
						((TMP_Text)(((Item_SevenLogin_1Base)(this)).u_ComTxt_Quantity_1TextMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_00d8:
					num2 = num3;
					gameObject = gameObject2;
					num = 1;
					continue;
				}
				flag = count > (1);
				GameObject gameObject4 = ((UnityEngine.Component)(((Item_SevenLogin_1Base)(this)).u_ComQuantityRectTransform)).gameObject;
				if (flag)
				{
					gameObject3 = gameObject4;
					num = 3;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 2;
				}
			}
		}

		private static ERewardState ToRewardState(EnumComRewardStatus state)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ERewardState)(1);
				case 3:
					if ((uint)(state - 2) > (uint)(1))
					{
						num = 0;
						break;
					}
					return (ERewardState)2;
				default:
					num = ((state == (EnumComRewardStatus)(1)) ? 1 : 3);
					break;
				case 0:
					return (ERewardState)ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}
	}
}
