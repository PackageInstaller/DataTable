using System.Text;

namespace CSnap.Setting;

public static class SettingUtil
{
	public static string PathCombine(string path, params string[] args)
	{
		if (string.IsNullOrEmpty(path) || args.Length == 0)
		{
			return null;
		}
		if (args.Length == 1)
		{
			if (path.get_Chars(path.Length - 1) != '/')
			{
				return $"{path}/{args[0]}";
			}
			return $"{path}{args[0]}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(path);
		foreach (string value in args)
		{
			if (stringBuilder.get_Chars(stringBuilder.Length - 1) != '/')
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	public static string PathCombineWithEx(string path, string suffix, params string[] args)
	{
		if (string.IsNullOrEmpty(path) || args.Length == 0)
		{
			return null;
		}
		if (args.Length == 1)
		{
			return $"{path}/{args[0]}{suffix}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(path);
		foreach (string value in args)
		{
			if (stringBuilder.get_Chars(stringBuilder.Length - 1) != '/')
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(value);
		}
		stringBuilder.Append(suffix);
		return stringBuilder.ToString();
	}
}
