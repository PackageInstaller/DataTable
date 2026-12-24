namespace VGame.YIUI.Common
{
	public sealed class Item_Inbattle_SideTab : Item_Inbattle_SideTabBase
	{
		private bool m_IsRight;

		public void SetData(string name, string icon, bool isSelected, bool isRight)
		{
			int num = 2;
			Item_Inbattle_SideTab item_Inbattle_SideTab5 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			Item_Inbattle_SideTab item_Inbattle_SideTab3 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj2 = default;
			Item_Inbattle_SideTab item_Inbattle_SideTab4 = default;
			int num4 = default;
			Item_Inbattle_SideTab item_Inbattle_SideTab = default;
			int num2 = default;
			while (true)
			{
				Item_Inbattle_SideTab item_Inbattle_SideTab6;
				int num5;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				Item_Inbattle_SideTab item_Inbattle_SideTab2;
				int num3;
				TextMeshProUGUI textMeshProUGUI3;
				string text2;
				switch (num)
				{
				case 4:
					item_Inbattle_SideTab6 = item_Inbattle_SideTab5;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a9;
				case 9:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					((Item_Inbattle_SideTab)(this)).SetIcon((string)(icon));
					if (!isSelected)
					{
						item_Inbattle_SideTab3 = this;
						num = 5;
					}
					else
					{
						item_Inbattle_SideTab3 = this;
						num = 6;
					}
					break;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_0158;
				case 7:
					item_Inbattle_SideTab6 = item_Inbattle_SideTab5;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a9;
				case 5:
					item_Inbattle_SideTab2 = item_Inbattle_SideTab3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0180;
				case 3:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
					textMeshProUGUI2 = ((Item_Inbattle_SideTabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI;
					text = name;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 0;
						break;
					}
					goto IL_0158;
				case 1:
					textMeshProUGUI3 = textMeshProUGUI4;
					text2 = string.Empty;
					goto IL_013d;
				default:
					m_IsRight = isRight;
					textMeshProUGUI3 = ((Item_Inbattle_SideTabBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					text2 = name;
					if (text2 == null)
					{
						obj2 = text2;
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 1;
						break;
					}
					goto IL_013d;
				case 8:
					((Item_Inbattle_SideTabBase)(item_Inbattle_SideTab4)).ApplyStateIsSelect((Item_Inbattle_SideTabBase.EIsSelect)(num4));
					if (!isRight)
					{
						item_Inbattle_SideTab5 = this;
						num = 7;
					}
					else
					{
						item_Inbattle_SideTab5 = this;
						num = 4;
					}
					break;
				case 6:
					item_Inbattle_SideTab2 = item_Inbattle_SideTab3;
					num3 = 0;
					goto IL_0180;
				case 10:
					{
						((Item_Inbattle_SideTabBase)(item_Inbattle_SideTab)).ApplyStateTabSide((Item_Inbattle_SideTabBase.ETabSide)(num2));
						return;
					}
					IL_0158:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 9;
					break;
					IL_013d:
					obj2 = text2;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 3;
					break;
					IL_01a9:
					num2 = num5;
					item_Inbattle_SideTab = item_Inbattle_SideTab6;
					num = 10;
					break;
					IL_0180:
					num4 = num3;
					item_Inbattle_SideTab4 = item_Inbattle_SideTab2;
					num = 8;
					break;
				}
			}
		}

		private void SetIcon(string icon)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_Inbattle_SideTabBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Inbattle_SideTabBase)(this)).u_ComImg_Icon_1Image)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					num = (string.IsNullOrEmpty(icon) ? 1 : 2);
					break;
				case 2:
					((ETTask)(((Image)(((Item_Inbattle_SideTabBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((ETTask)(((Image)(((Item_Inbattle_SideTabBase)(this)).u_ComImg_Icon_1Image)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_Inbattle_SideTabBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Inbattle_SideTabBase)(this)).u_ComImg_Icon_1Image)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
			}
		}

		public void SetSelected(bool isSelected)
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			Item_Inbattle_SideTab item_Inbattle_SideTab2 = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			object obj = default;
			Item_Inbattle_SideTab item_Inbattle_SideTab3 = default;
			int num3 = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter;
				string text;
				Item_Inbattle_SideTab item_Inbattle_SideTab;
				int num2;
				switch (num)
				{
				case 3:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "Switch_R";
					goto IL_0103;
				case 5:
					item_Inbattle_SideTab = item_Inbattle_SideTab2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00dc;
				case 6:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter3)).PlayByCustomAnimEvent((string)(obj)))).Coroutine();
					return;
				default:
					if (!isSelected)
					{
						item_Inbattle_SideTab2 = this;
						num = 1;
					}
					else
					{
						item_Inbattle_SideTab2 = this;
						num = 5;
					}
					break;
				case 4:
				{
					UIAnimationAdapter uIAnimationAdapter4 = ((Item_Inbattle_SideTabBase)(this)).u_ComItem_Inbattle_SideTabUIAnimationAdapter;
					if (!m_IsRight)
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 0;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 3;
					}
					break;
				}
				case 7:
					((Item_Inbattle_SideTabBase)(item_Inbattle_SideTab3)).ApplyStateIsSelect((Item_Inbattle_SideTabBase.EIsSelect)(num3));
					if (isSelected)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "Switch_L";
					goto IL_0103;
				case 1:
					{
						item_Inbattle_SideTab = item_Inbattle_SideTab2;
						num2 = 1;
						goto IL_00dc;
					}
					IL_00dc:
					num3 = num2;
					item_Inbattle_SideTab3 = item_Inbattle_SideTab;
					num = 7;
					break;
					IL_0103:
					obj = text;
					uIAnimationAdapter3 = uIAnimationAdapter;
					num = 6;
					break;
				}
			}
		}
	}
}
