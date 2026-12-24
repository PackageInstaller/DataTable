namespace RedBlueGames.Tools.TextTyper
{
	public sealed class TextTagParser
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct CustomTags
		{
			public const string Delay = "delay";

			public const string Anim = "anim";

			public const string Animation = "animation";

			public const string PlayerName = "pn";

			public const string Numeric = "numeric";

			public const string ContextStr = "ctxstr";
		}

		public class TextSymbol
		{
			public char Character { get; private set; }

			public RichTextTag Tag { get; private set; }

			public int Length => ((TextTagParser.TextSymbol)(this)).Text.Length;

			public string Text
			{
				get
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							return ((RichTextTag)(((TextTagParser.TextSymbol)(this)).Tag)).TagText;
						case 2:
							return ((TextTagParser.TextSymbol)(this)).Character.ToString();
						}
						num = ((!((TextTagParser.TextSymbol)(this)).IsTag) ? 2 : 1);
					}
				}
			}

			public bool IsTag => ((TextTagParser.TextSymbol)(this)).Tag != null;

			public bool IsReplacedWithSprite
			{
				get
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							return ((RichTextTag)(((TextTagParser.TextSymbol)(this)).Tag)).TagType == "sprite";
						case 1:
							return (byte)(0) != 0;
						}
						num = (((TextTagParser.TextSymbol)(this)).IsTag ? 0 : 1);
					}
				}
			}

			public TextSymbol(string character)
			{
				((TextTagParser.TextSymbol)(this)).Character = (char)((character[0]));
			}

			public TextSymbol(RichTextTag tag)
			{
				((TextTagParser.TextSymbol)(this)).Tag = (RichTextTag)(tag);
			}

			public float GetFloatParameter(float defaultValue = 0f)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
					{
						if (!float.TryParse(((RichTextTag)(((TextTagParser.TextSymbol)(this)).Tag)).Parameter, out var result))
						{
							num = 1;
							break;
						}
						return result;
					}
					case 0:
						UnityEngine.Debug.LogWarning(("Attempted to retrieve parameter from symbol that is not a tag."));
						return defaultValue;
					case 1:
						UnityEngine.Debug.LogWarning(($"Found Invalid parameter format in tag [{((TextTagParser.TextSymbol)(this)).Tag}]. Parameter [{((RichTextTag)(((TextTagParser.TextSymbol)(this)).Tag)).Parameter}] does not parse to a float."));
						return defaultValue;
					default:
						num = (((TextTagParser.TextSymbol)(this)).IsTag ? 3 : 0);
						break;
					}
				}
			}
		}

		private static readonly string[] UnityTags;

		private static readonly string[] CustomTagTypes;

		private static readonly string[] CallbackTagsTypes;

		public static List<TextSymbol> CreateSymbolListFromText(string text)
		{
			int num = 3;
			int num2 = default;
			List<TextSymbol> list = default;
			TextSymbol textSymbol = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 < text.Length)
					{
						num = 0;
						break;
					}
					return list;
				case 2:
					textSymbol = new TextSymbol(text2.Substring(0, 1));
					goto IL_0088;
				default:
					list = new List<TextSymbol>();
					num2 = 0;
					goto IL_00ac;
				case 1:
					num2 += ((TextTagParser.TextSymbol)(textSymbol)).Length;
					list.Add(textSymbol);
					goto IL_00ac;
				case 0:
					textSymbol = null;
					text2 = text.Substring(num2, ExprUtility.Subtract((text.Length), (num2)));
					num = (RichTextTag.StringStartsWithTag((string)(text2)) ? 4 : 2);
					break;
				case 4:
					{
						textSymbol = new TextSymbol(RichTextTag.ParseNext((string)(text2)));
						goto IL_0088;
					}
					IL_0088:
					num = 1;
					break;
					IL_00ac:
					num = 5;
					break;
				}
			}
		}

		public static string RemoveAllTags(string textWithTags)
		{
			return TextTagParser.RemoveCustomTags((string)(TextTagParser.RemoveUnityTags((string)(textWithTags))));
		}

		public static string RemoveCustomTags(string textWithTags)
		{
			return TextTagParser.RemoveTags((string)(textWithTags), (CustomTagTypes));
		}

		public static string ReplaceContextWithCustomTags(string textWithTags, ET.Scene clientScene)
		{
			int num = 1;
			int num2 = default;
			string[] callbackTagsTypes = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < callbackTagsTypes.Length)
					{
						num = 0;
						continue;
					}
					return text2;
				default:
					text2 = textWithTags;
					callbackTagsTypes = CallbackTagsTypes;
					num2 = 0;
					break;
				case 0:
				{
					string text = callbackTagsTypes[num2];
					text2 = RichTextTag.ReplaceTagsFromString((string)(text2), (string)(text), (ET.Scene)(clientScene));
					num2 += 1;
					break;
				}
				}
				num = 2;
			}
		}

		public static string RemoveUnityTags(string textWithTags)
		{
			return TextTagParser.RemoveTags((string)(textWithTags), (UnityTags));
		}

		private static string RemoveTags(string textWithTags, params string[] tags)
		{
			string[] array = default;
			int num2 = default;
			string text = default;
						goto __obf_state_21_default;
			__obf_state_21_1:
				{
					string text2 = array[num2];
					text = RichTextTag.RemoveTagsFromString((string)(text), (string)(text2));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0058;
				}
			__obf_state_21_default:
				text = textWithTags;
				array = tags;
				num2 = 0;
				goto IL_0058;
			__obf_state_21_2:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_21_1;
					}
					return text;
				}
			IL_0058:
				goto __obf_state_21_2;


		}

		static TextTagParser()
		{
			string[] array = new string[33];
			array[0] = "b";
			array[1] = "i";
			array[2] = "s";
			array[3] = "u";
			array[4] = "br";
			array[5] = "nobr";
			array[6] = "size";
			array[7] = "color";
			array[8] = "style";
			array[9] = "width";
			array[10] = "align";
			array[11] = "alpha";
			array[12] = "cspace";
			array[13] = "font";
			array[14] = "indent";
			array[0x7FE0CA88 ^ 2145438343] = "line-height";
			array[16] = "line-indent";
			array[17] = "link";
			array[18] = "lowercase";
			array[ExprUtility.Add((-603827156), (603827175))] = "uppercase";
			array[20] = "smallcaps";
			array[21] = "margin";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "mark";
			array[23] = "mspace";
			array[24] = "noparse";
			array[25] = "page";
			array[ExprUtility.Add((2138361805), (-2138361779))] = "pos";
			array[ExprUtility.Xor((1715253908), (1715253903))] = "space";
			array[28] = "sprite";
			array[29] = "sup";
			array[ExprUtility.Xor((597055633), (597055631))] = "sub";
			array[31] = "voffset";
			array[32] = "gradient";
			UnityTags = array;
			string[] array2 = new string[3];
			array2[ExprUtility.Multiply((-1691519837), (0))] = "delay";
			array2[1] = "anim";
			array2[2] = "animation";
			CustomTagTypes = array2;
			string[] array3 = new string[3];
			array3[0] = "pn";
			array3[1] = "numeric";
			array3[2] = "ctxstr";
			CallbackTagsTypes = array3;
		}
	}
}
