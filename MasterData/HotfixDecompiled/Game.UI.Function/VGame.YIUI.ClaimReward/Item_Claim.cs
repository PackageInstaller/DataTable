namespace VGame.YIUI.ClaimReward
{
	public sealed class Item_Claim : Item_ClaimBase
	{
		public void SetData(string title, int redDotCount)
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					text2 = title;
					if (text2 == null)
					{
						obj = text2;
						num = 0;
						break;
					}
					goto IL_003a;
				case 0:
					text2 = string.Empty;
					goto IL_003a;
				case 2:
					{
						string text = (string)obj;
						((TMP_Text)(((Item_ClaimBase)(this)).u_ComTxt_SelectedTextMeshProUGUI)).text = (string)(text);
						((TMP_Text)(((Item_ClaimBase)(this)).u_ComTxt_UnselectedTextMeshProUGUI)).text = (string)(text);
						((Item_Claim)(this)).SetRedDot((redDotCount));
						return;
					}
					IL_003a:
					obj = text2;
					num = 2;
					break;
				}
			}
		}

		public void SetRedDot(int count)
		{
			int num = 4;
			VGameRedDotBindSingle vGameRedDotBindSingle3 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle5 = default;
			VGameRedDotBindSingle vGameRedDotBindSingle = default;
			int num2 = default;
			while (true)
			{
				VGameRedDotBindSingle vGameRedDotBindSingle2;
				int num3;
				switch (num)
				{
				case 0:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = 1;
					goto IL_00a4;
				default:
				{
					VGameRedDotBindSingle vGameRedDotBindSingle6 = ((Item_ClaimBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle;
					if ((object)vGameRedDotBindSingle6 == null)
					{
						vGameRedDotBindSingle5 = vGameRedDotBindSingle6;
						num = 3;
					}
					else
					{
						vGameRedDotBindSingle5 = vGameRedDotBindSingle6;
						num = 2;
					}
					break;
				}
				case 2:
				{
					VGameRedDotBindSingle vGameRedDotBindSingle4 = vGameRedDotBindSingle5;
					if (count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
						num = 1;
					}
					else
					{
						vGameRedDotBindSingle3 = vGameRedDotBindSingle4;
						num = 0;
					}
					break;
				}
				case 3:
					return;
				case 1:
					vGameRedDotBindSingle2 = vGameRedDotBindSingle3;
					num3 = 0;
					goto IL_00a4;
				case 5:
					{
						((VGameRedDotBindSingle)(vGameRedDotBindSingle)).ApplyCount((num2));
						return;
					}
					IL_00a4:
					num2 = num3;
					vGameRedDotBindSingle = vGameRedDotBindSingle2;
					num = 5;
					break;
				}
			}
		}
	}
}
