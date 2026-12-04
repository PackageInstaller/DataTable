using System;
using System.Collections.Generic;
using System.IO;

namespace IQIGame.Onigao.GamePlay;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class UIEffectSelectorAttribute : CustomSelectorAttribute
{
	public override List<string> GetStringValues()
	{
		List<string> list = new List<string>();
		string[] files = Directory.GetFiles("Assets/Res/03_Prefabs/Effect/UI_Effect/", "*.prefab");
		foreach (string path in files)
		{
			list.Add(Path.GetFileNameWithoutExtension(path));
		}
		list.Sort((string x, string y) => string.Compare(x, y, StringComparison.Ordinal));
		return list;
	}
}
