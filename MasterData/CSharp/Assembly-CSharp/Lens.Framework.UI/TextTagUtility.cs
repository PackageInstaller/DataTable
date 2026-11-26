namespace Lens.Framework.UI;

public static class TextTagUtility
{
	public static bool AllCustomTagValid(string sourceString, string tagName, ref int validTagCnt, bool withParams = true)
	{
		int num = 0;
		int num2 = 0;
		validTagCnt = 0;
		string text = "";
		if (withParams)
		{
			text = "=";
		}
		if (string.IsNullOrEmpty(tagName))
		{
			return true;
		}
		for (int i = 0; i < sourceString.Length; i++)
		{
			char c = sourceString.get_Chars(i);
			int startIndex = 0;
			if (c != '<')
			{
				continue;
			}
			if (IsTagName(sourceString, "<" + tagName + text, i, ref startIndex))
			{
				int closeIndex = 0;
				if (HrefStartTagVaild(sourceString, startIndex, ref closeIndex))
				{
					num++;
					i = closeIndex;
				}
			}
			else if (IsTagName(sourceString, "</" + tagName + ">", i, ref startIndex))
			{
				num2++;
			}
		}
		int num3;
		if (num == num2)
		{
			num3 = ((num > 0) ? 1 : 0);
			if (num3 != 0)
			{
				validTagCnt = num2;
			}
		}
		else
		{
			num3 = 0;
		}
		return (byte)num3 != 0;
	}

	public static bool IsTagName(string text, string tag, int index, ref int startIndex)
	{
		if (text.Length < index + tag.Length)
		{
			return false;
		}
		for (int i = 0; i < tag.Length; i++)
		{
			if (char.ToLower(text.get_Chars(index + i)) != tag.get_Chars(i))
			{
				return false;
			}
		}
		startIndex = index + tag.Length;
		return true;
	}

	public static bool CloseOfHrefStartTag(string text, int index, ref int closeIndex, ref string param)
	{
		for (int i = index; i < text.Length; i++)
		{
			if (text.get_Chars(i) == '>')
			{
				closeIndex = i;
				param = text.Substring(index, closeIndex - index);
				return true;
			}
		}
		return false;
	}

	public static bool HrefStartTagVaild(string text, int index, ref int closeIndex)
	{
		for (int i = index; i < text.Length; i++)
		{
			if (text.get_Chars(i) == '>')
			{
				closeIndex = i;
				return true;
			}
		}
		return false;
	}

	public static bool CloseOfMjsdkStartTag(string text, int index, ref int closeIndex, ref int sceneId)
	{
		sceneId = 0;
		for (int i = index; i < text.Length; i++)
		{
			if (text.get_Chars(i) == '>')
			{
				closeIndex = i;
				string text2 = text.Substring(index, closeIndex - index);
				int num = text2.IndexOf('=');
				if (num >= 0 && num + 1 < text2.Length)
				{
					int.TryParse(text2.Substring(num + 1).Trim(), out sceneId);
				}
				return true;
			}
		}
		return false;
	}
}
