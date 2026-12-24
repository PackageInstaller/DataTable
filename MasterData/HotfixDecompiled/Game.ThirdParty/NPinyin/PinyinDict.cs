namespace NPinyin
{
	public class PinyinDict
	{
		private static Dictionary<int, string> pinyinData;

		private static Dictionary<string, string> phoneticSymbol;

		public static Dictionary<int, string> PinyinData
		{
			get
			{
				if (pinyinData == null)
				{
					pinyinData = GetPinyinDict();
				}
				return pinyinData;
			}
		}

		public static string[] InitialData => new string[21]
		{
			"b", "p", "m", "f", "d", "t", "n", "l", "g", "k",
			"h", "j", "q", "x", "r", "zh", "ch", "sh", "z", "c",
			"s"
		};

		public static string[] FinalData => new string[23]
		{
			"ang", "eng", "ing", "ong", "an", "en", "in", "un", "er", "ai",
			"ei", "ui", "ao", "ou", "iu", "ie", "ve", "a", "o", "e",
			"i", "u", "v"
		};

		public static Dictionary<string, string> PhoneticSymbol
		{
			get
			{
				if (phoneticSymbol == null)
				{
					phoneticSymbol = new Dictionary<string, string>();
					phoneticSymbol["ā"] = "a1";
					phoneticSymbol["á"] = "a2";
					phoneticSymbol["ǎ"] = "a3";
					phoneticSymbol["à"] = "a4";
					phoneticSymbol["ē"] = "e1";
					phoneticSymbol["é"] = "e2";
					phoneticSymbol["ě"] = "e3";
					phoneticSymbol["è"] = "e4";
					phoneticSymbol["ō"] = "o1";
					phoneticSymbol["ó"] = "o2";
					phoneticSymbol["ǒ"] = "o3";
					phoneticSymbol["ò"] = "o4";
					phoneticSymbol["ī"] = "i1";
					phoneticSymbol["í"] = "i2";
					phoneticSymbol["ǐ"] = "i3";
					phoneticSymbol["ì"] = "i4";
					phoneticSymbol["ū"] = "u1";
					phoneticSymbol["ú"] = "u2";
					phoneticSymbol["ǔ"] = "u3";
					phoneticSymbol["ù"] = "u4";
					phoneticSymbol["ü"] = "v0";
					phoneticSymbol["ǘ"] = "v2";
					phoneticSymbol["ǚ"] = "v3";
					phoneticSymbol["ǜ"] = "v4";
					phoneticSymbol["ń"] = "n2";
					phoneticSymbol["ň"] = "n3";
					phoneticSymbol["\ue7c7"] = "m2";
				}
				return phoneticSymbol;
			}
		}

		private static Dictionary<int, string> GetPinyinDict()
		{
			return new Dictionary<int, string>();
		}
	}
}
