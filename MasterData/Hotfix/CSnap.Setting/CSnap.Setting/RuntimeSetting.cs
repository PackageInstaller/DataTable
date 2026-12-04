using System;
using System.IO;
using System.Text;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Setting;

public class RuntimeSetting<T> : ScriptableObject where T : ScriptableObject
{
	private static T _inst;

	public virtual string displayName => typeof(T).Name;

	public static T inst
	{
		get
		{
			if (_inst == null)
			{
				Type typeFromHandle = typeof(T);
				string text = SettingUtil.PathCombineWithEx(SettingConst.RUNTIME_SETTINGS_PATH, ".asset", typeFromHandle.Name);
				string outerPath = VFileSystem.Instance.GetOuterPath(typeFromHandle.Name + ".json");
				if (File.Exists(outerPath))
				{
					string json = AssetBundleManager.ReadAllText(outerPath, Encoding.UTF8);
					_inst = ScriptableObject.CreateInstance<T>();
					JsonUtility.FromJsonOverwrite(json, _inst);
				}
				else
				{
					_inst = AssetBundleManager.LoadAssetSync(text, typeFromHandle).GetAssetObject<T>();
				}
				if (_inst == null)
				{
					throw new Exception($"load {typeFromHandle.Name} error, path {text}");
				}
			}
			return _inst;
		}
	}

	public void Save()
	{
	}
}
