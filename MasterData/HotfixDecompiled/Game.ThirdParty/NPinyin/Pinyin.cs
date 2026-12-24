namespace NPinyin
{
	public class Pinyin
	{
		public static Pinyin Inst = new Pinyin();

		private PinyinOption option;

		public PinyinOption Option
		{
			get
			{
				if (option == null)
				{
					option = new PinyinOption();
				}
				return option;
			}
			set
			{
				option = value;
			}
		}

		public Pinyin()
		{
		}

		public Pinyin(PinyinOption option)
		{
			Option = option;
		}

		public string ConvertToPinyin(string hans)
		{
			if (string.IsNullOrEmpty(hans))
			{
				return "";
			}
			int length = hans.Length;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < length; i++)
			{
				stringBuilder.Append(GetSinglePinyin(hans[i].ToString()));
			}
			return stringBuilder.ToString().Trim();
		}

		private string GetSinglePinyin(string word)
		{
			int key = StringToHex(word, Encoding.BigEndianUnicode);
			if (PinyinDict.PinyinData.ContainsKey(key))
			{
				string pinyin = PinyinDict.PinyinData[key].Split(',')[0];
				return FormatPinyin(pinyin, Option.Style) + (Option.EnableInterval ? " " : "");
			}
			return word;
		}

		private string FormatPinyin(string pinyin, PinyinStyle style)
		{
			switch (style)
			{
			case PinyinStyle.Normal:
				pinyin = GetNormalPinyin(pinyin);
				break;
			case PinyinStyle.Tone2:
				pinyin = GetTone2Pinyin(pinyin);
				break;
			case PinyinStyle.Tone3:
				pinyin = GetTone3Pinyin(pinyin);
				break;
			case PinyinStyle.Initial:
				pinyin = GetInitialPinyin(pinyin);
				break;
			case PinyinStyle.FirstLetter:
				pinyin = GetFirstLetterPinyin(pinyin);
				break;
			}
			return pinyin;
		}

		private string GetNormalPinyin(string pinyin)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < pinyin.Length; i++)
			{
				char c = pinyin[i];
				if (PinyinDict.PhoneticSymbol.ContainsKey(c.ToString()))
				{
					stringBuilder.Append(PinyinDict.PhoneticSymbol[c.ToString()].Remove(1));
				}
				else
				{
					stringBuilder.Append(c.ToString());
				}
			}
			return stringBuilder.ToString();
		}

		private string GetTone2Pinyin(string pinyin)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = "";
			for (int i = 0; i < pinyin.Length; i++)
			{
				char c = pinyin[i];
				if (PinyinDict.PhoneticSymbol.ContainsKey(c.ToString()))
				{
					string text = PinyinDict.PhoneticSymbol[c.ToString()];
					stringBuilder.Append(text.Remove(1));
					value = text.Substring(1);
				}
				else
				{
					stringBuilder.Append(c.ToString());
				}
			}
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}

		private string GetTone3Pinyin(string pinyin)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < pinyin.Length; i++)
			{
				char c = pinyin[i];
				if (PinyinDict.PhoneticSymbol.ContainsKey(c.ToString()))
				{
					stringBuilder.Append(PinyinDict.PhoneticSymbol[c.ToString()]);
				}
				else
				{
					stringBuilder.Append(c.ToString());
				}
			}
			return stringBuilder.ToString();
		}

		private string GetInitialPinyin(string pinyin)
		{
			string[] initialData = PinyinDict.InitialData;
			foreach (string text in initialData)
			{
				if (pinyin.Contains(text))
				{
					return text;
				}
			}
			return "";
		}

		private string GetFirstLetterPinyin(string pinyin)
		{
			if (string.IsNullOrEmpty(pinyin))
			{
				return "";
			}
			string text = pinyin[0].ToString();
			if (PinyinDict.PhoneticSymbol.ContainsKey(text))
			{
				return PinyinDict.PhoneticSymbol[text].Remove(1);
			}
			return text;
		}

		private int StringToHex(string str, Encoding encode)
		{
			byte[] bytes = encode.GetBytes(str);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < bytes.Length; i++)
			{
				string text = Convert.ToString(bytes[i], 16);
				stringBuilder.Append((text.Length == 2) ? text : ("0" + text));
			}
			return Convert.ToInt32(stringBuilder.ToString(), 16);
		}
	}
}
