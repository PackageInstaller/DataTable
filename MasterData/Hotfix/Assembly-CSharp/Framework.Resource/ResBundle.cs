using System;
using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;

namespace Framework.Resource;

[Serializable]
public class ResBundle : IResAssembly, IComparable
{
	public string name;

	public string path;

	public string hash;

	public uint crc;

	public string[] deps;

	public long length;

	public bool inPackage;

	protected List<ResBundle> _depBundles = new List<ResBundle>();

	private AssetBundle _bundle;

	private int _refCount;

	private Dictionary<string, WeakRefer<UnityEngine.Object>> _activeAssets = new Dictionary<string, WeakRefer<UnityEngine.Object>>();

	private List<string> _activeNames = new List<string>();

	public string FullPath { get; set; }

	public static bool Compare(ResBundle left, ResBundle right, bool checkInPackage)
	{
		bool flag = left.name == right.name && left.path == right.path && left.hash == right.hash && left.deps.Length == right.deps.Length && left.length == right.length;
		if (flag)
		{
			for (int i = 0; i < left.deps.Length; i++)
			{
				if (left.deps[i] != right.deps[i])
				{
					flag = false;
					break;
				}
			}
		}
		if (flag & checkInPackage)
		{
			flag = left.inPackage == right.inPackage;
		}
		return flag;
	}

	public int CompareTo(object obj)
	{
		ResBundle resBundle = obj as ResBundle;
		return string.Compare(name, resBundle.name, StringComparison.Ordinal);
	}

	public void AddDependency(ResBundle bundle)
	{
		_depBundles.Add(bundle);
	}

	public void DisposeAll(bool unloadAllLoadedObjects)
	{
		if (_bundle != null)
		{
			_bundle.Unload(unloadAllLoadedObjects);
			_bundle = null;
		}
		_depBundles.Clear();
		_activeNames.Clear();
		_activeAssets.Clear();
		_refCount = 0;
	}

	public void UnloadByAssetName(string assetName)
	{
		if (_activeAssets.Remove(assetName))
		{
			_activeNames.Remove(assetName);
			Unload(unloadAllLoadedObjects: true, includeDeps: true);
		}
	}

	public void CheckUnload()
	{
		for (int num = _activeNames.Count - 1; num >= 0; num--)
		{
			string key = _activeNames.get_Item(num);
			if (_activeAssets.TryGetValue(key, out var value))
			{
				UnityEngine.Object obj = null;
				if (value != null)
				{
					obj = value.Get();
				}
				if (obj == null)
				{
					_activeNames.RemoveAt(num);
					_activeAssets.Remove(key);
					Unload(unloadAllLoadedObjects: false, includeDeps: true);
				}
			}
		}
	}

	public T LoadAsset<T>(string assetName) where T : UnityEngine.Object
	{
		T val = null;
		if (!assetName.IsNullOrEmpty())
		{
			if (_activeAssets.TryGetValue(assetName, out var value))
			{
				UnityEngine.Object obj = value.Get();
				if (obj != null)
				{
					val = obj as T;
				}
				if (val == null)
				{
					_activeAssets.Remove(assetName);
					_activeNames.Remove(assetName);
					Unload(unloadAllLoadedObjects: false, includeDeps: true);
				}
			}
			if (val == null)
			{
				Load(includeDeps: true);
				string assetPath = GetAssetPath(assetName);
				if (!string.IsNullOrEmpty(assetPath))
				{
					val = _bundle.LoadAsset<T>(assetPath);
				}
				if (val != null)
				{
					_activeAssets.Add(assetName, new WeakRefer<UnityEngine.Object>(val));
					_activeNames.Add(assetName);
				}
				else
				{
					Unload(unloadAllLoadedObjects: false, includeDeps: true);
				}
			}
		}
		return val;
	}

	public UnityEngine.Object LoadAsset(string assetName, Type type)
	{
		UnityEngine.Object obj = null;
		if (!assetName.IsNullOrEmpty())
		{
			if (_activeAssets.TryGetValue(assetName, out var value))
			{
				UnityEngine.Object obj2 = value.Get();
				if (obj2 != null)
				{
					obj = obj2;
				}
				if (obj == null)
				{
					_activeAssets.Remove(assetName);
					_activeNames.Remove(assetName);
					Unload(unloadAllLoadedObjects: false, includeDeps: true);
				}
			}
			if (obj == null)
			{
				Load(includeDeps: true);
				string assetPath = GetAssetPath(assetName);
				if (!string.IsNullOrEmpty(assetPath))
				{
					obj = _bundle.LoadAsset(assetPath, type);
				}
				if (obj != null)
				{
					_activeAssets.Add(assetName, new WeakRefer<UnityEngine.Object>(obj));
					_activeNames.Add(assetName);
				}
				else
				{
					Unload(unloadAllLoadedObjects: false, includeDeps: true);
				}
			}
		}
		return obj;
	}

	public void Load(bool includeDeps)
	{
		if (includeDeps)
		{
			for (int i = 0; i < _depBundles.Count; i++)
			{
				_depBundles.get_Item(i).Load(includeDeps: false);
			}
		}
		if (_refCount++ == 0)
		{
			_bundle = AssetBundle.LoadFromFile(FullPath, 0u, 0uL);
		}
	}

	public void Unload(bool unloadAllLoadedObjects, bool includeDeps)
	{
		if (includeDeps)
		{
			for (int i = 0; i < _depBundles.Count; i++)
			{
				_depBundles.get_Item(i).Unload(unloadAllLoadedObjects, includeDeps: false);
			}
		}
		if (--_refCount == 0)
		{
			_bundle.Unload(unloadAllLoadedObjects);
			_bundle = null;
		}
	}

	public string GetFirstScenePath()
	{
		if (_bundle != null)
		{
			string[] allScenePaths = _bundle.GetAllScenePaths();
			if (allScenePaths.Length == 0)
			{
				return null;
			}
			return allScenePaths[0];
		}
		return null;
	}

	public string GetAssetPath(string assetName)
	{
		string value = assetName.ToLower();
		string text = string.Empty;
		if (_bundle != null)
		{
			string[] allAssetNames = _bundle.GetAllAssetNames();
			foreach (string text2 in allAssetNames)
			{
				if (text2.Contains(value) && (text == string.Empty || text2.Length < text.Length))
				{
					text = text2;
				}
			}
		}
		return text;
	}
}
