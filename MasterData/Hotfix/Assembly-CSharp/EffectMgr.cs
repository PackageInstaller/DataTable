using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class EffectMgr : MonoBehaviour
{
	private class EffectCache
	{
		public string assetPath;

		public GameObject asset;

		public List<CommonEffect> recycles = new List<CommonEffect>();
	}

	public LayerMask effectLayerMask;

	[HideInInspector]
	public int effectDefaultLayer;

	private Transform _cachedTrans;

	private Dictionary<string, EffectCache> _effCacheTable = new Dictionary<string, EffectCache>();

	private Dictionary<string, GameObject> _effectAssetCacheTable = new Dictionary<string, GameObject>();

	private List<CommonEffect> _currPool = new List<CommonEffect>();

	private List<CommonEffect> _swapPool = new List<CommonEffect>();

	private List<string> _disabledAlias = new List<string>();

	private float _combatTimeScale = 1f;

	private GraphicProfile.CommonLevel _effectlevel = GraphicProfile.CommonLevel.High;

	public bool RelateEffectCreate { get; set; } = true;

	public bool BtPause { get; set; }

	public GraphicProfile.CommonLevel Effectlevel
	{
		set
		{
			_effectlevel = value;
		}
	}

	public void CombatScaleTime(float scale)
	{
		_combatTimeScale = scale;
	}

	public bool IsEffect(GameObject go)
	{
		return ((1 << go.layer) & effectLayerMask.value) != 0;
	}

	public CommonEffect PlayEffect(string path, Transform parent, string alias = "", Action<CommonEffect> cb = null, bool reply = false, bool in_isSupporter = false)
	{
		EffectCache effectCache = null;
		if (!string.IsNullOrEmpty(path))
		{
			effectCache = FindAndCacheEffect(path);
		}
		CommonEffect commonEffect = null;
		if (effectCache != null)
		{
			if (effectCache.recycles.Count != 0)
			{
				commonEffect = effectCache.recycles.get_Item(effectCache.recycles.Count - 1);
				effectCache.recycles.RemoveAt(effectCache.recycles.Count - 1);
				if (commonEffect != null)
				{
					commonEffect.Recycled = false;
				}
			}
			else
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(effectCache.asset, Vector3.zero, Quaternion.identity, _cachedTrans);
				commonEffect = gameObject.GetComponent<CommonEffect>();
				if (commonEffect == null)
				{
					commonEffect = gameObject.AddComponent<CommonEffect>();
				}
				if (!IsEffect(gameObject))
				{
					Misc.SetLayer(commonEffect.ArrNodeNeedChangelayer, effectDefaultLayer);
				}
				commonEffect.Layer = gameObject.layer;
			}
			if (commonEffect != null)
			{
				if (!string.IsNullOrEmpty(alias))
				{
					commonEffect.Alias = alias;
					if (_disabledAlias.Contains(alias))
					{
						Misc.SetLayer(commonEffect.ArrNodeNeedChangelayer, 31);
					}
				}
				commonEffect.ResetTimeLeft();
				bool flag = parent != null && !parent.gameObject.activeInHierarchy;
				if (parent != null)
				{
					if (flag)
					{
						commonEffect.Body.position = parent.position;
						commonEffect.Body.localScale = Vector3.one;
						if (commonEffect.rotByCharacter)
						{
							commonEffect.Body.rotation = parent.rotation;
						}
					}
					else
					{
						Misc.SetParent(commonEffect.Body, parent, keepLayer: true, resetScale: true, commonEffect.rotByCharacter);
					}
					if (reply)
					{
						Misc.SetLayer(commonEffect.ArrNodeNeedChangelayer, parent.gameObject.layer);
					}
				}
				if (flag)
				{
					commonEffect.Body.localPosition += commonEffect.offset;
				}
				else
				{
					commonEffect.Body.localPosition = commonEffect.offset;
				}
				commonEffect.Body.rotation = commonEffect.Body.rotation * Quaternion.Euler(commonEffect.rotation);
				commonEffect.Path = path;
				cb?.Invoke(commonEffect);
				commonEffect.gameObject.SetActive(value: true);
				commonEffect.Create(in_isSupporter, _effectlevel);
			}
		}
		return commonEffect;
	}

	public void SetEffectShowOfAlias(string in_alias, bool in_show)
	{
		if (string.IsNullOrEmpty(in_alias))
		{
			return;
		}
		for (int i = 0; i < _currPool.Count; i++)
		{
			if (!_currPool.get_Item(i).Alias.LineSpliteContain_and(in_alias))
			{
				continue;
			}
			if (!in_show)
			{
				_currPool.get_Item(i).LayerBeforeAliasShow = _currPool.get_Item(i).gameObject.layer;
				Misc.SetLayer(_currPool.get_Item(i).ArrNodeNeedChangelayer, 31);
				if (!_disabledAlias.Contains(in_alias))
				{
					_disabledAlias.Add(in_alias);
				}
			}
			else
			{
				Misc.SetLayer(_currPool.get_Item(i).ArrNodeNeedChangelayer, _currPool.get_Item(i).LayerBeforeAliasShow);
				if (_disabledAlias.Contains(in_alias))
				{
					_disabledAlias.Remove(in_alias);
				}
			}
		}
	}

	public void RemoveEffectShowOfAlias(string in_alias)
	{
		if (string.IsNullOrEmpty(in_alias))
		{
			return;
		}
		for (int num = _currPool.Count - 1; num >= 0; num--)
		{
			if (_currPool.get_Item(num).Alias.LineSpliteContain_and(in_alias))
			{
				_currPool.get_Item(num).Term();
			}
		}
	}

	public void ClearCache()
	{
		foreach (KeyValuePair<string, EffectCache> item in _effCacheTable)
		{
			List<CommonEffect> recycles = item.Value.recycles;
			for (int i = 0; i < recycles.Count; i++)
			{
				if (recycles.get_Item(i) != null)
				{
					UnityEngine.Object.Destroy(recycles.get_Item(i).gameObject);
				}
			}
		}
		_effCacheTable.Clear();
		_effectAssetCacheTable.Clear();
		_disabledAlias.Clear();
	}

	public void ClearEffects(string[] exception = null)
	{
		for (int i = 0; i < _currPool.Count; i++)
		{
			if (exception == null || !exception.ArrayContains(_currPool.get_Item(i).Path))
			{
				_currPool.get_Item(i).Term();
			}
		}
	}

	public void HideEffects(string[] exception = null)
	{
		for (int i = 0; i < _currPool.Count; i++)
		{
			if (exception == null || !exception.ArrayContains(_currPool.get_Item(i).Path))
			{
				Misc.SetLayer(_currPool.get_Item(i).ArrNodeNeedChangelayer, 31);
			}
		}
	}

	public void ClearManualEffects()
	{
		for (int num = _currPool.Count - 1; num >= 0; num--)
		{
			if (_currPool.get_Item(num).ManualUpdate)
			{
				_currPool.get_Item(num).Term();
			}
		}
	}

	public void QueryEffects(Action<CommonEffect> cb)
	{
		for (int i = 0; i < _currPool.Count; i++)
		{
			cb?.Invoke(_currPool.get_Item(i));
		}
	}

	public CommonEffect GetLifeExpandabledBulletOfName(string in_effName)
	{
		if (in_effName.IsNullOrEmpty())
		{
			return null;
		}
		for (int i = 0; i < _currPool.Count; i++)
		{
			if (_currPool.get_Item(i).useExpandLifeTime && !_currPool.get_Item(i).Path.IsNullOrEmpty() && _currPool.get_Item(i).Path == in_effName)
			{
				return _currPool.get_Item(i);
			}
		}
		return null;
	}

	public void MakeInScene(CommonEffect eff)
	{
		if (!(eff == null))
		{
			eff.Body.parent = _cachedTrans;
			eff.Body.localScale = Vector3.one;
			eff.ManualUpdate = false;
			Singleton<SignalManager>.Get().Find<Signal_EffectInScene>()?.Invoke(eff);
		}
	}

	public Action<DCombatDefine.FrameWatch> EnterOuterUpdate()
	{
		ClearEffects();
		enabled = false;
		return OuterUpdate;
	}

	public void ExitOuterUpdate()
	{
		ClearEffects();
		enabled = true;
	}

	private void Awake()
	{
		_cachedTrans = transform;
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectCreate>(Callback_EffectCreate);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(Callback_EffectDestroyOnTimeEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectEnable>(Callback_EffectEnable);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDisable>(Callback_EffectDisable);
		_swapPool.Capacity = 100;
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectCreate>(Callback_EffectCreate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDestroyOnTimeEnd>(Callback_EffectDestroyOnTimeEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectEnable>(Callback_EffectEnable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDisable>(Callback_EffectDisable);
	}

	private void Update()
	{
		Tick(Time.deltaTime, Time.deltaTime);
	}

	private void OuterUpdate(DCombatDefine.FrameWatch in_time)
	{
		if (!enabled)
		{
			Tick(in_time.deltaTime, in_time.deltaTimeUnityTime);
		}
	}

	private void Tick(float in_deltaTime, float in_deltaTime_unity)
	{
		CommonEffect.NowFrameEffectAssetLoadedCounter = 0;
		float num = in_deltaTime * _combatTimeScale;
		if (_currPool.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _currPool.Count; i++)
		{
			_swapPool.Add(_currPool.get_Item(i));
		}
		for (int j = 0; j < _swapPool.Count; j++)
		{
			CommonEffect commonEffect = _swapPool.get_Item(j);
			if (!(commonEffect != null) || !commonEffect.Initialized || commonEffect.ManualUpdate)
			{
				continue;
			}
			float deltaTime = in_deltaTime_unity;
			if (!commonEffect.fixTimeScale)
			{
				deltaTime = ((!commonEffect.ignorCombatTimeScale) ? num : in_deltaTime);
			}
			if (commonEffect.TimeLeft > 0f)
			{
				if (commonEffect.fixTimeScale || !BtPause)
				{
					commonEffect.Tick(deltaTime);
				}
				continue;
			}
			if (commonEffect.DelayFadeTimeNotOver)
			{
				commonEffect.SetFadeNode(in_showAll: false);
				if (commonEffect.fixTimeScale || !BtPause)
				{
					commonEffect.Tick(deltaTime);
				}
				continue;
			}
			CommonEffect[] componentsInChildren = commonEffect.GetComponentsInChildren<CommonEffect>();
			foreach (CommonEffect commonEffect2 in componentsInChildren)
			{
				if (commonEffect2 != null && commonEffect2.Initialized && commonEffect2.SubEffect && commonEffect2.DelayFadeTimeNotOver)
				{
					MonoSingleton<EffectMgr>.Get().MakeInScene(commonEffect2);
					commonEffect2.SetFadeNode(in_showAll: false);
				}
			}
			if (commonEffect.CanRecycle)
			{
				if (!CacheEffect(commonEffect))
				{
					UnityEngine.Object.Destroy(commonEffect.gameObject);
				}
			}
			else
			{
				UnityEngine.Object.Destroy(commonEffect.gameObject);
			}
			commonEffect.Destroy();
		}
		_swapPool.Clear();
	}

	public bool CacheEffect(CommonEffect in_ce)
	{
		if (in_ce == null)
		{
			return false;
		}
		if (_effCacheTable.TryGetValue(in_ce.Path, out var value))
		{
			MakeInScene(in_ce);
			in_ce.Recycled = true;
			in_ce.gameObject.SetActive(value: false);
			in_ce.Initialized = false;
			value.recycles.Add(in_ce);
			if (in_ce.gameObject.layer == 31)
			{
				Misc.SetLayer(in_ce.ArrNodeNeedChangelayer, effectDefaultLayer);
			}
			return true;
		}
		return false;
	}

	public GameObject FindAndCacheEffectAsset(string path)
	{
		if (!_effectAssetCacheTable.TryGetValue(path, out var value))
		{
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
			if (gameObject != null)
			{
				value = gameObject;
				_effectAssetCacheTable.Add(path, gameObject);
			}
		}
		return value;
	}

	private EffectCache FindAndCacheEffect(string path)
	{
		if (!_effCacheTable.TryGetValue(path, out var value))
		{
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
			if (gameObject != null)
			{
				value = new EffectCache
				{
					assetPath = path,
					asset = gameObject
				};
				_effCacheTable.Add(path, value);
			}
		}
		return value;
	}

	private void Callback_EffectCreate(CommonEffect effect)
	{
		if (effect != null)
		{
			effect.Init();
			if (!_currPool.Contains(effect))
			{
				_currPool.Add(effect);
			}
		}
	}

	private void Callback_EffectDestroyOnTimeEnd(CommonEffect effect)
	{
		if (effect != null)
		{
			_currPool.Remove(effect);
			effect.Term(in_timeEnd: true);
		}
	}

	private void Callback_EffectEnable(CommonEffect effect)
	{
		if (Singleton<GameSceneManager>.Get().InLoading || !RelateEffectCreate)
		{
			return;
		}
		AssetPath enableEffect = effect.enableEffect;
		if (!string.IsNullOrEmpty(enableEffect))
		{
			CommonEffect commonEffect = PlayEffect(enableEffect, effect.Body, "", null, reply: false, effect.IsSupporter);
			if (commonEffect != null)
			{
				commonEffect.CanRecycle = effect.CanRecycle;
				commonEffect.SubEffect = true;
				Singleton<SignalManager>.Get().Find<Signal_EffectCreateByEnable>()?.Invoke(commonEffect, effect);
			}
		}
	}

	private void Callback_EffectDisable(CommonEffect effect)
	{
		if (Singleton<GameSceneManager>.Get().InLoading || !RelateEffectCreate)
		{
			return;
		}
		AssetPath disableEffect = effect.disableEffect;
		if (!string.IsNullOrEmpty(disableEffect))
		{
			CommonEffect commonEffect = PlayEffect(disableEffect, null, "", null, reply: false, effect.IsSupporter);
			if (commonEffect != null)
			{
				commonEffect.CanRecycle = effect.CanRecycle;
				commonEffect.Body.position = effect.Body.position;
				commonEffect.Body.rotation = effect.Body.rotation;
				Singleton<SignalManager>.Get().Find<Signal_EffectCreateByDisable>()?.Invoke(commonEffect, effect);
			}
		}
	}
}
