using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class LevelBuffDisplayComponent : LevelEntityBaseComponent
{
	private LevelBuffHolder _buffHolder;

	private Dictionary<int, EffectEntity> _cacheEffect = new Dictionary<int, EffectEntity>();

	private Dictionary<EffectEntity, EffectControlBehaviour> _effectCtrlMap = new Dictionary<EffectEntity, EffectControlBehaviour>();

	private Dictionary<int, EffectEntity> _tempUpdateCacheEffect = new Dictionary<int, EffectEntity>();

	private HashSet<int> _loadingEfxBuffCids = new HashSet<int>();

	public override uint MaxStore => 100u;

	private LevelPlayEffectCtrl effectCtrl => entity.regionCtrl.effectCtrl;

	public override void OnCreate(TEntity entity)
	{
		base.OnCreate(entity);
		BaseDynLevelEntity dynEntityData = base.entity.GetDynEntityData();
		if (dynEntityData is DynLevelHeroEntity)
		{
			_buffHolder = LevelPlayUtil.GetDynLevelPlayer().buffHolder;
		}
		else
		{
			if (!(dynEntityData is DynLevelEntity dynLevelEntity))
			{
				LogGame.LogError("不支持的实体类型：" + entity.GetType().Name);
				return;
			}
			_buffHolder = dynLevelEntity.buffHolder;
		}
		_buffHolder.onBuffRemove += OnBuffRemoved;
		_buffHolder.onBuffUpdate += OnBuffUpdated;
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		switch (eventType)
		{
		case TComponentEvent.OnEntityObjectLoaded:
			RefreshBuffs();
			break;
		case TComponentEvent.OnEntityObjectStartHide:
			HideAll();
			break;
		}
	}

	public void RefreshBuffs()
	{
		foreach (LevelBuffData buff in _buffHolder.buffs)
		{
			RefreshEffect(buff).Forget();
		}
	}

	private void OnBuffUpdated(LevelBuffData data, bool isNew, int addStack)
	{
		if (isNew || addStack > 0)
		{
			RefreshEffect(data).Forget();
		}
	}

	private async UniTaskVoid RefreshEffect(LevelBuffData buffData)
	{
		CfgLevelBuff cfgBuff = buffData.cfgBuff;
		if (string.IsNullOrEmpty(cfgBuff.EffectAsset))
		{
			return;
		}
		int buffCid = buffData.cid;
		HideBuffEffect(buffCid);
		string effectAsset_fullPath = cfgBuff.EffectAsset_fullPath;
		_loadingEfxBuffCids.Add(buffCid);
		EffectEntity effectEntity = effectCtrl.entityEffectCtrl.CreateEntity(effectAsset_fullPath) as EffectEntity;
		if (await effectCtrl.entityEffectCtrl.LoadEntity(effectEntity, entity, EntityBindPointCommonType.Middle) == EntityLoadState.Error)
		{
			_loadingEfxBuffCids.Remove(buffCid);
			return;
		}
		if (!_loadingEfxBuffCids.Contains(buffCid))
		{
			effectCtrl.entityEffectCtrl.HideEntity(effectEntity);
			return;
		}
		_loadingEfxBuffCids.Remove(buffCid);
		if (effectEntity != null)
		{
			_cacheEffect.Add(buffCid, effectEntity);
			EffectControlBehaviour component = effectEntity.gameObject.GetComponent<EffectControlBehaviour>();
			if (component != null)
			{
				_effectCtrlMap.Add(effectEntity, component);
				component.PlayAutoUpdate(EffectControlBehaviour.EEffectStageType.Start);
			}
		}
	}

	private void OnBuffRemoved(LevelBuffData data)
	{
		_loadingEfxBuffCids.Remove(data.cid);
		if (_cacheEffect.TryGetValue(data.cid, out var value))
		{
			if (_effectCtrlMap.TryGetValue(value, out var value2))
			{
				value2.curPlayStage = EffectControlBehaviour.EEffectStageType.End;
				return;
			}
			HideBuffEffect(value);
			_cacheEffect.Remove(data.cid);
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_cacheEffect.Count == 0)
		{
			return;
		}
		base.OnUpdate(deltaTime);
		try
		{
			_tempUpdateCacheEffect.AddRange(_cacheEffect);
			foreach (KeyValuePair<int, EffectEntity> item in _tempUpdateCacheEffect)
			{
				if (_effectCtrlMap.TryGetValue(item.Value, out var value) && value.isEnd)
				{
					HideBuffEffect(item.Key);
				}
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		_tempUpdateCacheEffect.Clear();
	}

	private void HideBuffEffect(int buffCid)
	{
		if (_cacheEffect.TryGetValue(buffCid, out var value))
		{
			HideBuffEffect(value);
			_cacheEffect.Remove(buffCid);
		}
	}

	private void HideBuffEffect(EffectEntity effect)
	{
		effectCtrl.entityEffectCtrl.HideEntity(effect);
		_effectCtrlMap.Remove(effect);
	}

	private void HideAll()
	{
		foreach (KeyValuePair<int, EffectEntity> item in _cacheEffect)
		{
			effectCtrl.entityEffectCtrl.HideEntity(item.Value);
		}
		_cacheEffect.Clear();
		_effectCtrlMap.Clear();
		_loadingEfxBuffCids.Clear();
	}

	public override void OnPoolReset()
	{
		if (_buffHolder != null)
		{
			_buffHolder.onBuffRemove -= OnBuffRemoved;
			_buffHolder.onBuffUpdate -= OnBuffUpdated;
			_buffHolder = null;
			HideAll();
		}
	}
}
