namespace NPinyin
{
	public static class PinyinSearchUtils
	{
		private static Dictionary<string, string> searchStrMap = new Dictionary<string, string>();

		private static Pinyin normal = new Pinyin(new PinyinOption
		{
			EnableInterval = false,
			Style = PinyinStyle.Normal
		});

		private static Pinyin firstLetter = new Pinyin(new PinyinOption
		{
			EnableInterval = false,
			Style = PinyinStyle.FirstLetter
		});

		public static string GetSearchString(string text)
		{
			if (searchStrMap == null)
			{
				searchStrMap = new Dictionary<string, string>();
			}
			if (searchStrMap.TryGetValue(text, out var value))
			{
				return value;
			}
			lock (searchStrMap)
			{
				string text2 = normal.ConvertToPinyin(text);
				string text3 = firstLetter.ConvertToPinyin(text);
				string text4 = text.ToLower();
				if (text4 == text)
				{
					text4 = "";
				}
				return searchStrMap[text] = ((text == text2) ? text : (text + " " + text2 + " " + text3)) + text4;
			}
		}
	}
}
