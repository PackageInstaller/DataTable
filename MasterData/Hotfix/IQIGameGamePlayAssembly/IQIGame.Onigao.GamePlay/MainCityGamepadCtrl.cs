using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;
using NetProtocol.Client;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityGamepadCtrl : MainCityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClickInteractLogicAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MainCityGamepadCtrl _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private MainCityBaseEntity _003CotherEntity_003E5__2;

		private CfgEntityInteractType _003CinteractCfg_003E5__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MainCityGamepadCtrl mainCityGamepadCtrl = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				switch (num)
				{
				default:
					mainCityGamepadCtrl._isInteractingWithNpc = true;
					mainCityGamepadCtrl.StopCharacterMove(isImmediately: true);
					awaiter = mainCityGamepadCtrl.PlayInteractAnimation().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0086;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a2;
				case 2:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_021e;
					}
					IL_01a9:
					if (mainCityGamepadCtrl._isInited)
					{
						awaiter = mainCityGamepadCtrl.InteractWithNPC(_003CinteractCfg_003E5__3, _003CotherEntity_003E5__2 as MainCityNormalEntity).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_021e;
					}
					result = false;
					goto end_IL_000e;
					IL_0086:
					awaiter.GetResult();
					if (!mainCityGamepadCtrl._isInited)
					{
						result = false;
					}
					else
					{
						if (mainCityGamepadCtrl._curInteracType == 0)
						{
							break;
						}
						if (mainCityGamepadCtrl.regionCtrl.entityCtrl.entities.TryGetValue(mainCityGamepadCtrl._curInteractEntityId, out _003CotherEntity_003E5__2))
						{
							_003CinteractCfg_003E5__3 = TableCenter.entityInteractType.Get(mainCityGamepadCtrl._curInteracType);
							if (_003CinteractCfg_003E5__3.IsHeroRotate)
							{
								MainCityMoveComponent mainCityMoveComponent = mainCityGamepadCtrl.playerAvatarEntity?.GetComponent<MainCityMoveComponent>(ETComponentType.EntityMove);
								if (mainCityMoveComponent != null)
								{
									Vector3 unityPosOfData = _003CotherEntity_003E5__2.unityPosOfData;
									unityPosOfData.y = mainCityGamepadCtrl.playerAvatarEntity.transform.position.y;
									awaiter = mainCityMoveComponent.RotateWithAnimation(unityPosOfData).GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__1 = awaiter;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_01a2;
								}
							}
							goto IL_01a9;
						}
						result = false;
					}
					goto end_IL_000e;
					IL_021e:
					awaiter.GetResult();
					if (mainCityGamepadCtrl._isInited)
					{
						_003CotherEntity_003E5__2 = null;
						_003CinteractCfg_003E5__3 = null;
						break;
					}
					result = false;
					goto end_IL_000e;
					IL_01a2:
					awaiter.GetResult();
					goto IL_01a9;
				}
				mainCityGamepadCtrl._isInteractingWithNpc = false;
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private bool _isInteractingWithNpc;

	private float _checkInteractObjTimer;

	private MainCityPlayerAvatarEntity _playerAvatarEntity;

	private int _curInteracType;

	private int _curInteractEntityId;

	private uint _playInteractAnimTimerId;

	private float _syncMoveElapsedTime;

	private float _moveCheckElapsedTime;

	private bool _needsStopMoveCheck;

	private HashSet<GamepadLockReason> _lockReasons = new HashSet<GamepadLockReason>();

	private uint _delayTriggerInteractServiceTimer;

	private bool _isInited;

	private UILevelInput uiInput => regionCtrl?.uiInput;

	public bool isMoving { get; private set; }

	public float curJoyStickAngle { get; private set; }

	public float curJoyStickPower { get; private set; }

	public Vector3 addMoveSpeed => PlayerExtraSpeedBlock.GetPlayerExtraSpeed();

	public bool isActive { get; set; }

	public bool isLock
	{
		get
		{
			if (isActive && !_isInteractingWithNpc && _lockReasons.Count <= 0)
			{
				return Singleton<GuideModule>.Instance.isGuideBlockingInput;
			}
			return true;
		}
	}

	private MainCityPlayerAvatarEntity playerAvatarEntity
	{
		get
		{
			if (_playerAvatarEntity == null)
			{
				_playerAvatarEntity = regionCtrl.entityCtrl.playerAvatarEntity;
			}
			return _playerAvatarEntity;
		}
	}

	public MainCityNormalEntity indicateEntity { get; private set; }

	public event Action<LeanFinger> onTouchTap;

	public event Action<List<LeanFinger>> onTouchGesture;

	public event Action<LeanFinger> onTouchUp;

	protected override void OnModuleGameplayInit()
	{
		_isInited = true;
		isActive = false;
		LeanTouch.OnGesture += OnTouchGesture;
		LeanTouch.OnFingerTap += OnTouchTap;
		LeanTouch.OnFingerUp += OnTouchUp;
	}

	protected override void OnSceneLoaded()
	{
	}

	public void AddJoystickListener()
	{
		if (uiInput != null)
		{
			uiInput.Show();
			uiInput.SetJoystickListener(OnJoystickMove, OnJoystickUp);
			uiInput.onClickInteract += OnClickInteract;
		}
	}

	private void OnTouchGesture(List<LeanFinger> fingers)
	{
		if (isActive)
		{
			onTouchGesture?.Invoke(fingers);
		}
	}

	private void OnTouchTap(LeanFinger leanFinger)
	{
		if (isActive)
		{
			onTouchTap?.Invoke(leanFinger);
		}
	}

	private void OnTouchUp(LeanFinger leanFinger)
	{
		if (isActive)
		{
			onTouchUp?.Invoke(leanFinger);
		}
	}

	public void OnJoystickMove(JoystickData joystickData)
	{
		if (!isLock)
		{
			curJoyStickAngle = joystickData.angle;
			curJoyStickPower = joystickData.power;
		}
	}

	private void UpdateMove()
	{
		if (curJoyStickPower <= 0f && addMoveSpeed == Vector3.zero)
		{
			return;
		}
		MainCityMoveComponent moveComponent = playerAvatarEntity.moveComponent;
		if (moveComponent.isCharacterControllerPrepared)
		{
			moveComponent.MoveStep(curJoyStickAngle, curJoyStickPower, addMoveSpeed);
			MainCityAnimationComponent animationComponent = playerAvatarEntity.animationComponent;
			animationComponent.SetJoyStickPower(curJoyStickPower);
			bool startMove = false;
			if (!isMoving)
			{
				startMove = true;
				MsgDispatcher.Broadcast(MsgEventType.PlayerEntityStartMove, curJoyStickPower);
			}
			animationComponent.SetStartMove(startMove);
			isMoving = true;
			playerAvatarEntity.dynPlayerAvatarEntity.ClientSetDir(playerAvatarEntity.transform.rotation.eulerAngles);
		}
	}

	public void OnJoystickUp()
	{
		if (isActive)
		{
			playerAvatarEntity?.animationComponent?.SetJoyStickPower(0f);
			StopCharacterMove();
		}
	}

	private void StopCharacterMove(bool isImmediately = false)
	{
		if (playerAvatarEntity?.moveComponent != null)
		{
			playerAvatarEntity.moveComponent.StopMove(isImmediately);
		}
		bool flag = isMoving;
		isMoving = false;
		curJoyStickAngle = 0f;
		curJoyStickPower = 0f;
		if (flag != isMoving)
		{
			_needsStopMoveCheck = true;
			SyncPlayerPosToServer();
		}
	}

	public void OnClickInteract()
	{
		if (!isLock)
		{
			ClickInteractLogic().Forget();
		}
	}

	private async UniTaskVoid ClickInteractLogic()
	{
		if (!(await ClickInteractLogicAsync()))
		{
			_isInteractingWithNpc = false;
		}
	}

	[AsyncStateMachine(typeof(_003CClickInteractLogicAsync_003Ed__61))]
	private UniTask<bool> ClickInteractLogicAsync()
	{
		_003CClickInteractLogicAsync_003Ed__61 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask InteractWithNPC(CfgEntityInteractType interactCfg, MainCityNormalEntity interactEntity)
	{
		ManagerCenter.UI.CloseWindow<UIInteractOption>();
		MainCityEntityConfig entityConfig = interactEntity.dynNormalEntity.entityConfig;
		IReadOnlyList<int> offeredQuests = interactEntity.offeredQuests;
		IReadOnlyList<DialogReference> readOnlyList = null;
		if (entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.StoryDialog, out var value))
		{
			readOnlyList = (value as MainCityDynParamDialog).dialogs;
		}
		bool flag = entityConfig.paramMap.ContainsKey(MainCityEntityDynParamType.Service);
		if (offeredQuests != null || readOnlyList != null)
		{
			using (interactEntity.OccupiedBy(MainCityOccupation.DialogQuestInteraction))
			{
				if (!interactEntity.cfgEntity.IsStationary)
				{
					interactEntity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove)?.RotateWithAnimation(playerAvatarEntity.transform.position);
				}
				EntityInteractResult entityInteractResult = await GameScenePlayUtil.InteractWithEntity(offeredQuests, readOnlyList, interactCfg, interactEntity, flag);
				if (!_isInited)
				{
					return;
				}
				switch (entityInteractResult.type)
				{
				case EntityInteractOptionResultType.Quest:
				{
					int selectedQuestCid = entityInteractResult.value;
					CNetQuest.AcceptQuestResultData acceptQuestResultData = await QuestModule.NetCore.CS_acceptQuest(selectedQuestCid);
					if (!_isInited || acceptQuestResultData.IsCanceled)
					{
						return;
					}
					if (acceptQuestResultData.IsFail)
					{
						LogGame.LogError($"接任务失败，服务器返回: {acceptQuestResultData.code}, questId = {selectedQuestCid}");
					}
					break;
				}
				case EntityInteractOptionResultType.StoryDialog:
				{
					int storyCid = entityInteractResult.value;
					await Singleton<StoryManager>.Instance.StartPlayStoryById(storyCid, 0, interactEntity);
					if (!_isInited)
					{
						return;
					}
					PlayerModule.NetCore.CS_uploadStoryCompleted(GamePlayAreaType.MainCity, storyCid);
					break;
				}
				case EntityInteractOptionResultType.Default:
					RequestDefaultInteract(interactEntity);
					break;
				}
			}
		}
		else
		{
			if (!flag)
			{
				return;
			}
			try
			{
				if (interactCfg.ActionID != 0 && interactCfg.Delay > 0)
				{
					_delayTriggerInteractServiceTimer = Singleton<TimerManager>.Instance.StartOneTimer((float)interactCfg.Delay / 1000f);
					await _delayTriggerInteractServiceTimer.AwaitTimer();
					_delayTriggerInteractServiceTimer = 0u;
				}
				RequestDefaultInteract(interactEntity);
			}
			catch (OperationCanceledException)
			{
			}
		}
	}

	private void RequestDefaultInteract(MainCityNormalEntity interactEntity)
	{
		interactEntity.TryTriggerService(MainCityTriggerType.Interact, out var _);
	}

	private async UniTask PlayInteractAnimation()
	{
		float interval;
		if (_curInteracType == 0)
		{
			playerAvatarEntity.animationComponent.PlayAttack();
			interval = 0.8f;
		}
		else
		{
			CfgEntityInteractType cfgEntityInteractType = TableCenter.entityInteractType.Get(_curInteracType);
			interval = (float)cfgEntityInteractType.Delay / 1000f;
			playerAvatarEntity.animationComponent.StartAnimAction(cfgEntityInteractType.ActionID);
		}
		_playInteractAnimTimerId = Singleton<TimerManager>.Instance.StartOneTimer(interval);
		await _playInteractAnimTimerId.AwaitTimer();
		_playInteractAnimTimerId = 0u;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!isActive)
		{
			return;
		}
		UpdateMove();
		_checkInteractObjTimer += deltaTime;
		if (_checkInteractObjTimer >= 0.1f)
		{
			_checkInteractObjTimer = 0f;
			CalcInteractObject();
		}
		if (_curInteracType == 0)
		{
			uiInput?.SetInteractState(999);
		}
		else
		{
			uiInput?.SetInteractState(_curInteracType);
		}
		if (isMoving)
		{
			_syncMoveElapsedTime += deltaTime;
			if (_syncMoveElapsedTime >= 5f)
			{
				SyncPlayerPosToServer();
			}
		}
		if (regionCtrl.canProcessMoveServices && (isMoving || _needsStopMoveCheck || regionCtrl.hasPendingMoveServices))
		{
			_moveCheckElapsedTime += deltaTime;
			if (_needsStopMoveCheck || _moveCheckElapsedTime >= 0.1f)
			{
				bool num = isMoving || _needsStopMoveCheck;
				_needsStopMoveCheck = false;
				_moveCheckElapsedTime = 0f;
				if (num)
				{
					CheckMove();
				}
				regionCtrl.ProcessPendingMoveServices();
			}
		}
		regionCtrl.mapRoomCtrl.UpdatePlayerRoom(deltaTime);
	}

	public void SyncPlayerPosToServer()
	{
		if (playerAvatarEntity?.transform != null && !playerAvatarEntity.transform.isValueNull)
		{
			Vector3 position = playerAvatarEntity.transform.position;
			MainCityModule.NetCore.CS_uploadPlayerPos(regionCtrl.cfgRegion.Id, position.x, position.y, position.z);
			_syncMoveElapsedTime = 0f;
		}
	}

	private void CheckMove()
	{
		regionCtrl.CheckMove(_playerAvatarEntity);
		_moveCheckElapsedTime = 0f;
	}

	private void CalcInteractObject()
	{
		MainCityPlayerAvatarEntity mainCityPlayerAvatarEntity = playerAvatarEntity;
		if (mainCityPlayerAvatarEntity == null)
		{
			return;
		}
		List<MainCityBaseEntity> list = ListPool<MainCityBaseEntity>.Get();
		regionCtrl.entityCtrl.QTQueryObjects(list, mainCityPlayerAvatarEntity.transform.position);
		int curInteracType = _curInteracType;
		int curInteractEntityId = _curInteractEntityId;
		_curInteracType = 0;
		MainCityNormalEntity mainCityNormalEntity = null;
		float num = float.MaxValue;
		foreach (MainCityBaseEntity item in list)
		{
			if (!(item is MainCityNormalEntity mainCityNormalEntity2))
			{
				continue;
			}
			byte interactType = mainCityNormalEntity2.dynNormalEntity.interactType;
			if (interactType != 0 && (!mainCityNormalEntity2.cfgEntity.InteractRequireHeroInSight || mainCityNormalEntity2.IsEntityInSight(mainCityPlayerAvatarEntity, defaultIn: true)) && !mainCityNormalEntity2.IsNav2SpeDes())
			{
				Vector3 forward = mainCityPlayerAvatarEntity.transform.forward;
				forward.y = 0f;
				float entityInteractPriority = GameScenePlayUtil.GetEntityInteractPriority(mainCityPlayerAvatarEntity.cfgEntity.InteractExtendedRange, mainCityPlayerAvatarEntity.unityPosOfData, forward, interactType, mainCityNormalEntity2.unityPosOfData, mainCityNormalEntity2.dynNormalEntity.entityConfig.obstacle, GameMathUtil.LogicValue2Float(mainCityNormalEntity2.cfgEntity.ExtraInteractionDistance));
				if (entityInteractPriority < num)
				{
					num = entityInteractPriority;
					mainCityNormalEntity = mainCityNormalEntity2;
				}
			}
		}
		bool flag = false;
		if (mainCityNormalEntity != null && !mainCityNormalEntity.transform.isValueNull)
		{
			_curInteracType = mainCityNormalEntity.dynNormalEntity.interactType;
			_curInteractEntityId = mainCityNormalEntity.id;
			if (_curInteracType != curInteracType || _curInteractEntityId != curInteractEntityId)
			{
				flag = true;
			}
		}
		else if (curInteracType != 0)
		{
			flag = true;
			mainCityNormalEntity = null;
		}
		if (flag)
		{
			RefreshInteactHeadIndicator(mainCityNormalEntity);
		}
		ListPool<MainCityBaseEntity>.Put(list);
	}

	private void RefreshInteactHeadIndicator(MainCityNormalEntity entity)
	{
		MainCityNormalEntity mainCityNormalEntity = indicateEntity;
		indicateEntity = entity;
		mainCityNormalEntity?.OnIndicatorChange();
		indicateEntity?.OnIndicatorChange();
	}

	public void LockInteract(GamepadLockReason reason)
	{
		_lockReasons.Add(reason);
	}

	public void UnLockInteract(GamepadLockReason reason)
	{
		_lockReasons.Remove(reason);
	}

	protected override void OnDispose()
	{
		_isInited = false;
		_needsStopMoveCheck = false;
		if (_delayTriggerInteractServiceTimer != 0)
		{
			_delayTriggerInteractServiceTimer.StopTimer();
			_delayTriggerInteractServiceTimer = 0u;
		}
		if (_playInteractAnimTimerId != 0)
		{
			_playInteractAnimTimerId.StopTimer();
			_playInteractAnimTimerId = 0u;
		}
		LeanTouch.OnGesture -= OnTouchGesture;
		LeanTouch.OnFingerTap -= OnTouchTap;
		LeanTouch.OnFingerUp -= OnTouchUp;
		onTouchTap = null;
		onTouchGesture = null;
		onTouchUp = null;
	}
}
