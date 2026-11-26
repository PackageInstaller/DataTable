using System.Collections.Generic;
using System.Text;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class MonoDebugMemory : MonoBehaviour
{
	public Triggers Triggers;

	public string LogPath = "";

	public Vector3 CachedPosition;

	public Quaternion CachedRotation;

	private void Update()
	{
		if (Triggers.Cache)
		{
			Triggers.Cache = false;
			DoCache();
		}
		if (Triggers.ResetToCache)
		{
			Triggers.ResetToCache = false;
			DoReset();
		}
	}

	private void DoCache()
	{
		Transform transform = Camera.main.transform;
		CachedPosition = transform.position;
		CachedRotation = transform.rotation;
	}

	private void DoReset()
	{
		Transform transform = Camera.main.transform;
		transform.position = CachedPosition;
		transform.rotation = CachedRotation;
	}

	private string GetStr(AssetHandle handle)
	{
		if (handle == null || handle.GetAssetInfo() == null)
		{
			return "null";
		}
		return "";
	}

	private void LogList<T>(List<T> old, List<T> cur)
	{
		bool flag = typeof(T) == typeof(AssetHandle);
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (T item in old)
		{
			if (!cur.Contains(item))
			{
				if (flag)
				{
					stringBuilder.AppendLine(GetStr((AssetHandle)(object)item));
				}
				else
				{
					T val = item;
					stringBuilder.Append(val?.ToString() + ", ");
				}
				num++;
			}
		}
		stringBuilder.Clear();
		int num2 = 0;
		foreach (T item2 in cur)
		{
			if (!old.Contains(item2))
			{
				if (flag)
				{
					stringBuilder.AppendLine(GetStr((AssetHandle)(object)item2));
				}
				else
				{
					T val = item2;
					stringBuilder.Append(val?.ToString() + ", ");
				}
				num2++;
			}
		}
	}
}
