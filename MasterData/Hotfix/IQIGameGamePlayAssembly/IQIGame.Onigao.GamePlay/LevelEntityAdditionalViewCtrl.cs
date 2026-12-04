using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelEntityAdditionalViewCtrl : TEntityViewController
{
	private Dictionary<int, LevelPlayBaseEntity> _alertEntities = new Dictionary<int, LevelPlayBaseEntity>();

	private AudioPlayback _uniqueMonsterAlertLoopSound;

	private float _alertAudioAisacTimer;

	private LevelPlayRegionController regionCtrl => Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl;

	protected override TViewEntity playerAvatarEntity => regionCtrl.entityCtrl.GetMainCharacter();

	public LevelEntityAdditionalViewCtrl()
	{
		MsgDispatcher.AddListener<List<int>, int, List<int>>(MsgEventType.Level_ShowBubble, RecvShowBubble);
		MsgDispatcher.AddListener<int, int, int>(MsgEventType.Level_UpdateEntityAlert, RecvSyncEntityAlert);
		MsgDispatcher.AddListener(MsgEventType.BattleEnter, OnBattleEnter);
		MsgDispatcher.AddListener<int>(MsgEventType.Level_ShowEntityDescriptionUI, OnShowEntityDescriptionUI);
	}

	public void RecvShowBubble(List<int> entities, int bubbleGroupId, List<int> validBubbleIds)
	{
		if (entities == null || entities.Count == 0)
		{
			ShowBubbleOnEntity(0, bubbleGroupId, validBubbleIds);
			return;
		}
		foreach (int entity in entities)
		{
			ShowBubbleOnEntity(entity, bubbleGroupId, validBubbleIds);
		}
	}

	private void ShowBubbleOnEntity(int entityId, int bubbleGroupCid, List<int> validBubbleCids)
	{
		LevelPlayBaseEntity value = null;
		if (regionCtrl?.entityCtrl?.entitys == null || (entityId != 0 && !regionCtrl.entityCtrl.entitys.TryGetValue(entityId, out value)))
		{
			return;
		}
		TViewEntity tViewEntity = ((entityId != 0) ? value : regionCtrl.entityCtrl.GetMainCharacter());
		if (tViewEntity == null || tViewEntity.transform == null)
		{
			return;
		}
		if (tViewEntity.transform.isValueNull)
		{
			try
			{
				EntityUIViewComponent component = tViewEntity.GetComponent<EntityUIViewComponent>(ETComponentType.EntityUIView);
				if (component != null)
				{
					component.waitShowBubble = (bubbleGroupCid: bubbleGroupCid, validBubbleCids: validBubbleCids);
				}
				else
				{
					LogGame.LogError($"实体[{value.mcid}]没有EntityUIViewComponent组件，不支持气泡。");
				}
				return;
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
				return;
			}
		}
		StartEntityBubble(tViewEntity, bubbleGroupCid, validBubbleCids).Forget();
	}

	private void RecvSyncEntityAlert(int entityId, int tagetEntityId, int alertValue)
	{
		if (regionCtrl.entityCtrl.entitys.TryGetValue(entityId, out var value))
		{
			UpdateEntityAlertAwait(value, tagetEntityId, alertValue).Forget();
		}
	}

	private async UniTaskVoid UpdateEntityAlertAwait(LevelPlayBaseEntity entity, int tagetEntityId, int alertValue)
	{
		if (!regionCtrl.entityCtrl.heroEntities.TryGetValue(tagetEntityId, out var value))
		{
			LogGame.LogWarning("更新怪物警戒值时找不到英雄实体，可能是因为刚进入迷宫时怪物就在玩家旁边");
			return;
		}
		LevelMoveComponent moveComponent = entity.GetMoveComponent();
		LevelAnimationComponent animationComponent = entity.GetAnimationComponent();
		LevelEntityAudioComponent audioComponent = entity.GetAudioComponent();
		Quaternion quaternion = moveComponent?.rotationYBeforeKeepLook ?? Quaternion.identity;
		if (alertValue > 0 && alertValue < 100)
		{
			if (!_alertEntities.ContainsKey(entity.id))
			{
				_alertEntities.Add(entity.id, entity);
				entity.onDisposeEvent += RemoveAlertEntity;
			}
			moveComponent?.StartLookAtTarget(value);
			if (_uniqueMonsterAlertLoopSound == null)
			{
				_uniqueMonsterAlertLoopSound = ManagerCenter.Audio.PlayAudioById(991001);
				if (_uniqueMonsterAlertLoopSound != null)
				{
					ObserveMonsterAlertSound(_uniqueMonsterAlertLoopSound).Forget();
				}
			}
		}
		else if (alertValue <= 0 || alertValue >= 100)
		{
			moveComponent?.StopLookAtEntity();
			RemoveAlertEntity(entity);
			if (alertValue <= 0)
			{
				float num = Quaternion.Angle(entity.isTransformNull ? Quaternion.Euler(0f, GameMathUtil.GetRotationYFromInt(entity.dirEuler), 0f) : entity.transform.rotation, quaternion) / entity.cfgEntity.GetEntityRotateSpeed();
				if (num > 1f)
				{
					num = 1f;
				}
				moveComponent.RotateWithAnimation(quaternion, num, animCaseLeftRight: false).Forget();
			}
			else if (alertValue >= 100)
			{
				animationComponent.PlayWarn();
				if (entity.transform != null && !entity.transform.isValueNull)
				{
					audioComponent.PlaySoundEffect(991002);
				}
			}
		}
		TryStopUniqueMonsterAlertSound();
		EntityUIViewComponent viewComponent = entity.GetViewComponent();
		AddAwaitView(entity);
		if (!(await viewComponent.ShowHeadAlertView(value, alertValue, Vector2.zero)))
		{
			RemoveAwaitView(entity);
		}
	}

	private void RemoveAlertEntity(TEntity entity)
	{
		if (entity is LevelPlayBaseEntity levelPlayBaseEntity && _alertEntities.TryGetValue(levelPlayBaseEntity.id, out var value) && value == levelPlayBaseEntity)
		{
			_alertEntities.Remove(levelPlayBaseEntity.id);
			levelPlayBaseEntity.onDisposeEvent -= RemoveAlertEntity;
			TryStopUniqueMonsterAlertSound();
		}
	}

	private void ClearAlertEntities()
	{
		foreach (LevelPlayBaseEntity value in _alertEntities.Values)
		{
			value.onDisposeEvent -= RemoveAlertEntity;
		}
		_alertEntities.Clear();
	}

	private async UniTask ObserveMonsterAlertSound(AudioPlayback playback)
	{
		try
		{
			await playback.ToUniTask();
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_uniqueMonsterAlertLoopSound == playback)
			{
				_uniqueMonsterAlertLoopSound = null;
			}
		}
	}

	private void TryStopUniqueMonsterAlertSound()
	{
		if (_alertEntities.Count == 0)
		{
			StopUniqueMonsterAlertSound();
		}
	}

	private void StopUniqueMonsterAlertSound()
	{
		AudioPlayback uniqueMonsterAlertLoopSound = _uniqueMonsterAlertLoopSound;
		_uniqueMonsterAlertLoopSound = null;
		if (uniqueMonsterAlertLoopSound != null)
		{
			ManagerCenter.Audio.StopAudioByBack(uniqueMonsterAlertLoopSound);
		}
		SetMonsterAlertAudioAisac(0f);
	}

	private void OnBattleEnter()
	{
		ClearAlertEntities();
		StopUniqueMonsterAlertSound();
	}

	private void OnShowEntityDescriptionUI(int cid)
	{
		ManagerCenter.UI.ShowWindow<UIEntityDescription>(UD_EntityDescription.Create(cid));
	}

	protected override void OnModuleGameplayInit()
	{
		base.OnModuleGameplayInit();
	}

	protected override void OnSceneLoaded()
	{
		base.OnSceneLoaded();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (_alertEntities.Count > 0)
		{
			_alertAudioAisacTimer += deltaTime;
			if (!(_alertAudioAisacTimer >= 1f / 30f))
			{
				return;
			}
			float num = 0f;
			foreach (LevelPlayBaseEntity value in _alertEntities.Values)
			{
				EntityUIViewComponent viewComponent = value.GetViewComponent();
				if (viewComponent != null)
				{
					num = Mathf.Max(num, viewComponent.alertValue);
				}
			}
			SetMonsterAlertAudioAisac(Mathf.Clamp(num / 100f, 0f, 1f));
			_alertAudioAisacTimer -= 1f / 30f;
		}
		else
		{
			_alertAudioAisacTimer = 0f;
		}
	}

	private void SetMonsterAlertAudioAisac(float value)
	{
		CfgAudio cfgAudio = TableCenter.audio.Get(991001);
		if (cfgAudio != null)
		{
			ManagerCenter.Audio.SetSourceAisacControl(cfgAudio.Type, "MonsterAlertLevel", value);
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		ClearAlertEntities();
		TryStopUniqueMonsterAlertSound();
		MsgDispatcher.RemoveListener<List<int>, int, List<int>>(MsgEventType.Level_ShowBubble, RecvShowBubble);
		MsgDispatcher.RemoveListener<int, int, int>(MsgEventType.Level_UpdateEntityAlert, RecvSyncEntityAlert);
		MsgDispatcher.RemoveListener(MsgEventType.BattleEnter, OnBattleEnter);
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_ShowEntityDescriptionUI, OnShowEntityDescriptionUI);
	}
}
