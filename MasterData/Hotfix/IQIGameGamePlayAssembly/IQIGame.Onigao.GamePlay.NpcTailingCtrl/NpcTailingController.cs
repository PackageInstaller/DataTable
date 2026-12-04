using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;
using IQIGame.Onigao.GamePlay.Param;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class NpcTailingController : TController
{
	private TailingState _tailingState = TailingState.Normal;

	public int TailingMaxRadius;

	public int TailingWarnRadius;

	public float MinDeltaPerSec;

	public float MaxDeltaPerSec;

	public float DropRateFactor;

	public float EXIT_TIME;

	public float safeDecreaseRate;

	public int cid;

	public Vector3 exitPos;

	public List<int> checkBubbleIds;

	private bool _isInit;

	private List<BaseTailingArea> _tailingAreaList = new List<BaseTailingArea>();

	private float _currentWarnValue;

	private NpcTailingEntityManager _npcTailingEntityManager;

	private MiniGamePlayerAvatarEntity _playerAvatarEntity;

	private MiniGamePadCtrl _miniGamePadCtrl;

	private UITailingNpc _uiTailingNpc;

	private float _currentWarnIncreaseSpeed;

	private float _exitTime;

	private int _savePath;

	private Vector3 _savePlayerPos;

	private UIEffectEntityView _effect;

	private int _lastWarnTime;

	private bool _inSafeArea;

	public CoreGameplayDependentMiniGame parentCtrl => parent as CoreGameplayDependentMiniGame;

	private void AddListeners()
	{
		MsgDispatcher.AddListener<int, Vector3>(MsgEventType.TailingSave, SaveGame);
		MsgDispatcher.AddListener<bool>(MsgEventType.TailingGameEnd, OnGameEnd);
		MsgDispatcher.AddListener(MsgEventType.TailingGameRestart, ReStartEvent);
		MsgDispatcher.AddListener<bool>(MsgEventType.TailingSafeArea, EnterSafeArea);
		MsgDispatcher.AddListener<bool>(MsgEventType.TailingGamePause, OnGamePause);
	}

	private void RemoveListeners()
	{
		MsgDispatcher.RemoveListener<int, Vector3>(MsgEventType.TailingSave, SaveGame);
		MsgDispatcher.RemoveListener<bool>(MsgEventType.TailingGameEnd, OnGameEnd);
		MsgDispatcher.RemoveListener(MsgEventType.TailingGameRestart, ReStartEvent);
		MsgDispatcher.RemoveListener<bool>(MsgEventType.TailingSafeArea, EnterSafeArea);
		MsgDispatcher.RemoveListener<bool>(MsgEventType.TailingGamePause, OnGamePause);
	}

	private void ClearTailingAreaList()
	{
		foreach (BaseTailingArea tailingArea in _tailingAreaList)
		{
			ClassPool.PutAutoType(tailingArea);
		}
		_tailingAreaList.Clear();
	}

	private void GenerateTailingAreaList(TailingMono tailingMono)
	{
		ClearTailingAreaList();
		foreach (Transform item in tailingMono.transform.Find("AreaNode"))
		{
			TailingAreaMono component = item.GetComponent<TailingAreaMono>();
			if (component == null)
			{
				LogGame.LogError("NpcTailingController GenerateTailingAreaList error, areaMono is null, child name is " + item.name);
				break;
			}
			BaseTailingArea baseTailingArea = TailingAreaFactory.CreateTailingArea(component);
			if (baseTailingArea != null)
			{
				_tailingAreaList.Add(baseTailingArea);
			}
			else
			{
				LogGame.LogError("NpcTailingController GenerateTailingAreaList Param error, child name is " + item.name);
			}
		}
	}

	private void InitField(TailingMono tailingMono)
	{
		TailingMaxRadius = tailingMono.TailingMaxRadius;
		TailingWarnRadius = tailingMono.TailingWarnRadius;
		MinDeltaPerSec = tailingMono.MinDeltaPerSec;
		MaxDeltaPerSec = tailingMono.MaxDeltaPerSec;
		DropRateFactor = tailingMono.DropRateFactor;
		safeDecreaseRate = tailingMono.safeDecreaseRate;
		EXIT_TIME = tailingMono.EXIT_TIME;
		exitPos = ((tailingMono.exitPos == null) ? Vector3.zero : tailingMono.exitPos.position);
		checkBubbleIds = new List<int>();
		checkBubbleIds.AddRange(tailingMono.checkBubbleIds);
	}

	public async UniTaskVoid Init(TailingMono tailingMono)
	{
		await PlayViewEffect();
		InitField(tailingMono);
		AddListeners();
		GenerateTailingAreaList(tailingMono);
		_playerAvatarEntity = parentCtrl.playerAvatarEntity;
		_npcTailingEntityManager = new NpcTailingEntityManager(tailingMono, this);
		_npcTailingEntityManager.SetPlayerAvatarEntity(_playerAvatarEntity);
		await ManagerCenter.UI.ShowWindowAsync<UITailingNpc>();
		await ManagerCenter.UI.ShowWindowAsync<UILightDialog>();
		_uiTailingNpc = ManagerCenter.UI.GetEntityUI<UITailingNpc>();
		_uiTailingNpc.cid = cid;
		_miniGamePadCtrl = parentCtrl.gamePad;
		_isInit = true;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!_isInit || _tailingState == TailingState.Wait)
		{
			return;
		}
		if (_tailingState == TailingState.End)
		{
			Dispose();
			return;
		}
		base.OnUpdate(deltaTime);
		Vector3 targetNpcForward = _npcTailingEntityManager.GetTargetNpcForward();
		float magnitude = targetNpcForward.magnitude;
		UpdateTailingState(magnitude);
		_npcTailingEntityManager.OnUpdate(deltaTime);
		CheckAreaEvent();
		foreach (BaseTailingArea tailingArea in _tailingAreaList)
		{
			tailingArea.OnUpdate(deltaTime);
		}
		switch (_tailingState)
		{
		case TailingState.Normal:
		case TailingState.Safe:
		case TailingState.Warn:
			_currentWarnValue += _currentWarnIncreaseSpeed * deltaTime;
			_currentWarnValue = Mathf.Clamp(_currentWarnValue, 0f, 1f);
			_uiTailingNpc.SetTailingWarnValue(_currentWarnValue);
			if (_currentWarnValue >= 1f)
			{
				MsgDispatcher.Broadcast(MsgEventType.TailingGameEnd, arg1: false);
				return;
			}
			break;
		case TailingState.Exiting:
			_exitTime += deltaTime;
			_uiTailingNpc.SetExitRemainTime(EXIT_TIME - _exitTime);
			if (_exitTime >= EXIT_TIME)
			{
				MsgDispatcher.Broadcast(MsgEventType.TailingGameEnd, arg1: false);
				return;
			}
			break;
		}
		_uiTailingNpc.SetNpcPointPos(magnitude / (float)TailingMaxRadius, targetNpcForward);
		_npcTailingEntityManager.SetTargetTailingNpcWarn(_currentWarnValue >= 0.8f);
	}

	protected override void OnDispose()
	{
		RemoveListeners();
		ManagerCenter.UI.CloseWindow<UITailingNpc>();
		ManagerCenter.UI.CloseWindow<UILightDialog>();
		_exitTime = 0f;
		EXIT_TIME = 0f;
		_playerAvatarEntity = null;
		_currentWarnIncreaseSpeed = 0f;
		_savePath = 0;
		_savePlayerPos = Vector3.zero;
		_lastWarnTime = 0;
		_isInit = false;
		_tailingState = TailingState.Normal;
		ClearTailingAreaList();
		_npcTailingEntityManager.OnDispose();
	}

	private void SaveGame(int pathIndex, Vector3 savePlayerPos)
	{
		_savePath = pathIndex;
		_savePlayerPos = savePlayerPos;
	}

	public void CheckPlayerMove()
	{
	}

	public void CheckNpcTailingAreaEvent(TEntity entity)
	{
		foreach (BaseTailingArea tailingArea in _tailingAreaList)
		{
			tailingArea.CheckArea(entity);
		}
	}

	private void CheckAreaEvent()
	{
		foreach (BaseTailingArea tailingArea in _tailingAreaList)
		{
			tailingArea.CheckArea(_playerAvatarEntity);
		}
	}

	private void UpdateTailingState(float distanceToPlayer)
	{
		if (_tailingState == TailingState.Safe)
		{
			if (distanceToPlayer > (float)TailingMaxRadius)
			{
				_tailingState = TailingState.Exiting;
			}
			return;
		}
		if (distanceToPlayer > (float)TailingMaxRadius)
		{
			_tailingState = TailingState.Exiting;
			return;
		}
		_exitTime = 0f;
		if (_inSafeArea)
		{
			_tailingState = TailingState.Safe;
			return;
		}
		float minDeltaPerSec = MinDeltaPerSec;
		float maxDeltaPerSec = MaxDeltaPerSec;
		if (distanceToPlayer <= (float)TailingWarnRadius)
		{
			if (_tailingState != TailingState.Warn && (_lastWarnTime == 0 || (float)(Singleton<GameServerModule>.Instance.ServerTimestampSec - _lastWarnTime) >= 3f))
			{
				_lastWarnTime = Singleton<GameServerModule>.Instance.ServerTimestampSec;
				ManagerCenter.Audio.PlayAudioById(NpcTailingConst.WarnAudioId);
			}
			_tailingState = TailingState.Warn;
			_exitTime = 0f;
			_currentWarnIncreaseSpeed = ShareLevelMathUtil.PlummetCurve(Math.Max(distanceToPlayer, 0f), Math.Max(TailingWarnRadius, 50), minDeltaPerSec, maxDeltaPerSec, DropRateFactor);
		}
		else if (distanceToPlayer <= (float)TailingMaxRadius)
		{
			_tailingState = TailingState.Normal;
			_exitTime = 0f;
			_currentWarnIncreaseSpeed = 0f - ShareLevelMathUtil.PlummetCurve(Math.Max(distanceToPlayer - (float)TailingWarnRadius, 0f), Math.Max(TailingMaxRadius - TailingWarnRadius, 50), minDeltaPerSec, maxDeltaPerSec, DropRateFactor);
		}
	}

	private void EnterSafeArea(bool isInSafeArea)
	{
		if (isInSafeArea)
		{
			_tailingState = TailingState.Safe;
			_currentWarnIncreaseSpeed = 0f - safeDecreaseRate;
		}
		else
		{
			_tailingState = TailingState.Normal;
		}
		_inSafeArea = isInSafeArea;
	}

	private void OnGameEnd(bool isSuccess)
	{
		_tailingState = TailingState.Wait;
		_exitTime = 0f;
		_currentWarnIncreaseSpeed = 0f;
		_currentWarnValue = 0f;
		_miniGamePadCtrl.Deactive();
		_npcTailingEntityManager.Reset();
		_playerAvatarEntity.moveComponent.StopMove(stopAnimationNow: true);
		_uiTailingNpc.Reset();
		ManagerCenter.Audio.PlayAudioById(NpcTailingConst.ExitAudioId);
		if (isSuccess)
		{
			MsgDispatcher.Broadcast(MsgEventType.TailingGameExit, arg1: true);
		}
		else
		{
			ManagerCenter.UI.ShowWindow<UITailingGameEnd>(UD_TailingGameEnd.Create(cid));
		}
	}

	private void OnGamePause(bool isPause)
	{
		if (isPause)
		{
			_tailingState = TailingState.Wait;
			_playerAvatarEntity.moveComponent.StopMove(stopAnimationNow: true);
		}
		else
		{
			_tailingState = TailingState.Normal;
		}
	}

	public void ExitGame()
	{
		_tailingState = TailingState.End;
	}

	public async UniTask PlayViewEffect()
	{
		if (_effect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(_effect);
			_effect = null;
		}
		_effect = Singleton<UIEffectManager>.Instance.CreateEntity(APIUITailingNpc.GetEnterEffectPath());
		if (await Singleton<UIEffectManager>.Instance.LoadEntity(_effect, ManagerCenter.UI.loadingEfxRoot) != EntityLoadState.Error && _effect.controller.threePart && _effect.controller.startDuration > 0f)
		{
			_effect.controller.PlayAutoUpdate(EffectControlBehaviour.EEffectStageType.Start);
			while (_effect != null && _effect.controller.curPlayStage == EffectControlBehaviour.EEffectStageType.Start)
			{
				await UniTask.Yield();
			}
		}
	}

	private void ReStartEvent()
	{
		ReStart().Forget();
	}

	private async UniTaskVoid ReStart()
	{
		await PlayViewEffect();
		foreach (BaseTailingArea tailingArea in _tailingAreaList)
		{
			tailingArea.Restart();
		}
		if (_savePlayerPos != Vector3.zero)
		{
			_playerAvatarEntity.SetTransPosAndCloseToGround(_savePlayerPos);
		}
		_miniGamePadCtrl.Active().Forget();
		_npcTailingEntityManager.ReStart(_savePath);
		_uiTailingNpc.SetTailingWarnValue(0f);
		_uiTailingNpc.SetNpcPointPos(0f, Vector3.zero);
		_tailingState = TailingState.Normal;
	}
}
