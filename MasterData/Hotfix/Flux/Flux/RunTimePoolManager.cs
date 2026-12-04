using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class RunTimePoolManager : MonoSingleton<RunTimePoolManager>
{
	public Dictionary<string, RunTimePool> ResPool = new Dictionary<string, RunTimePool>();

	public Dictionary<string, GameObject> IdObjDic = new Dictionary<string, GameObject>();

	public Dictionary<string, Object> IDTypePool = new Dictionary<string, Object>();

	public Transform HitEffectParent;

	public Dictionary<string, TypeLoopPool<GameObject>> LoopPoolDic = new Dictionary<string, TypeLoopPool<GameObject>>();

	public override void Init()
	{
		base.Init();
		HitEffectParent = new GameObject("HitEffectParent").transform;
	}

	public GameObject LoadResPoolObj(string resPath, float AutoRecycel = 0f)
	{
		if (!ResPool.ContainsKey(resPath))
		{
			if (Resources.Load(resPath) as GameObject == null)
			{
				Resources.Load("SkillEffet/Using/Sword_1");
			}
			GameObject gameObject = new GameObject(resPath);
			gameObject.transform.SetParent(transform);
			ResPool.Add(resPath, new RunTimePool(resPath, gameObject.transform));
		}
		GameObject obj = ResPool.get_Item(resPath).GetObj();
		if (AutoRecycel > 0f)
		{
			Timer value = MonoSingleton<TimerManager>.Instance.Register(AutoRecycel, () =>
			{
				ReCycle(resPath, obj);
			});
			ResPool.get_Item(resPath).TimerDic.Add(obj.GetHashCode(), value);
		}
		return obj;
	}

	public void ReCycle(string resPath, GameObject game)
	{
		if (ResPool.ContainsKey(resPath))
		{
			ResPool.get_Item(resPath).Recycle(game);
		}
	}

	public GameObject FindIDObj(string ID)
	{
		GameObject value = null;
		IdObjDic.TryGetValue(ID, out value);
		return value;
	}

	public GameObject FindOrCreatIDObj(string ID, string path = null)
	{
		GameObject gameObject;
		if (!IdObjDic.ContainsKey(ID))
		{
			gameObject = ((path != null) ? (Resources.Load(path) as GameObject) : new GameObject("Empty_" + ID));
			RegisterID(ID, gameObject);
		}
		else
		{
			gameObject = IdObjDic.get_Item(ID);
		}
		return gameObject;
	}

	public GameObject LoadAndRegister(string ID, string resPath)
	{
		GameObject gameObject = Resources.Load(resPath) as GameObject;
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		RegisterID(ID, gameObject2);
		return gameObject2;
	}

	public bool RegisterID(string ID, GameObject game)
	{
		if (IdObjDic.ContainsKey(ID))
		{
			return false;
		}
		IdObjDic.Add(ID, game);
		return true;
	}

	public void UnRegisterID(string ID)
	{
		IdObjDic.Remove(ID);
	}

	public void RegisterTypeIDPool<T>(string ID, string resPath) where T : Object
	{
		T resObject = ResFinder.GetResObject<T>(resPath);
		IDTypePool.Add(ID, resObject);
	}

	public T GetObjectByID<T>(string ID, string resPath) where T : Object
	{
		if (IDTypePool.ContainsKey(ID))
		{
			return IDTypePool.get_Item(ID) as T;
		}
		T resObject = ResFinder.GetResObject<T>(resPath);
		IDTypePool.Add(ID, resObject);
		return resObject;
	}

	public GameObject GetHitEffect(string ID)
	{
		if (string.IsNullOrEmpty(ID))
		{
			ID = "0";
		}
		if (!LoopPoolDic.ContainsKey(ID))
		{
			GameObject gameObject = Resources.Load<GameObject>(string.Format("{0}Hit_{1}", "HitEffect/", ID));
			if (gameObject == null)
			{
				gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject.name = "ErrorCube";
			}
			TypeLoopPool<GameObject> value = new TypeLoopPool<GameObject>(gameObject, 13);
			LoopPoolDic.Add(ID, value);
		}
		GameObject one = LoopPoolDic.get_Item(ID).GetOne();
		one.transform.SetParent(HitEffectParent, worldPositionStays: true);
		return one;
	}
}
