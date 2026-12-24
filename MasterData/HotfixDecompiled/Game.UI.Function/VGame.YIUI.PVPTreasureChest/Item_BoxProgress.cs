namespace VGame.YIUI.PVPTreasureChest
{
	public sealed class Item_BoxProgress : Item_BoxProgressBase
	{
		public void SetData(int index, ESlider slider, ETap tap)
		{
						goto __obf_state_304_default;
			__obf_state_304_1:
				((Item_BoxProgressBase)(this)).ApplyStateTap((Item_BoxProgressBase.ETap)((int)tap));
				goto IL_001a;
			__obf_state_304_default:
				{
					int num2 = ExprUtility.Add((index), (1));
					((UIDataValueBase<int>)(((Item_BoxProgressBase)(this)).u_DataRoundNum)).SetValue((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					string text = ((Item_BoxProgress)(this)).ToChineseLower((num2));
					((UIDataValueBase<string>)(((Item_BoxProgressBase)(this)).u_DataRound)).SetValue((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((Item_BoxProgressBase)(this)).ApplyStateSlider((Item_BoxProgressBase.ESlider)((int)slider));
					bool flag = ((slider == (ESlider)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((Item_BoxProgressBase)(this)).u_ComTapsRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						goto __obf_state_304_1;
					}
					goto IL_001a;
				}
			__obf_state_304_0:
				{
					((GameObject)(((UnityEngine.Component)(((Item_BoxProgressBase)(this)).u_ComArrowRectTransform)).gameObject)).SetActive((((slider == (ESlider)2) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_304_0;


		}

		public string ToChineseLower(int n)
		{
			int num = 1;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return array[ExprUtility.Divide((n), (10))] + "十";
				case 3:
					num = ((n % (10) != 0) ? 7 : 2);
					break;
				case 6:
				{
					string[] array2 = new string[ExprUtility.Add((-201418147), (201418157))];
					array2[ExprUtility.Multiply((-1691519837), (0))] = "零";
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = "一";
					array2[2] = "二";
					array2[3] = "三";
					array2[ExprUtility.Add((2018297415), (-2018297411))] = "四";
					array2[5] = "五";
					array2[6] = "六";
					array2[7] = "七";
					array2[8] = "八";
					array2[9] = "九";
					array = array2;
					num = ((n < 10) ? 0 : 9);
					break;
				}
				default:
					num = ((n > 0) ? 6 : 4);
					break;
				case 5:
					num = ((n >= ExprUtility.Multiply((-875938825), (1760768908))) ? 3 : 8);
					break;
				case 9:
					if (n != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 5;
						break;
					}
					return "十";
				case 8:
					return "十" + array[ExprUtility.Subtract((n), (ExprUtility.Add((-201418147), (201418157))))];
				case 0:
					return array[n];
				case 4:
					return n.ToString();
				case 7:
					return array[ExprUtility.Divide((n), (10))] + "十" + array[ExprUtility.Rem((n), (10))];
				}
			}
		}
	}
}
