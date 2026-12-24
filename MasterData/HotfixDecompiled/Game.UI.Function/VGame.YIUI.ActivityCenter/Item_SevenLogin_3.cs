namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_SevenLogin_3 : Item_SevenLogin_3Base, ISevenLoginItem
	{
		private const int GrandDay = 7;

		private SevenLoginDayData m_Data;

		private Action<int> m_Click;

		public void SetData(SevenLoginDayData data, Action<int> onClick)
		{
			int num = 4;
			Item_SevenLogin_3 item_SevenLogin_3 = default;
			Item_SevenLogin_3 item_SevenLogin_ = default;
			int num2 = default;
			while (true)
			{
				Item_SevenLogin_3 item_SevenLogin_2;
				int num3;
				switch (num)
				{
				default:
					m_Data = data;
					m_Click = onClick;
					num = ((data == null) ? 2 : 5);
					break;
				case 0:
					item_SevenLogin_2 = item_SevenLogin_3;
					num3 = 0;
					goto IL_00fc;
				case 5:
					((TMP_Text)(((Item_SevenLogin_3Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0:00}"), (data.Day)));
					((Item_SevenLogin_3)(this)).SetIcon((data.ItemId));
					((Item_SevenLogin_3)(this)).SetQuantity((data.ItemCount));
					if (data.Day < 7)
					{
						item_SevenLogin_3 = this;
						num = 1;
					}
					else
					{
						item_SevenLogin_3 = this;
						num = 0;
					}
					break;
				case 1:
					item_SevenLogin_2 = item_SevenLogin_3;
					num3 = 1;
					goto IL_00fc;
				case 2:
					((Item_SevenLogin_3)(this)).SetQuantity((0));
					return;
				case 3:
					{
						((Item_SevenLogin_3Base)(item_SevenLogin_)).ApplyStateStar((Item_SevenLogin_3Base.EStar)(num2));
						((Item_SevenLogin_3Base)(this)).ApplyStateColor((Item_SevenLogin_3Base.EColor)((int)Item_SevenLogin_3.ToQualityColor((data.ItemId))));
						((Item_SevenLogin_3)(this)).ApplyRewardState((EnumComRewardStatus)((int)data.State));
						return;
					}
					IL_00fc:
					num2 = num3;
					item_SevenLogin_ = item_SevenLogin_2;
					num = 3;
					break;
				}
			}
		}

		protected override void OnEventClickAction()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Data == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					action(m_Data.TaskId);
					return;
				case 3:
					num = ((m_Data.State != (EnumComRewardStatus)(1)) ? 1 : 5);
					break;
				case 4:
					return;
				case 5:
				{
					Action<int> click = m_Click;
					if (click == null)
					{
						action = click;
						num = 4;
					}
					else
					{
						action = click;
						num = 0;
					}
					break;
				}
				case 1:
					((Item_SevenLogin_3)(this)).ShowItemTips();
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
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((CItemConf)(cItemConf)).ItemIconName;
					goto IL_008a;
				case 4:
					text = (string)obj2;
					if (!string.IsNullOrEmpty(text))
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					obj = null;
					goto IL_008a;
				case 3:
					{
						((ETTask)(((Image)(((Item_SevenLogin_3Base)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_008a:
					obj2 = obj;
					num = 4;
					continue;
				}
				CItemConf cItemConf2 = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				if (cItemConf2 == null)
				{
					cItemConf = cItemConf2;
					num = 1;
				}
				else
				{
					cItemConf = cItemConf2;
					num = 0;
				}
			}
		}

		private void SetQuantity(long count)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((Item_SevenLogin_3Base)(this)).u_ComTxt_QuantityTextMeshProUGUI)).text = (string)(count.ToString());
					return;
				}
				bool flag = count > ExprUtility.Xor((-2097817526), (-2097817525));
				((GameObject)(((UnityEngine.Component)(((Item_SevenLogin_3Base)(this)).u_ComQuantityRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				if (flag)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ApplyRewardState(EnumComRewardStatus state)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((state != (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 1);
					break;
				case 1:
					((Item_SevenLogin_3Base)(this)).ApplyStateSelect((Item_SevenLogin_3Base.ESelect)(0));
					((Item_SevenLogin_3Base)(this)).ApplyStateCompleted((Item_SevenLogin_3Base.ECompleted)(1));
					return;
				case 4:
					num = (((uint)(state - 2) > (uint)(1)) ? 2 : 3);
					break;
				case 3:
					((Item_SevenLogin_3Base)(this)).ApplyStateSelect((Item_SevenLogin_3Base.ESelect)(1));
					((Item_SevenLogin_3Base)(this)).ApplyStateCompleted((Item_SevenLogin_3Base.ECompleted)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 2:
					((Item_SevenLogin_3Base)(this)).ApplyStateSelect((Item_SevenLogin_3Base.ESelect)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((Item_SevenLogin_3Base)(this)).ApplyStateCompleted((Item_SevenLogin_3Base.ECompleted)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
			}
		}

		private static EColor ToQualityColor(int itemId)
		{
			int num = 3;
			CItemConf cItemConf2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = (int)((CItemConf)(cItemConf2)).Quality;
					goto IL_00eb;
				case 2:
					return (EColor)(4);
				case 0:
				{
					EItemQualityType eItemQualityType = (EItemQualityType)num3;
					switch (eItemQualityType - 2)
					{
					default:
						num = 6;
						break;
					case EItemQualityType.EXCELLENT:
						return (EColor)3;
					case EItemQualityType.SUPERIOR:
						num = 2;
						break;
					case EItemQualityType.TEST:
						num = 5;
						break;
					case EItemQualityType.NORMAL:
						return (EColor)2;
					}
					break;
				}
				default:
				{
					CItemConf cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf == null)
					{
						cItemConf2 = cItemConf;
						num = 4;
					}
					else
					{
						cItemConf2 = cItemConf;
						num = 1;
					}
					break;
				}
				case 5:
					return (EColor)(1);
				case 4:
					num2 = 0;
					goto IL_00eb;
				case 6:
					{
						return (EColor)(0);
					}
					IL_00eb:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}
	}
}
