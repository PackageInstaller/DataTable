namespace VGame.FunctionView
{
	public class Lang
	{
		public static string GetText(int id, bool getEn = false)
		{
			int num = 2;
			cfg.common.Text text2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 1:
					text = ((cfg.common.Text)(text2)).Zh;
					goto IL_009f;
				case 3:
					text = ((cfg.common.Text)(text2)).En;
					goto IL_009f;
				case 0:
					Log.LogWarning((string)("No Text defined id:{0}"), (id));
					return "";
				case 4:
					{
						return EscapeCharUtil.ToEscape((string)(obj));
					}
					IL_009f:
					obj = text;
					num = 4;
					continue;
				}
				text2 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((id));
				if (text2 != null)
				{
					num = ((!getEn) ? 1 : 3);
				}
				else
				{
					num = 0;
				}
			}
		}

		public static string GetPhoneText(int id, bool getEn = false)
		{
			int num = 1;
			cfg.common.Text text2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 4:
					text = ((cfg.common.Text)(text2)).Zh;
					goto IL_009c;
				case 3:
					text = ((cfg.common.Text)(text2)).En;
					goto IL_009c;
				case 0:
					Log.LogWarning((string)("No Text defined id:{0}"), (id));
					return "";
				case 2:
					{
						return EscapeCharUtil.ToEscape((string)(obj));
					}
					IL_009c:
					obj = text;
					num = 2;
					continue;
				}
				text2 = ((TbPhoneText)(((Tables)(CfgManager.tables)).TbPhoneText)).GetOrDefault((id));
				if (text2 != null)
				{
					num = ((!getEn) ? 4 : 3);
				}
				else
				{
					num = 0;
				}
			}
		}

		public static bool IsPhoneTextPureString(int id, bool getEn = false)
		{
			int num = 5;
			cfg.common.Text text2 = default;
			string text3 = default;
			object obj = default;
			List<KeyValuePair<string, string>> list = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 4:
					text = ((cfg.common.Text)(text2)).En;
					goto IL_013c;
				case 2:
					text3 = (string)obj;
					num = (string.IsNullOrEmpty(text3) ? 1 : 8);
					break;
				case 0:
					if (list.Count != 0)
					{
						num = 6;
						break;
					}
					goto IL_0051;
				case 7:
					Log.LogWarning((string)("No Text defined id:{0}"), (id));
					return (byte)(1) != 0;
				default:
					text2 = ((TbPhoneText)(((Tables)(CfgManager.tables)).TbPhoneText)).GetOrDefault((id));
					if (text2 == null)
					{
						num = 7;
					}
					else
					{
						num = (getEn ? 4 : 3);
					}
					break;
				case 1:
					return (byte)(1) != 0;
				case 8:
					list = EscapeCharUtil.ParseToTupleArray((string)(text3));
					if (list != null)
					{
						num = 0;
						break;
					}
					goto IL_0051;
				case 3:
					text = ((cfg.common.Text)(text2)).Zh;
					goto IL_013c;
				case 9:
					return (byte)(1) != 0;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_0051:
					num = 9;
					break;
					IL_013c:
					obj = text;
					num = 2;
					break;
				}
			}
		}

		public static string GetText(int id, params object[] args)
		{
			int num = 0;
			cfg.common.Text text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogWarning((string)("No Text defined id:{0}"), (id));
					return "";
				default:
					text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((id));
					num = ((text != null) ? 1 : 2);
					break;
				case 1:
					return ZString.Format((string)(EscapeCharUtil.ToEscape((string)(((cfg.common.Text)(text)).Zh))), (args));
				}
			}
		}

		public static string GetText(int id, IBlackboard blackboard, params object[] args)
		{
			int num = 2;
			cfg.common.Text text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((id));
					num = ((text != null) ? 1 : 0);
					break;
				case 0:
					Log.LogWarning((string)("No Text defined id:{0}"), (id));
					return "";
				case 1:
					return ReplacementMethods.ReplacePlaceholders((string)(ZString.Format((string)(EscapeCharUtil.ToEscape((string)(((cfg.common.Text)(text)).Zh))), (args))), (IBlackboard)(blackboard));
				}
			}
		}

		public static string FmtTimeFromSeconds(int seconds)
		{
			int num = 4;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Divide((seconds), (60));
					num = ((num3 <= (0x7D30D9B4 ^ 2100353423)) ? 3 : 2);
					break;
				case 0:
				{
					int num6 = 39;
					object[] array3 = new object[1];
					array3[0] = seconds;
					return Lang.GetText((num6), (array3));
				}
				default:
					num = ((seconds > 60) ? 1 : 0);
					break;
				case 3:
				{
					int num5 = 38;
					object[] array2 = new object[2];
					array2[0] = num3;
					array2[1] = ExprUtility.Rem((seconds), (60));
					return Lang.GetText((num5), (array2));
				}
				case 2:
				{
					int num2 = num3 / 60;
					int num4 = 37;
					object[] array = new object[3];
					array[0] = num2;
					array[1] = ExprUtility.Rem((num3), (60));
					array[2] = seconds % 60;
					return Lang.GetText((num4), (array));
				}
				}
			}
		}

		public static string GetDialogue(int id)
		{
			return "";
		}

		public static string GetTalk(int id)
		{
			return "";
		}

		public static string GetTalk(int id, params object[] args)
		{
			return "";
		}

		public static string GetLvName(int level)
		{
						goto __obf_state_378_default;
			__obf_state_378_2:
				if (level >= ((TbParam)(((Tables)(CfgManager.tables)).TbParam)).LevelNames.Length)
				{
					goto IL_0067;
				}
				goto __obf_state_378_1;
			__obf_state_378_default:
				if (level >= 0)
				{
					goto __obf_state_378_2;
				}
				goto IL_0067;
			__obf_state_378_1:
				{
					return ((TbParam)(((Tables)(CfgManager.tables)).TbParam)).LevelNames[level];
				}
			IL_0067:
				return "";


		}

		public static List<TextParagraph> GetTextParagraphs(string text)
		{
			int num = 1;
			List<TextParagraph> list = default;
			string[] array = default;
			int num2 = default;
			string text2 = default;
			string text3 = default;
			Match match = default;
			string text4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(text))
					{
						return new List<TextParagraph>();
					}
					num = 0;
					break;
				case 0:
					list = new List<TextParagraph>();
					array = Regex.Split((string)(text), (string)("<p>|</p>"));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e3;
				case 2:
					{
						text2 = array[num2];
						text3 = string.Empty;
						IEnumerator enumerator = Regex.Matches((string)(text2), (string)("<h>(.*?)</h>")).GetEnumerator();
						try
						{
							while (true)
							{
								IL_0129:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a3;
										}
										num = 2;
										continue;
									case 0:
										text3 = ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(ExprUtility.Xor((-2097817526), (-2097817525)))])).Value.Trim();
										goto end_IL_00a3;
									}
									match = (Match)enumerator.Current;
									if (((Group)(match)).Success)
									{
										num = 0;
										continue;
									}
									goto IL_0129;
									continue;
									end_IL_00a3:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 2;
						goto IL_0180;
					}
					IL_01e3:
					num = 3;
					goto IL_0180;
					IL_0180:
					while (true)
					{
						switch (num)
						{
						case 3:
							goto end_IL_0180;
						case 0:
							if (!string.IsNullOrEmpty(text4))
							{
								goto IL_01ec;
							}
							goto IL_021a;
						case 1:
							goto IL_01f5;
						case 4:
							{
								list.Add(new TextParagraph
								{
									Title = text3,
									Content = text4
								});
								goto IL_021a;
							}
							IL_021a:
							num = 1;
							continue;
						}
						text4 = Regex.Replace((string)(text2), (string)("<h>.*?</h>"), (string)("")).Trim();
						if (string.IsNullOrEmpty(text3))
						{
							num = 0;
							continue;
						}
						goto IL_01ec;
						IL_01ec:
						num = 4;
						continue;
						end_IL_0180:
						break;
					}
					if (num2 < array.Length)
					{
						num = 2;
						break;
					}
					return list;
					IL_01f5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01e3;
				}
			}
		}

		public static string ConvertPAndHTags(string text)
		{
			int num = 1;
			StringBuilder stringBuilder = default;
			string[] array = default;
			int num3 = default;
			int num2 = default;
			string text2 = default;
			string value = default;
			Match match = default;
			string value2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					stringBuilder = new StringBuilder();
					array = Regex.Split((string)(text), (string)("<p>|</p>"));
					num3 = array.Length;
					num2 = 0;
					goto IL_0240;
				default:
					if (string.IsNullOrEmpty(text))
					{
						return string.Empty;
					}
					num = 2;
					break;
				case 0:
					{
						text2 = array[num2];
						value = string.Empty;
						IEnumerator enumerator = Regex.Matches((string)(text2), (string)("<h>(.*?)</h>")).GetEnumerator();
						try
						{
							while (true)
							{
								IL_0117:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										value = ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value.Trim();
										goto end_IL_00a0;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a0;
										}
										num = 1;
										continue;
									}
									match = (Match)enumerator.Current;
									if (((Group)(match)).Success)
									{
										num = 0;
										continue;
									}
									goto IL_0117;
									continue;
									end_IL_00a0:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 6;
						goto IL_017a;
					}
					IL_0240:
					num = 0;
					goto IL_017a;
					IL_017a:
					while (true)
					{
						switch (num)
						{
						case 4:
							break;
						case 3:
							value2 = Regex.Replace((string)(text2), (string)("<h>.*?</h>"), (string)("")).Trim();
							if (!string.IsNullOrEmpty(value2))
							{
								num = 2;
								continue;
							}
							goto IL_0266;
						case 2:
							stringBuilder.Append(value2);
							if (num2 < num3 - (1))
							{
								num = 5;
								continue;
							}
							goto IL_0266;
						default:
							if (!string.IsNullOrEmpty(value))
							{
								num = 1;
								continue;
							}
							goto IL_025a;
						case 5:
							stringBuilder.Append(Environment.NewLine);
							goto IL_0266;
						case 1:
							stringBuilder.Append(value);
							stringBuilder.Append(Environment.NewLine);
							goto IL_025a;
						case 0:
							goto IL_0289;
						case 7:
							{
								return stringBuilder.ToString();
							}
							IL_025a:
							num = 3;
							continue;
							IL_0266:
							num = 4;
							continue;
						}
						break;
						IL_0289:
						if (num2 >= num3)
						{
							num = 7;
							continue;
						}
						goto IL_0057;
					}
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0240;
					IL_0057:
					num = 0;
					break;
				}
			}
		}
	}
}
