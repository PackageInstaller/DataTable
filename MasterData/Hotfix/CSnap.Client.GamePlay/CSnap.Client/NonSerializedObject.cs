using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct NonSerializedObject<T> : ISerializationCallbackReceiver where T : UnityEngine.Object
{
	[NonSerialized]
	private T _data;

	[HideInInspector]
	public string path;

	[HideInInspector]
	public T data
	{
		get
		{
			if (_data == null)
			{
				_data = AssetBundleManager.LoadAssetSync(path, typeof(T)).GetAssetObject<T>();
			}
			return _data;
		}
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
