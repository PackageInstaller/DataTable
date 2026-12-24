namespace VGame.YIUI.Common
{
	public static class UIViewHelper
	{
		public static void AddUIScrollItems<K, T>(this K self, ref Dictionary<int, T> dictionary, int count) where K : Entity where T : Entity, IAwake
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, T>();
			}
			if (count <= 0)
			{
				return;
			}
			foreach (KeyValuePair<int, T> item in dictionary)
			{
				T value = item.Value;
				TraceRt.ViewEnter((216492486));
				((DisposeObject)(value)).Dispose();
				TraceRt.ViewExit();
			}
			dictionary.Clear();
			for (int i = 0; i < count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				int isFromPool = 1;
				TraceRt.ViewEnter((420692915));
				T val = self.AddChild<T>((byte)isFromPool != 0);
				TraceRt.ViewExit();
				T value2 = val;
				dictionary.Add(i, value2);
			}
		}

		public static T GetOrAddUISubUIs<K, T>(this K self, ref Dictionary<int, T> dictionary, int index, Transform transform) where K : Entity where T : Entity, IAwake<Transform>
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, T>();
			}
			if (dictionary.ContainsKey(index))
			{
				return dictionary[index];
			}
			int isFromPool = 1;
			TraceRt.ViewEnter((231086339));
			T val = self.AddChild<T, Transform>(transform, (byte)isFromPool != 0);
			TraceRt.ViewExit();
			T val2 = val;
			dictionary.Add(index, val2);
			return val2;
		}

		public static void RemoveUIScrollItems<K, T>(this K self, ref Dictionary<int, T> dictionary) where K : Entity where T : Entity
		{
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<int, T> item in dictionary)
			{
				T value = item.Value;
				TraceRt.ViewEnter((164888207));
				((DisposeObject)(value)).Dispose();
				TraceRt.ViewExit();
			}
			dictionary.Clear();
			dictionary = null;
		}

		public static void ResizeUIItems<K, T>(this K self, ref List<T> list, int count) where K : Entity where T : Entity, IAwake
		{
			if (list == null)
			{
				list = new List<T>();
			}
			if (count < 0)
			{
				return;
			}
			if (list.Count < count)
			{
				for (int i = list.Count; i < count; i += 1)
				{
					int isFromPool = 1;
					TraceRt.ViewEnter((36705982));
					T val = self.AddChild<T>((byte)isFromPool != 0);
					TraceRt.ViewExit();
					T item = val;
					list.Add(item);
				}
			}
			if (list.Count > count)
			{
				for (int num = ExprUtility.Subtract((list.Count), (1)); num >= count; num -= 1)
				{
					T val2 = list[num];
					list.RemoveAt(num);
					TraceRt.ViewEnter((494612815));
					((DisposeObject)(val2)).Dispose();
					TraceRt.ViewExit();
				}
			}
		}

		public static T AddUIItemAt<K, T>(this K self, ref List<T> list, int idx) where K : Entity where T : Entity, IAwake
		{
			if (list == null)
			{
				list = new List<T>();
			}
			if (idx < 0)
			{
				return null;
			}
			int isFromPool = 1;
			TraceRt.ViewEnter((208724509));
			T val = self.AddChild<T>((byte)isFromPool != 0);
			TraceRt.ViewExit();
			T val2 = val;
			list.Insert(idx, val2);
			return val2;
		}

		public static T CreateItem<K, T>(this K self, ref List<T> list) where K : Entity where T : Entity, IAwake
		{
			if (list == null)
			{
				list = new List<T>();
			}
			int isFromPool = 1;
			TraceRt.ViewEnter((324832395));
			T val = self.AddChild<T>((byte)isFromPool != 0);
			TraceRt.ViewExit();
			T val2 = val;
			list.Add(val2);
			return val2;
		}

		public static void RemoveItem<K, T>(this K self, ref List<T> list, T _iteam) where K : Entity where T : Entity, IAwake
		{
			if (list == null)
			{
				return;
			}
			for (int num = list.Count - (1); num >= 0; num = ExprUtility.Subtract((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				if (list[num] == _iteam)
				{
					list.RemoveAt(num);
					TraceRt.ViewEnter((513697243));
					((DisposeObject)(_iteam)).Dispose();
					TraceRt.ViewExit();
					break;
				}
			}
		}

		public static void ClearUIItems<K, T>(this K self, ref List<T> list) where K : Entity where T : Entity
		{
			if (list == null)
			{
				return;
			}
			foreach (T item in list)
			{
				TraceRt.ViewEnter((46078202));
				((DisposeObject)(item)).Dispose();
				TraceRt.ViewExit();
			}
			list.Clear();
		}

		public static void SetVisible(this UnityEngine.UI.LoopScrollRect loopScrollRect, bool isVisible, int count = 0)
		{
			((GameObject)(((UnityEngine.Component)(loopScrollRect)).gameObject)).SetActive(((isVisible ? ((byte)1) : ((byte)0))) != 0);
			loopScrollRect.totalCount = count;
			((UnityEngine.UI.LoopScrollRectBase)(loopScrollRect)).RefillCells((0), (((byte)(0))) != 0, (1913848805));
		}

		public static string IntToRoman(int num)
		{
			int num2 = 4;
			List<int> list = default;
			int num3 = default;
			string text = default;
			List<string> list2 = default;
			while (true)
			{
				switch (num2)
				{
				case 0:
					num -= list[num3];
					text += list2[num3];
					goto IL_0050;
				case 3:
					if (num3 >= list.Count)
					{
						return text;
					}
					goto IL_0050;
				case 2:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0084;
				case 1:
					num2 = ((num < list[num3]) ? 2 : 0);
					break;
				default:
					{
						text = "";
						list = new List<int>
						{
							1000,
							0x3508B6C7 ^ 889763139,
							500,
							400,
							100,
							90,
							ExprUtility.Multiply((204414885), (71198922)),
							40,
							10,
							9,
							5,
							ExprUtility.Add((2018297415), (-2018297411)),
							1
						};
						list2 = new List<string>
						{
							"M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX",
							"V", "IV", "I"
						};
						num3 = 0;
						goto IL_0084;
					}
					IL_0050:
					num2 = 1;
					break;
					IL_0084:
					num2 = 3;
					break;
				}
			}
		}

		public static void SetTextWithStyle(this UIDataValueString valueString, ETextStyle style, string text = null, bool replaceDefault = true)
		{
			int num;
			if (text == null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0025;
			IL_0025:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((UIDataValueBase<string>)(valueString)).SetValue((string)(((string)(text)).ToStyle((ETextStyle)((int)style), (((byte)(1))) != 0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
				return;
			}
			text = ((UIDataValueBase<string>)(valueString)).GetValue();
			goto IL_0025;
		}

		public unsafe static void SetTextWithStyle(this TMP_Text tmp, ETextStyle style, string text = null, bool replaceDefault = true)
		{
			int num;
			if (text == null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006f;
			IL_006f:
			num = 2;
			goto IL_0008;
			IL_0008:
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					color = ((Graphic)(tmp)).color;
					if (replaceDefault)
					{
						num = 3;
						continue;
					}
					goto IL_0020;
				case 3:
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((ETextStyle)((int)style)).DefaultColor()), out color);
					goto IL_0020;
				case 0:
					{
						((Graphic)(tmp)).color = (color);
						((TMP_Text)(tmp)).SetText((string)(((ETextStyle)((int)style)).ReplaceColor((string)(text))), (((byte)(1))) != 0);
						return;
					}
					IL_0020:
					num = 0;
					continue;
				}
				break;
			}
			text = ((TMP_Text)(tmp)).text;
			goto IL_006f;
		}

		public static void SetColorWithoutAlpha(this MaskableGraphic self, Color color)
		{
			color.a = ((Graphic)(self)).color.a;
			((Graphic)(self)).color = (color);
		}

		public unsafe static bool TryParseColor(string hex, out Color color)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					color = Color.white;
					num = (string.IsNullOrEmpty(hex) ? 4 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (!hex.StartsWith("#"))
					{
						num = 2;
						break;
					}
					goto IL_007f;
				case 2:
					hex = "#" + hex;
					goto IL_007f;
				case 3:
					{
						return UnityEngine.ColorUtility.TryParseHtmlString((string)(hex), out color);
					}
					IL_007f:
					num = 3;
					break;
				}
			}
		}

		public static void SetGray(this GameObject root, bool bGray, ETextStyle style = ETextStyle.Prebattle)
		{
			int num = 14;
			UIGrayscale uIGrayscale = default;
			Graphic graphic = default;
			TMP_Text tMP_Text = default;
			int num2 = default;
			TMP_Text[] array = default;
			Graphic[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((UIGrayscale)(uIGrayscale)).GrayScale = (ExprUtility.Xor((-1274468328), (-1274468121)));
					goto IL_0163;
				case 10:
					uIGrayscale = ((UnityEngine.Component)(((UnityEngine.Component)(graphic)).transform)).GetOrAddComponent<UIGrayscale>();
					num = ((!bGray) ? 2 : 12);
					continue;
				case 11:
					((TMP_Text)(tMP_Text)).SetTextWithStyle((ETextStyle)(6), (string)(((TMP_Text)(tMP_Text)).text), (((byte)(1))) != 0);
					goto IL_00fe;
				case 4:
					if ((UnityEngine.Object)(((UnityEngine.Component)(((UnityEngine.Component)(graphic)).transform)).GetComponent<UIGrayIgnore>()) == (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					goto IL_0163;
				case 9:
					((TMP_Text)(tMP_Text)).SetTextWithStyle((ETextStyle)((int)style), (string)(((TMP_Text)(tMP_Text)).text), (((byte)(1))) != 0);
					goto IL_00fe;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 13:
					((TMP_Text)(tMP_Text)).SetTextWithStyle((ETextStyle)((int)style), (string)(((TMP_Text)(tMP_Text)).text), (((byte)(1))) != 0);
					goto IL_00fe;
				case 2:
					((UIGrayscale)(uIGrayscale)).GrayScale = (0);
					goto IL_0163;
				case 6:
					array = ((GameObject)(root)).GetComponentsInChildren<TMP_Text>();
					num2 = 0;
					break;
				case 0:
					graphic = array2[num2];
					if (!(graphic is TMP_Text))
					{
						num = 5;
						continue;
					}
					goto IL_0163;
				default:
					array2 = ((GameObject)(root)).GetComponentsInChildren<Graphic>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_02ba;
				case 8:
					tMP_Text = array[num2];
					if ((UnityEngine.Object)(((UnityEngine.Component)(((TMP_Text)(tMP_Text)).transform)).GetComponent<UIGrayIgnore>()) == (UnityEngine.Object)(null))
					{
						num = (bGray ? 11 : 9);
					}
					else
					{
						num = 13;
					}
					continue;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02ba;
				case 7:
					num = ((num2 >= array2.Length) ? 6 : 0);
					continue;
				case 15:
					if (num2 < array.Length)
					{
						num = 8;
						continue;
					}
					return;
				case 5:
					{
						if (!(graphic is TMP_SubMeshUI))
						{
							num = 4;
							continue;
						}
						goto IL_0163;
					}
					IL_0163:
					num = 3;
					continue;
					IL_00fe:
					num = 1;
					continue;
					IL_02ba:
					num = 7;
					continue;
				}
				num = 15;
			}
		}
	}
}
