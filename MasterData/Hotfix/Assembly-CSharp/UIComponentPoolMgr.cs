using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;

public class UIComponentPoolMgr : MonoBehaviour
{
	private static readonly string _POOL_NAME = "UI_POOL";

	private static readonly string _FOLDER_COMPONENT = "Prefab/UI/";

	public static readonly Dictionary<string, ComponentPoolParameter> PrefabPoolParameters = new Dictionary<string, ComponentPoolParameter>
	{
		{
			Name_UIComponent.UIComponent_hPBar,
			new ComponentPoolParameter(-1, 5)
		},
		{
			Name_UIComponent.UIComponent_elementBar,
			new ComponentPoolParameter(-1, 5)
		},
		{
			Name_UIComponent.UIComponent_enemyPointer,
			new ComponentPoolParameter(-1, 5)
		},
		{
			Name_UIComponent.UIComponent_damageText,
			new ComponentPoolParameter(-1, 30)
		},
		{
			Name_UIComponent.UIComponent_stepSlot,
			new ComponentPoolParameter(-1, 8)
		},
		{
			Name_UIComponent.UIComponent_emoji,
			new ComponentPoolParameter(-1, 140)
		},
		{
			Name_UIComponent.UIComponent_mail,
			new ComponentPoolParameter(-1, 10)
		},
		{
			Name_UIComponent.UIComponent_levelUp,
			new ComponentPoolParameter(-1, 5)
		},
		{
			Name_UIComponent.UIComponent_taskDelegate__waitPost,
			new ComponentPoolParameter(-1, 6)
		},
		{
			Name_UIComponent.UIComponent_taskDelegate__waitAccept,
			new ComponentPoolParameter(-1, 6)
		},
		{
			Name_UIComponent.UIComponent_taskDelegate__posted,
			new ComponentPoolParameter(-1, 6)
		},
		{
			Name_UIComponent.UIComponent_taskDelegate__accepted,
			new ComponentPoolParameter(-1, 6)
		},
		{
			Name_UIComponent.UIComponent_packageItem,
			new ComponentPoolParameter(-1, 20)
		},
		{
			Name_UIComponent.UIComponent_playerName,
			new ComponentPoolParameter(-1, 1)
		},
		{
			Name_UIComponent.UIComponent_announce,
			new ComponentPoolParameter(-1, 1)
		},
		{
			Name_UIComponent.UIComponent_buddyIcon,
			new ComponentPoolParameter(-1, 5)
		}
	};

	private bool inited;

	private SpawnPool _spawnPool;

	public SpawnPool SpawnPool => _spawnPool;

	public void Init()
	{
		StartCoroutine(MonoSingleton<UIComponentPoolMgr>.Get()._init());
	}

	private IEnumerator _init()
	{
		if (inited)
		{
			yield break;
		}
		inited = true;
		_ = Time.realtimeSinceStartup;
		_spawnPool = PoolManager.Pools.Create(_POOL_NAME);
		_spawnPool.transform.parent = transform;
		_spawnPool.transform.localScale = Vector3.one;
		foreach (KeyValuePair<string, ComponentPoolParameter> prefabPoolParameter in PrefabPoolParameters)
		{
			initUIComponentPool(prefabPoolParameter.Key, prefabPoolParameter.Value);
			yield return null;
		}
	}

	public GameObject Alloc(string in_componentName, Transform mo_parent)
	{
		if (mo_parent == null)
		{
			return null;
		}
		if (_spawnPool == null || !_spawnPool.prefabs.ContainsKey(in_componentName))
		{
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(_FOLDER_COMPONENT + in_componentName);
			if (gameObject == null)
			{
				return null;
			}
			Vector3 one = Vector3.one;
			Vector3 localPosition = gameObject.transform.localPosition;
			Quaternion localRotation = gameObject.transform.localRotation;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, mo_parent);
			if (gameObject2 != null)
			{
				gameObject2.transform.localScale = one;
				gameObject2.transform.localRotation = localRotation;
				gameObject2.transform.localPosition = localPosition;
				return gameObject2;
			}
		}
		else
		{
			Transform transform = _spawnPool.prefabs[in_componentName];
			if (transform == null)
			{
				return null;
			}
			Transform transform2 = null;
			try
			{
				transform2 = _spawnPool.Spawn(transform);
			}
			catch (Exception)
			{
			}
			if (transform2 != null)
			{
				Vector3 one2 = Vector3.one;
				Vector3 localPosition2 = transform2.transform.localPosition;
				Quaternion localRotation2 = transform2.transform.localRotation;
				transform2.parent = mo_parent;
				transform2.localScale = one2;
				transform2.transform.localRotation = localRotation2;
				transform2.transform.localPosition = localPosition2;
				return transform2.gameObject;
			}
		}
		return null;
	}

	public void Free(GameObject in_componentObj, string in_name)
	{
		if (in_componentObj == null)
		{
			return;
		}
		if (_spawnPool != null && _spawnPool.prefabs.ContainsKey(in_name))
		{
			if (_spawnPool.IsSpawned(in_componentObj.transform))
			{
				Misc.SetLayer(in_componentObj.gameObject, gameObject.layer);
				in_componentObj.transform.parent = _spawnPool.transform;
				_spawnPool.Despawn(in_componentObj.transform);
			}
		}
		else
		{
			UnityEngine.Object.Destroy(in_componentObj);
		}
	}

	private void initUIComponentPool(string in_componentName, ComponentPoolParameter in_prefabParameter)
	{
		if (_spawnPool == null)
		{
			return;
		}
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(_FOLDER_COMPONENT + in_componentName);
		if (gameObject == null || _spawnPool.GetPrefab(gameObject.transform) != null || _spawnPool.prefabPools.ContainsKey(in_componentName))
		{
			return;
		}
		PrefabPool prefabPool = new PrefabPool(gameObject.transform);
		if (prefabPool != null)
		{
			prefabPool.preloadAmount = in_prefabParameter.PreloadNumbers;
			prefabPool.runDynamicScriptAttach = true;
			if (in_prefabParameter.MaxNumbers < 0)
			{
				prefabPool.limitInstances = false;
			}
			else
			{
				prefabPool.limitInstances = true;
				prefabPool.limitAmount = in_prefabParameter.MaxNumbers;
			}
			_spawnPool.CreatePrefabPool(prefabPool);
		}
	}
}
