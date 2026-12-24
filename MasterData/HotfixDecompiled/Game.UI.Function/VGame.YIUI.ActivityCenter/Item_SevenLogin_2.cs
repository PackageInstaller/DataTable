namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_SevenLogin_2 : Item_SevenLogin_2Base, ISevenLoginItem
	{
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
					if (data == null)
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(((Item_SevenLogin_2Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(data.Day.ToString());
					((TMP_Text)(((Item_SevenLogin_2Base)(this)).u_ComTxt_Num_1TextMeshProUGUI)).text = (string)(data.Day.ToString());
					((Item_SevenLogin_2)(this)).SetCardName((data.ItemId));
					((Item_SevenLogin_2)(this)).SetIcon((data.ItemId));
					((Item_SevenLogin_2Base)(this)).ApplyStateRewardState((Item_SevenLogin_2Base.ERewardState)((int)Item_SevenLogin_2.ToRewardState((EnumComRewardStatus)((int)data.State))));
					return;
				}
				num = 0;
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
				case 0:
					return;
				case 2:
				{
					Action<int> click = m_Click;
					if (click == null)
					{
						action = click;
						num = 0;
					}
					else
					{
						action = click;
						num = 3;
					}
					break;
				}
				case 3:
					action(m_Data.TaskId);
					return;
				case 1:
					num = ((m_Data.State == (EnumComRewardStatus)(1)) ? 2 : 5);
					break;
				default:
					if (m_Data != null)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					((Item_SevenLogin_2)(this)).ShowItemTips();
					return;
				}
			}
		}

		private void ShowItemTips()
		{
			int num = 0;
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
				case 1:
					UITipsPanelHelper.ShowItemTips((RectTransform)(OwnerRectTransform), (m_Data.ItemId), (TipsAlignCorner)(1), (TipsAlignDir)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (default));
					return;
				}
				num = 1;
			}
		}

		private void SetCardName(int itemId)
		{
			int num = 5;
			CItemConf cItemConf2 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				object obj3;
				switch (num)
				{
				case 3:
					obj4 = string.Empty;
					goto IL_009f;
				case 2:
					obj3 = null;
					goto IL_0086;
				case 0:
					obj3 = ((CItemConf)(cItemConf2)).Name;
					goto IL_0086;
				case 1:
					obj4 = obj2;
					if (obj4 == null)
					{
						obj = obj4;
						num = 3;
						break;
					}
					goto IL_009f;
				default:
				{
					CItemConf cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf == null)
					{
						cItemConf2 = cItemConf;
						num = 2;
					}
					else
					{
						cItemConf2 = cItemConf;
						num = 0;
					}
					break;
				}
				case 4:
					{
						string text = (string)obj;
						((TMP_Text)(((Item_SevenLogin_2Base)(this)).u_ComTxt_CardNameTextMeshProUGUI)).text = (string)(text);
						((TMP_Text)(((Item_SevenLogin_2Base)(this)).u_ComTxt_CardName_1TextMeshProUGUI)).text = (string)(text);
						return;
					}
					IL_0086:
					obj2 = obj3;
					num = 1;
					break;
					IL_009f:
					obj = obj4;
					num = 4;
					break;
				}
			}
		}

		private void SetIcon(int itemId)
		{
			int num = 1;
			CItemConf cItemConf = default;
			object value = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_006e;
				case 2:
					obj = ((CItemConf)(cItemConf)).ItemIconName;
					goto IL_006e;
				case 3:
					{
						string.IsNullOrEmpty((string)value);
						return;
					}
					IL_006e:
					value = obj;
					num = 3;
					continue;
				}
				CItemConf cItemConf2 = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				if (cItemConf2 == null)
				{
					cItemConf = cItemConf2;
					num = 0;
				}
				else
				{
					cItemConf = cItemConf2;
					num = 2;
				}
			}
		}

		private static ERewardState ToRewardState(EnumComRewardStatus state)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((state == (EnumComRewardStatus)(1)) ? 0 : 1);
					break;
				case 1:
					if ((uint)(state - 2) <= (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return (ERewardState)2;
					}
					num = 2;
					break;
				case 0:
					return (ERewardState)(1);
				case 2:
					return (ERewardState)(0);
				}
			}
		}
	}
}
