using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class RoleEffectPool : HotBehaviour
{
	private Dictionary<string, Queue<GameObject>> _pool = new Dictionary<string, Queue<GameObject>>();

	private Vector3 flipScale = new Vector3(-1f, 1f, 1f);

	private Dictionary<string, GameObject> _effName2LoadObj = new Dictionary<string, GameObject>();

	private StringBuilder _sb;

	public static RoleEffectPool inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.roleEffectPool;
		}
	}

	public Dictionary<string, Queue<GameObject>> pool
	{
		[CompilerGenerated]
		get
		{
			return _pool;
		}
	}

	public static RoleEffectPool Show(Transform parent)
	{
		GameObject gameObject = new GameObject("RoleEffectPool");
		gameObject.transform.SetParent(parent);
		gameObject.transform.rotation = Quaternion.Euler(Vector3.zero);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		return gameObject.AddHotComponent<RoleEffectPool>();
	}

	public GameObject ShowEffect(FaceTo faceTo, string modelName, string effectName, Transform spineTs, float delayRecycle, bool attackerRight, EffectDefine.EffectType effectType)
	{
		GameObject gameObject = CreateEffFromPool(effectName, "Effect/RoleEffects/", spineTs, delayRecycle);
		UpdatePosAndAngle(gameObject, faceTo, attackerRight);
		return gameObject;
	}

	public void UpdatePosAndAngle(GameObject eff, FaceTo faceTo, bool attackerRight)
	{
		string name = eff.name;
		if (name == "Null Effect")
		{
			return;
		}
		if (EffectAnchorUtils.IsDependAttacker(name))
		{
			if (!attackerRight)
			{
				Vector3 localScale = new Vector3(eff.transform.localScale.x * -1f, 1f, 1f);
				eff.transform.localScale = localScale;
				RoleEffectUtils.FlipStretchedBillborad(eff, flip: true);
			}
			else
			{
				RoleEffectUtils.FlipStretchedBillborad(eff, flip: false);
			}
		}
		else
		{
			Transform parent = eff.transform.parent;
			if (EffectAnchorUtils.IsBoneAnchor(parent))
			{
				eff.transform.localScale = ((faceTo != FaceTo.Right) ? flipScale : Vector3.one);
			}
			else
			{
				eff.transform.localScale = Vector3.one;
			}
			if (faceTo == FaceTo.Left)
			{
				Vector3 localScale2 = new Vector3(eff.transform.localScale.x * -1f, 1f, 1f);
				eff.transform.localScale = localScale2;
				RoleEffectUtils.FlipStretchedBillborad(eff, flip: true);
			}
			else
			{
				RoleEffectUtils.FlipStretchedBillborad(eff, flip: false);
			}
		}
		eff.transform.localPosition = Vector3.zero;
		eff.transform.localEulerAngles = Vector3.zero;
	}

	public void PreLoadEffect()
	{
		for (int i = 0; i < EffectDefine.PRELOAD_ROLE_EFFECTS.Length; i++)
		{
			PreloadEff(EffectDefine.PRELOAD_ROLE_EFFECTS[i], "Effect/RoleEffects/");
		}
		for (int j = 0; j < EffectDefine.PRELOAD_UI_EFFECTS.Length; j++)
		{
			PreloadEff(EffectDefine.PRELOAD_UI_EFFECTS[j], "Effect/UIEffect/");
		}
		List<BaseUnitCtrl> allAliveUnitCtrlsIgnoreEntry = UnitManager.Inst.GetAllAliveUnitCtrlsIgnoreEntry();
		List<int> list = new List<int>();
		for (int k = 0; k < allAliveUnitCtrlsIgnoreEntry.Count; k++)
		{
			BaseUnitModel model = allAliveUnitCtrlsIgnoreEntry.get_Item(k).model;
			int cardId = model.cardId;
			if (list.Contains(cardId))
			{
				continue;
			}
			list.Add(cardId);
			string key = cardId + "_" + model.ModelName;
			if (!LogicCache.DicCardEffect.ContainsKey(key))
			{
				continue;
			}
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardEffect.get_Item(key);
			for (int l = 0; l < EffectDefine.EffectMapKeys.Length; l++)
			{
				string text = readOnlyDictionary.get_Item(EffectDefine.EffectMapKeys[l]);
				if (!string.IsNullOrEmpty(text))
				{
					PreloadEff(text, "Effect/RoleEffects/");
				}
			}
		}
	}

	private void PreloadEff(string effectName, string dir)
	{
		LoadEffect(effectName, dir);
	}

	private GameObject LoadEffect(string effectName, string dir)
	{
		if (_effName2LoadObj.ContainsKey(effectName))
		{
			return _effName2LoadObj.get_Item(effectName);
		}
		if (WMUtilPlatform.IsEditor)
		{
			LogState("【预加载】", dir, effectName);
		}
		GameObject gameObject = WMResources.Load<GameObject>(dir + effectName);
		_effName2LoadObj.Add(effectName, gameObject);
		return gameObject;
	}

	public GameObject CreateEffFromPool(string effectName, string dir, Transform spineTs, float delayRecycle)
	{
		if (effectName == "0")
		{
			Debug.LogError("Error: 0特效应该不能走到这一步.");
		}
		GameObject eff = null;
		if (_pool.ContainsKey(effectName))
		{
			while (_pool.get_Item(effectName).Count > 0)
			{
				GameObject gameObject = _pool.get_Item(effectName).Dequeue();
				if (gameObject != null)
				{
					if (WMUtilPlatform.IsEditor)
					{
						LogState("【复用】从pool中取出特效:", effectName);
					}
					eff = gameObject;
					break;
				}
			}
			if (eff == null)
			{
				eff = CreateGameObj(dir, effectName);
			}
		}
		else
		{
			Queue<GameObject> value = new Queue<GameObject>();
			_pool.Add(effectName, value);
			eff = CreateGameObj(dir, effectName);
		}
		eff.transform.parent = EffectAnchorUtils.GetEffectAnchor(effectName, spineTs);
		eff.transform.localPosition = Vector3.zero;
		eff.SetActive(value: true);
		if (delayRecycle > 0f && delayRecycle != 2.1474836E+09f)
		{
			WMTimer.Delay(delayRecycle, () =>
			{
				RecycleInternal(eff);
			});
		}
		return eff;
	}

	public static void Recycle(GameObject eff)
	{
		if (MapCtrl.inst != null && inst != null)
		{
			inst.RecycleInternal(eff);
		}
	}

	private void RecycleInternal(GameObject eff)
	{
		if (eff != null)
		{
			string name = eff.name;
			if (!_pool.ContainsKey(name))
			{
				HotBehaviour.Destroy(eff);
				return;
			}
			eff.SetActive(value: false);
			Transform transform = eff.transform;
			transform.SetParent(base.transform);
			transform.eulerAngles = Vector3.zero;
			transform.localScale = Vector3.one;
			_pool.get_Item(name).Enqueue(eff);
			if (WMUtilPlatform.IsEditor)
			{
				LogState("【回收】成功:", name);
			}
		}
		else if (WMUtilPlatform.IsEditor)
		{
			LogState("【回收】失败,eff == null ");
		}
	}

	private GameObject CreateGameObj(string dir, string effectName)
	{
		string text = dir + effectName;
		try
		{
			GameObject gameObject;
			if (_effName2LoadObj.ContainsKey(effectName))
			{
				if (WMUtilPlatform.IsEditor)
				{
					LogState("【实例化】从预加载记录中实例化特效:", text);
				}
				gameObject = Object.Instantiate(_effName2LoadObj.get_Item(effectName));
			}
			else
			{
				if (WMUtilPlatform.IsEditor)
				{
					LogState("【实例化】???无load记录,先load再实例化特效:", text);
				}
				GameObject gameObject2 = WMResources.Load<GameObject>(text);
				gameObject = Object.Instantiate(gameObject2);
				_effName2LoadObj.set_Item(effectName, gameObject2);
			}
			gameObject.name = gameObject.name.Replace("(Clone)", string.Empty);
			Common.ChangeLayer(gameObject.transform, LayerDefine.LayerEffect);
			return gameObject;
		}
		catch
		{
			if (WMUtilPlatform.IsEditor)
			{
				LogState("【Error】特效预制不存在:", text);
			}
			return new GameObject("Null Effect");
		}
	}

	private void OnDestroy()
	{
		foreach (KeyValuePair<string, Queue<GameObject>> item in _pool)
		{
			item.Value.Clear();
		}
		_pool.Clear();
		_effName2LoadObj.Clear();
	}

	private void LogState(params string[] log)
	{
		if (EditorDebug.NeedShowLog())
		{
			if (_sb == null)
			{
				_sb = new StringBuilder();
			}
			_sb.Clear();
			for (int i = 0; i < log.Length; i++)
			{
				_sb.Append(log[i]);
			}
			LogStackManager.Log(gameObject, LogType.EffectPool, _sb.ToString());
		}
	}
}
