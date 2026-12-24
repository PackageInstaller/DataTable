namespace RedBlueGames.Tools.TextTyper
{
	public class RichTextTag
	{
		public static readonly RichTextTag ClearColorTag = new RichTextTag("<color=#00000000>");

		private const char OpeningNodeDelimeter = '<';

		private const char CloseNodeDelimeter = '>';

		private const char EndTagDelimeter = '/';

		private const char ParameterDelimeter = '=';

		public string TagText { get; private set; }

		public string ClosingTagText
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return $"</{((RichTextTag)(this)).TagType}>";
					case 0:
						return ((RichTextTag)(this)).TagText;
					}
					num = (((RichTextTag)(this)).IsClosingTag ? 0 : 2);
				}
			}
		}

		public string TagType
		{
			get
			{
				int num = 1;
				string text = default;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					default:
					{
						text = ((RichTextTag)(this)).TagText.Substring(1, ((RichTextTag)(this)).TagText.Length - 2);
						text = text.TrimStart((char)47);
						char[] array = new char[2];
						array[0] = (char)32;
						array[1] = (char)(61);
						char[] anyOf = array;
						int num4 = text.IndexOfAny(anyOf);
						if (num4 <= 0)
						{
							num = 0;
							break;
						}
						num3 = num4;
						goto IL_00c7;
					}
					case 0:
						num3 = text.Length;
						goto IL_00c7;
					case 2:
						{
							int length = num2;
							return text.Substring(ExprUtility.Multiply((-1691519837), (0)), length);
						}
						IL_00c7:
						num2 = num3;
						num = 2;
						break;
					}
				}
			}
		}

		public string Parameter
		{
			get
			{
				int num = 3;
				string text = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (text[0] == 34)
						{
							num = 0;
							continue;
						}
						break;
					default:
						num2 = ((RichTextTag)(this)).TagText.IndexOf((char)ExprUtility.Xor((331571430), (331571419)));
						if (num2 >= 0)
						{
							num = 1;
							continue;
						}
						return string.Empty;
					case 0:
						if (text[ExprUtility.Subtract((text.Length), (1))] == 34)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						text = text.Substring(1, text.Length - 2);
						break;
					case 1:
					{
						int length = ExprUtility.Subtract((((RichTextTag)(this)).TagText.Length - num2), (2));
						text = ((RichTextTag)(this)).TagText.Substring(num2 + (1), length);
						if (text.Length > 0)
						{
							num = 4;
							continue;
						}
						break;
					}
					}
					break;
				}
				return text;
			}
		}

		public bool IsOpeningTag => (((RichTextTag)(this)).IsClosingTag ? 1 : 0) == 0;

		public bool IsClosingTag
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((RichTextTag)(this)).TagText[1] == 47;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((RichTextTag)(this)).TagText.Length <= 2) ? 1 : 0);
				}
			}
		}

		public int Length => ((RichTextTag)(this)).TagText.Length;

		public RichTextTag(string tagText)
		{
			((RichTextTag)(this)).TagText = (string)(tagText);
		}

		public static bool StringStartsWithTag(string text)
		{
			char c = (char)60;
			return text.StartsWith(c.ToString());
		}

		public static RichTextTag ParseNext(string text)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_19_default;
			__obf_state_19_0:
				num3 = text.IndexOf((char)(62));
				if (num3 < 0)
				{
					return null;
				}
				goto __obf_state_19_2;
			__obf_state_19_default:
				num2 = text.IndexOf((char)60);
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					return null;
				}
				goto __obf_state_19_0;
			__obf_state_19_2:
				return new RichTextTag(text.Substring(num2, ExprUtility.Add((num3 - num2), (1))));


		}

		public static string ReplaceTagsFromString(string text, string tagType, ET.Scene clientScene)
		{
			int num = 5;
			string text2 = default;
			RichTextTag richTextTag = default;
			string text3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					text2 = text2.Replace(((RichTextTag)(richTextTag)).TagText, ((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke<Evt_GetNumeric, string>((new Evt_GetNumeric
					{
						clientScene = clientScene,
						Numeric = ((RichTextTag)(richTextTag)).Parameter
					})));
					goto IL_003f;
				case 8:
					text3 = text.Substring(num2, text.Length - num2);
					if (RichTextTag.StringStartsWithTag((string)(text3)))
					{
						num = 1;
						break;
					}
					goto IL_0254;
				case 10:
					num2 += ((RichTextTag)(richTextTag)).Length - (1);
					goto IL_0254;
				case 9:
					num = ((((RichTextTag)(richTextTag)).TagType == "numeric") ? 0 : 4);
					break;
				case 2:
					if (num2 < text.Length)
					{
						num = 8;
						break;
					}
					return text2;
				case 6:
					text2 = text2.Replace(((RichTextTag)(richTextTag)).TagText, ((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke<Evt_GetContextStr, string>((new Evt_GetContextStr
					{
						clientScene = clientScene,
						key = ((RichTextTag)(richTextTag)).Parameter
					})));
					goto IL_003f;
				case 3:
					text2 = text2.Replace(((RichTextTag)(richTextTag)).TagText, ((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke<Evt_GetPlayerName, string>((new Evt_GetPlayerName
					{
						clientScene = clientScene
					})));
					goto IL_003f;
				case 4:
					if (((RichTextTag)(richTextTag)).TagType == "ctxstr")
					{
						num = 6;
						break;
					}
					goto IL_003f;
				case 1:
					richTextTag = RichTextTag.ParseNext((string)(text3));
					num = ((((RichTextTag)(richTextTag)).TagType == "pn") ? 3 : 9);
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00fc;
				default:
					{
						text2 = text;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00fc;
					}
					IL_00fc:
					num = 2;
					break;
					IL_0254:
					num = 7;
					break;
					IL_003f:
					num = 10;
					break;
				}
			}
		}

		public static string RemoveTagsFromString(string text, string tagType)
		{
			int num2 = default;
			string text3 = default;
			string text2 = default;
			RichTextTag richTextTag = default;
						goto __obf_state_20_default;
			__obf_state_20_5:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_013e;
			__obf_state_20_4:
				if (num2 < text.Length)
				{
					goto __obf_state_20_3;
				}
				return text3;
			__obf_state_20_3:
				text2 = text.Substring(num2, text.Length - num2);
				if (RichTextTag.StringStartsWithTag((string)(text2)))
				{
					goto __obf_state_20_1;
				}
				goto IL_008d;
			__obf_state_20_0:
				text3 = text3.Replace(((RichTextTag)(richTextTag)).TagText, string.Empty);
				goto IL_0099;
			__obf_state_20_default:
				text3 = text;
				num2 = 0;
				goto IL_013e;
			__obf_state_20_1:
				richTextTag = RichTextTag.ParseNext((string)(text2));
				if (((RichTextTag)(richTextTag)).TagType == tagType)
				{
					goto __obf_state_20_0;
				}
				goto IL_0099;
			__obf_state_20_2:
				{
					num2 += ExprUtility.Subtract((((RichTextTag)(richTextTag)).Length), (1));
					goto IL_008d;
				}
			IL_0099:
				goto __obf_state_20_2;
			IL_013e:
				goto __obf_state_20_4;
			IL_008d:
				goto __obf_state_20_5;


		}

		public override string ToString()
		{
			return ((RichTextTag)(this)).TagText;
		}
	}
}
