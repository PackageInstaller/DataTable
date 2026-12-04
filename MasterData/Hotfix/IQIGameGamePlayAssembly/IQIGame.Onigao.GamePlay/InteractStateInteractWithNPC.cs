using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class InteractStateInteractWithNPC : InteractStateBase
{
	private enum ActionDelayType
	{
		None,
		ByConfig,
		ByPlayerChoose
	}

	private LevelInteractState _prevStateId;

	private LevelPlayBaseEntity _interactingEntity;

	private uint _timerId;

	private CfgEntityInteractType _interactCfg;

	private bool _isActive;

	private int _interactionVersion;

	private bool _isRotating;

	public override LevelInteractState stateId => LevelInteractState.InteractWithNPC;

	private LevelCharacterEntity character => regionCtrl?.entityCtrl?.GetMainCharacter();

	public InteractStateInteractWithNPC(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnInit()
	{
		_isActive = true;
	}

	public override bool IsNextStateValid(LevelInteractState nextId)
	{
		return true;
	}

	private bool IsCurrentInteraction(int version)
	{
		if (_isActive && active)
		{
			return version == _interactionVersion;
		}
		return false;
	}

	private int GetAnimationDelay(ActionDelayType delayType, out int actionDelay, out int hitDelay)
	{
		actionDelay = ((_interactCfg == null) ? 800 : _interactCfg.Delay);
		hitDelay = ((delayType == ActionDelayType.ByConfig && _interactCfg != null && _interactCfg.IsPlayHit) ? ((int)Math.Round(300.0)) : 0);
		return actionDelay + hitDelay;
	}

	private async UniTask PlayAnimation(int version, int actionDelay, int hitDelay)
	{
		_ = 1;
		try
		{
			if (_interactCfg == null)
			{
				character.GetAnimationComponent().PlayAttack();
			}
			else
			{
				character.GetAnimationComponent().StartAnimAction(_interactCfg.ActionID);
			}
			_timerId = Singleton<TimerManager>.Instance.StartOneTimer((float)actionDelay / 1000f);
			await _timerId.AwaitTimer();
			if (!IsCurrentInteraction(version))
			{
				return;
			}
			_timerId = 0u;
			if (!IsInteractingEntityValid())
			{
				return;
			}
			if (hitDelay > 0)
			{
				if (_interactCfg != null && _interactCfg.IsPlayHit)
				{
					_interactingEntity.GetAnimationComponent().PlayHit();
					regionCtrl.effectCtrl.ShowEntityEffectAutoHide(_interactingEntity, EntityBindPointCommonType.Middle, 100029).Forget();
					int hitSound = _interactingEntity.GetDynLevelEntity().cfgLevelEntity.HitSound;
					if (hitSound != 0)
					{
						ManagerCenter.Audio.PlayAudioById(hitSound);
					}
					_timerId = Singleton<TimerManager>.Instance.StartOneTimer((float)hitDelay / 1000f);
					await _timerId.AwaitTimer();
					if (!IsCurrentInteraction(version))
					{
						return;
					}
					_timerId = 0u;
				}
				_timerId = 0u;
			}
		}
		catch (OperationCanceledException)
		{
		}
		if (IsCurrentInteraction(version))
		{
			_timerId = 0u;
		}
	}

	private bool IsInteractingEntityValid()
	{
		if (_interactingEntity == null)
		{
			return false;
		}
		if (_interactingEntity.GetDynLevelEntity() == null)
		{
			return false;
		}
		return true;
	}

	public override void OnEnter(LevelInteractState prevStateId)
	{
		_interactionVersion++;
		_prevStateId = prevStateId;
		_interactingEntity = regionCtrl.entityCtrl.toInteractEntity;
		int interactTypeWithEntity = character.InteractTypeWithEntity;
		if (interactTypeWithEntity != 0)
		{
			_interactCfg = TableCenter.entityInteractType.Get(interactTypeWithEntity);
		}
		character.StopMoveAnimImmediately();
		if (_interactingEntity == null)
		{
			ToPreviousStateAfterPlayAnimation().Forget();
		}
		else
		{
			Interact(_interactionVersion).Forget();
		}
	}

	private async UniTaskVoid Interact(int version)
	{
		if (_interactCfg != null && _interactCfg.IsHeroRotate)
		{
			_isRotating = true;
			try
			{
				Vector3 position = _interactingEntity.transform.position;
				position.y = character.transform.position.y;
				await character.GetMoveComponent().RotateWithAnimation(position);
			}
			finally
			{
				if (IsCurrentInteraction(version))
				{
					_isRotating = false;
				}
			}
			if (!IsCurrentInteraction(version))
			{
				return;
			}
		}
		if (!IsInteractingEntityValid())
		{
			ChangeState(_prevStateId);
			return;
		}
		IReadOnlyList<int> quests = _interactingEntity.offeredQuests;
		IReadOnlyList<DialogReference> dialogs = GetDialogOfferedByEntity();
		ActionDelayType delayType = ((quests == null && dialogs == null) ? ActionDelayType.ByConfig : ActionDelayType.ByPlayerChoose);
		LevelPlayBaseEntity interactEntityBeforeLeaveState = _interactingEntity;
		CfgEntityInteractType interactCfg = _interactCfg;
		int animationDelay = GetAnimationDelay(delayType, out var actionDelay, out var hitDelay);
		UniTask uniTask = PlayAnimation(version, actionDelay, hitDelay);
		if (delayType == ActionDelayType.ByConfig && IsCurrentInteraction(version) && character.dynEntity.isInMainPhasing)
		{
			InnerInteract(quests, dialogs, interactEntityBeforeLeaveState, interactCfg, animationDelay).Forget();
		}
		await uniTask;
		if (!IsCurrentInteraction(version))
		{
			return;
		}
		if (!IsInteractingEntityValid())
		{
			ChangeState(_prevStateId);
			return;
		}
		ChangeState(_prevStateId);
		if (character.dynEntity.isInMainPhasing && delayType == ActionDelayType.ByPlayerChoose)
		{
			InnerInteract(quests, dialogs, interactEntityBeforeLeaveState, interactCfg, 0).Forget();
		}
	}

	private async UniTask InnerInteract(IReadOnlyList<int> quests, IReadOnlyList<DialogReference> dialogs, LevelPlayBaseEntity interactEntity, CfgEntityInteractType interactCfg, int delayMilliseconds)
	{
		ManagerCenter.UI.CloseWindow<UIInteractOption>();
		if (interactCfg == null)
		{
			return;
		}
		int interactEntityId = interactEntity.id;
		if (quests != null || dialogs != null)
		{
			EntityInteractResult entityInteractResult = await GameScenePlayUtil.InteractWithEntity(quests, dialogs, interactCfg, interactEntity, showDefaultOption: true);
			switch (entityInteractResult.type)
			{
			case EntityInteractOptionResultType.Quest:
			{
				int selectedQuestCid = entityInteractResult.value;
				CNetLevelLogic.AcceptQuestResultData acceptQuestResultData = await CLevelLogicModule.NetCore.CS_AcceptQuest(interactEntityId, selectedQuestCid);
				if (!acceptQuestResultData.IsCanceled && acceptQuestResultData.IsFail)
				{
					LogGame.LogError($"接任务失败，服务器返回: {acceptQuestResultData.code}, questId = {selectedQuestCid}");
				}
				break;
			}
			case EntityInteractOptionResultType.StoryDialog:
			{
				int storyCid = entityInteractResult.value;
				await Singleton<StoryManager>.Instance.StartPlayStoryById(entityInteractResult.value, 0, interactEntity);
				PlayerModule.NetCore.CS_uploadStoryCompleted(GamePlayAreaType.Level, storyCid);
				break;
			}
			case EntityInteractOptionResultType.Default:
				RequestDefaultInteract(interactEntityId, 0).Forget();
				break;
			}
		}
		else
		{
			RequestDefaultInteract(interactEntityId, delayMilliseconds).Forget();
		}
	}

	private IReadOnlyList<DialogReference> GetDialogOfferedByEntity()
	{
		if (_interactingEntity.GetDynLevelEntity().levelEntityConfig.paramMap.TryGetValue(EntityDynamicParamType.StoryDialog, out var value))
		{
			return (value as EntityParamStoryDialog).dialogs;
		}
		return null;
	}

	private async UniTaskVoid RequestDefaultInteract(int entityId, int delayMilliseconds)
	{
		CNetLevelLogic.InteractResultData interactResultData = await CLevelLogicModule.NetCore.CS_Interact(entityId, delayMilliseconds);
		if (!interactResultData.IsCanceled && !interactResultData.IsFail)
		{
			_ = interactResultData.anyExecDone;
		}
	}

	public override void OnEvent(LevelInteractEvent eventId, params object[] args)
	{
		if (active && eventId == LevelInteractEvent.ClickInteract && _timerId != 0)
		{
			_interactionVersion++;
			uint timerId = _timerId;
			_timerId = 0u;
			timerId.StopTimer();
			ToPreviousStateAfterPlayAnimation().Forget();
		}
	}

	private async UniTaskVoid ToPreviousStateAfterPlayAnimation()
	{
		int version = _interactionVersion;
		GetAnimationDelay(ActionDelayType.ByConfig, out var actionDelay, out var hitDelay);
		await PlayAnimation(version, actionDelay, hitDelay);
		if (IsCurrentInteraction(version))
		{
			ChangeState(_prevStateId);
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (!_isRotating && _interactCfg != null && _interactCfg.IsHeroRotate && _interactingEntity != null && _interactingEntity.transform != null && !_interactingEntity.transform.isValueNull && character != null)
		{
			Vector3 position = _interactingEntity.transform.position;
			position.y = character.transform.position.y;
			character.transform.LookAt(position);
		}
	}

	public override void OnExit()
	{
		_interactionVersion++;
		bool isRotating = _isRotating;
		_isRotating = false;
		if (isRotating && character?.transform != null && !character.transform.isValueNull)
		{
			((Transform)character.transform).DOKill();
		}
		_prevStateId = LevelInteractState.None;
		_interactingEntity = null;
		_interactCfg = null;
		if (_timerId != 0)
		{
			uint timerId = _timerId;
			_timerId = 0u;
			timerId.StopTimer();
		}
	}

	public override void Dispose()
	{
		_isActive = false;
	}
}
