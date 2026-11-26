using System;
using System.Text;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public static class UMAExtensions
{
	public static int WordCount(this string str)
	{
		return str.Split(new char[3] { ' ', '.', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
	}

	public static string ToTitleCase(this string str)
	{
		char[] separator = new char[1] { ' ' };
		string[] array = str.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Length > 2)
			{
				string value = text.Substring(0, 1).ToUpper();
				string value2 = text.Substring(1, text.Length - 1).ToLower();
				stringBuilder.Append(value);
				stringBuilder.Append(value2);
			}
			else
			{
				stringBuilder.Append(text.ToUpper());
			}
		}
		return stringBuilder.ToString();
	}

	public static string[] SplitCamelCase(this string str)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < str.Length; i++)
		{
			char c = str.get_Chars(i);
			if (i > 0 && char.IsUpper(c))
			{
				stringBuilder.Append('|');
			}
			if (i == 0)
			{
				c = char.ToUpper(c);
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString().Split('|');
	}

	public static string MenuCamelCase(this string str)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < str.Length; i++)
		{
			char c = str.get_Chars(i);
			if (i > 0 && char.IsUpper(c))
			{
				stringBuilder.Append('/');
			}
			if (i == 0)
			{
				c = char.ToUpper(c);
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	public static string BreakupCamelCase(this string str)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < str.Length; i++)
		{
			char c = str.get_Chars(i);
			if (i > 0 && char.IsUpper(c))
			{
				stringBuilder.Append(' ');
			}
			if (i == 0)
			{
				c = char.ToUpper(c);
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}
}
