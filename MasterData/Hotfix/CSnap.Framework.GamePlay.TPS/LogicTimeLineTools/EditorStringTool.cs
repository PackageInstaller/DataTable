namespace LogicTimeLineTools;

public static class EditorStringTool
{
	public static string RemoveHead(this string str, string removeStr)
	{
		if (str.StartsWith(removeStr))
		{
			return str.Remove(0, removeStr.Length);
		}
		return str;
	}

	public static string RemoveEnd(this string str, string removeStr)
	{
		if (str.EndsWith(removeStr))
		{
			int length = str.Length;
			return str.Remove(length - removeStr.Length, removeStr.Length);
		}
		return str;
	}

	public static string GetFileNameByPath(this string str, bool hasExtendName = true)
	{
		int num = str.LastIndexOf("/");
		_ = 0;
		str = str.Remove(0, num + 1);
		if (hasExtendName)
		{
			return str;
		}
		int num2 = str.LastIndexOf(".");
		if (num2 < 0)
		{
			return str;
		}
		str = str.Substring(0, num2);
		return str;
	}

	public static string AssetPathToResPath(this string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return "";
		}
		return path.RemoveHead("Assets/Resources/");
	}
}
