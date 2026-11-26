using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers.I18NManager;
using UnityEngine;

namespace Lens.Framework.UI;

public class LTextAssetNoUnload<T> where T : Object
{
	private readonly string pathBase = string.Empty;

	private Dictionary<string, AssetOperation> operations;

	private string curLanguage;

	public LTextAssetNoUnload(string path)
	{
		pathBase = path;
		operations = new Dictionary<string, AssetOperation>();
	}

	public T GetAsset(string name, string language = null)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		if (language == null)
		{
			language = I18NManager.CurLanguageTag;
		}
		if (curLanguage != language)
		{
			foreach (KeyValuePair<string, AssetOperation> operation in operations)
			{
				if (operation.Value.IsValid)
				{
					operation.Value.Dispose();
				}
			}
			operations.Clear();
			curLanguage = language;
		}
		if (operations.TryGetValue(name, out var value))
		{
			return value.GetAsset<T>();
		}
		string address = string.Format(pathBase, name);
		value = AssetManager.Instance.LoadAssetSync<T>(address, EAssetOperationModule.UI);
		if (value.Success)
		{
			operations.set_Item(name, value);
			return value.GetAsset<T>();
		}
		value.Dispose();
		return null;
	}
}
