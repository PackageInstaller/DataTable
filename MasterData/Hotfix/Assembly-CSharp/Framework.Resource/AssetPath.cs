using System;
using Framework.Helper;
using UnityEngine;

namespace Framework.Resource;

[Serializable]
public class AssetPath
{
	[SerializeField]
	private string _path = string.Empty;

	[SerializeField]
	private string _guid = string.Empty;

	public string Path
	{
		get
		{
			return _path;
		}
		set
		{
			_path = value;
		}
	}

	public string GUID
	{
		get
		{
			return _guid;
		}
		set
		{
			_guid = value;
		}
	}

	public T Get<T>() where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(_path))
		{
			return null;
		}
		return Singleton<AssetsManager>.Get().Load<T>(_path);
	}

	public static implicit operator string(AssetPath path)
	{
		if (path != null && !path.Path.IsNullOrEmpty())
		{
			return path.Path;
		}
		return string.Empty;
	}
}
