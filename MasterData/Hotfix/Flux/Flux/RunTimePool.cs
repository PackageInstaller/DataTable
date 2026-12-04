using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class RunTimePool
{
	public Dictionary<int, Timer> TimerDic = new Dictionary<int, Timer>();

	public string ResPath;

	private GameObject Prefab;

	private Transform PoolTransform;

	public List<GameObject> UsingObj = new List<GameObject>();

	public List<GameObject> PoolObj = new List<GameObject>();

	public RunTimePool(string path, Transform poolTF)
	{
		ResPath = path;
		Prefab = Resources.Load(ResPath) as GameObject;
		_ = Prefab == null;
		PoolTransform = poolTF;
	}

	public GameObject GetObj()
	{
		if (Prefab == null)
		{
			return null;
		}
		GameObject gameObject = null;
		if (PoolObj.Count <= 0)
		{
			gameObject = Object.Instantiate(Prefab);
			UsingObj.Add(gameObject);
			return gameObject;
		}
		gameObject = PoolObj.get_Item(0);
		PoolObj.Remove(gameObject);
		UsingObj.Add(gameObject);
		return gameObject;
	}

	public void Recycle(GameObject obj)
	{
		PoolObj.Add(obj);
		UsingObj.Remove(obj);
		obj.transform.parent = PoolTransform;
		obj.SetActive(value: false);
		int hashCode = obj.GetHashCode();
		if (TimerDic.ContainsKey(hashCode))
		{
			MonoSingleton<TimerManager>.Instance.UnRegister(TimerDic.get_Item(hashCode));
			TimerDic.Remove(hashCode);
		}
	}
}
