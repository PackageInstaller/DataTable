using System;
using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class TextAssetManager : Singleton<TextAssetManager>
{
	private Dictionary<long, object> m_dic = new Dictionary<long, object>(64);

	public static bool IsStored(int id)
	{
		return Singleton<TextAssetManager>.p_instance.m_dic.ContainsKey(id);
	}

	public static void Store(Dictionary<long, string> pathDic, Action onStoreOver)
	{
		if (pathDic.Count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		int count = pathDic.Count;
		foreach (KeyValuePair<long, string> VARIABLE in pathDic)
		{
			ExternalManager.LoadAssetByteSync(VARIABLE.Value, (byte[] bytes) =>
			{
				if (bytes != null)
				{
					object obj = BinaryUtility.Deserialize(bytes);
					if (obj != null)
					{
						Singleton<TextAssetManager>.p_instance.m_dic.Add(VARIABLE.Key, obj);
					}
				}
				int num = count;
				count = num - 1;
				if (count <= 0)
				{
					onStoreOver?.Invoke();
				}
			});
		}
	}

	public static object Get(long id, string path)
	{
		object value = null;
		if (Singleton<TextAssetManager>.p_instance.m_dic.TryGetValue(id, out value))
		{
			return value;
		}
		byte[] array = ExternalManager.LoadAssetByteSync(path);
		if (array != null)
		{
			object obj = BinaryUtility.Deserialize(array);
			Singleton<TextAssetManager>.p_instance.m_dic.Add(id, obj);
			return obj;
		}
		return null;
	}

	public override void Reset()
	{
		m_dic.Clear();
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
