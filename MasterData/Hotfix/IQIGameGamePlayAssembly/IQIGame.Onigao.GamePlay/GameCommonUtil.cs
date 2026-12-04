using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class GameCommonUtil
{
	public static string GetGameObjectPath(MonoBehaviour obj)
	{
		if (obj == null)
		{
			return "null";
		}
		string text = "/" + obj.name;
		Transform parent = obj.transform.parent;
		while (parent != null)
		{
			text = "/" + parent.name + text;
			parent = parent.parent;
		}
		return text;
	}

	public static string GetGameObjectRootPath(string fullPath)
	{
		if (string.IsNullOrEmpty(fullPath))
		{
			return fullPath;
		}
		if (fullPath.get_Chars(0) == '/')
		{
			int num = fullPath.IndexOf('/', 1);
			if (num >= 0)
			{
				return fullPath.Substring(0, num);
			}
			return fullPath;
		}
		int num2 = fullPath.IndexOf('/');
		if (num2 >= 0)
		{
			return fullPath.Substring(0, num2);
		}
		return fullPath;
	}
}
