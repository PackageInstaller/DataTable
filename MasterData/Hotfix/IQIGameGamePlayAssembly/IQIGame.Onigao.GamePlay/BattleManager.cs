using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using IQIGame.Rendering;
using LFloatMath.Math;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleManager : Singleton<BattleManager>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAutoBattle_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool bAuto;

		public BattleManager _003C_003E4__this;

		private UniTask<CNetBattleLogic.AutoBattleResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleManager battleManager = _003C_003E4__this;
			bool result2;
			try
			{
				UniTask<CNetBattleLogic.AutoBattleResultData>.Awaiter awaiter;
				if (num != 0)
				{
					BattleAutoPOD battleAutoPOD = new BattleAutoPOD
					{
						isOpen = bAuto,
						curTempPos = LVector2.zero.ToPOD()
					};
					if (battleManager._ctrl.queueCtrl.InWaitCastSkill(out var rPermit))
					{
						UnitView unit = battleManager._ctrl.data.GetUnit(rPermit.executorID);
						if (unit != null)
						{
							UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
							battleAutoPOD.curTempPos = component.position.ToLVector2XZ().ToPOD();
							battleAutoPOD.curTempAspect = component.forward.ToLVector2XZ().ToPOD();
						}
					}
					awaiter = CBattleLogicModule.NetCore.CS_AutoBattle(battleAutoPOD).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetBattleLogic.AutoBattleResultData result = awaiter.GetResult();
				if (result.IsSuccess)
				{
					battleManager.ctrl.data.autoBattle = result.open;
					new PlayerPreferenceBool("Game_BattleAuto_" + (GameDataCenter.PlayerData?.pid ?? 0)).Value = battleManager.ctrl.data.autoBattle;
					battleManager.ctrl.orderCtrl.pad?.OnBattleAuto(battleManager.ctrl.data.autoBattle);
					result2 = battleManager.ctrl.data.autoBattle;
				}
				else
				{
					result2 = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public BattleEndData rEndData;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateLocalFakeBattle_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleEndData> _003C_003Et__builder;

		public BattleManager _003C_003E4__this;

		public int id;

		private _003C_003Ec__DisplayClass45_0 _003C_003E8__1;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleManager battleManager = _003C_003E4__this;
			BattleEndData result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass45_0();
					battleManager._localBattleTask = AutoResetUniTaskCompletionSource.Create();
					CreateBattlePOD battlePOD = Singleton<FakeDataCenter>.Instance.CreateLocalBattlePOD(id);
					battleManager.localBattleId = id;
					LogicPlayerPOD logicPlayerPOD = new LogicPlayerPOD();
					PlayerData playerData = GameDataCenter.PlayerData;
					logicPlayerPOD.pid = playerData.pid;
					logicPlayerPOD.gameServerId = playerData.gameServerId;
					logicPlayerPOD.name = playerData.playerName;
					logicPlayerPOD.level = playerData.level;
					logicPlayerPOD.exp = playerData.exp;
					logicPlayerPOD.avatar = playerData.avatar;
					logicPlayerPOD.avatarFrame = playerData.avatarFrame;
					_003C_003E8__1.rEndData = null;
					Singleton<CBattleLogicModule>.Instance.InitLocalBattle(battlePOD, logicPlayerPOD, OnBattleEnd);
					awaiter = battleManager._localBattleTask.Task.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				battleManager.localBattleId = 0;
				Singleton<CBattleLogicModule>.Instance.ShutdownLocalBattle();
				result = _003C_003E8__1.rEndData;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			void OnBattleEnd(BattleEndData endData)
			{
				((_003C_003Ec__DisplayClass45_0)(object)this).rEndData = endData;
			}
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

	private UIEffectEntityView _effect;

	private BattleRenderContrller _ctrl;

	private AutoResetUniTaskCompletionSource _localBattleTask;

	private int _enteringBattleCount;

	private int _audioID;

	private uint _waitForEnterTimer;

	private AutoResetUniTaskCompletionSource _waitingForEnterTask;

	private BattleEnterPOD _enterPod;

	private int _handledRestartCount;

	private CancellationTokenSource _loadingCancel;

	private bool _toneShapeStateBeforeBattle;

	private IGameplaySceneArea _curSceneArea;

	public BattleRenderContrller ctrl => _ctrl;

	public int localBattleId { get; private set; }

	public bool isUnloadingScene { get; private set; }

	public bool isEnteringBattle => _enteringBattleCount > 0;

	private BattleManager()
	{
	}

	public async UniTaskVoid EnterBattle(BattleEnterPOD battleEnterPod)
	{
		_enterPod = battleEnterPod;
		try
		{
			await Singleton<StoryManager>.Instance.AbortStoryAsync();
		}
		catch (OperationCanceledException)
		{
			return;
		}
		_enteringBattleCount++;
		try
		{
			try
			{
				await WaitForEnterBattle();
			}
			catch (OperationCanceledException)
			{
				return;
			}
			int nCount = 0;
			while (_ctrl != null && nCount++ <= 600)
			{
				await UniTask.Yield();
			}
			if (_ctrl != null)
			{
				ExitBattle();
				LogGame.LogError("战斗控制器在再次开始战斗等待后仍然存在，强制退出前一场");
			}
			int num = 0;
			for (int i = 0; i < battleEnterPod.teams.Count; i++)
			{
				BattleTeamViewPOD battleTeamViewPOD = battleEnterPod.teams.get_Item(i);
				if (battleTeamViewPOD.teamIndex == 1)
				{
					num = BattleClientUtil.GetBgmByMonsterTeam(battleTeamViewPOD);
				}
			}
			if (num == 0)
			{
				num = TableCenter.battleScene.Get(battleEnterPod.battleScene).AudioID;
			}
			if (num > 0)
			{
				PlayBgm(num);
			}
			Singleton<LoadingModule>.Instance.EndLoading();
			await ShowLoadingEffect(battleEnterPod.strikeTeam);
			Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Battle, null);
			if (_curSceneArea == null)
			{
				_curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
			}
			if (_curSceneArea != null)
			{
				await _curSceneArea.SwitchPhasing(GameScenePhasing.NoEntity);
			}
			if (_ctrl == null)
			{
				await Initialize(battleEnterPod);
			}
			Singleton<SmallTheatreModule>.Instance.Pause(SmallTheatrePauseReason.Battle);
			MsgDispatcher.Broadcast(MsgEventType.BattleView_Start, battleEnterPod);
			Singleton<PlayerSightFocus>.Instance.SetPlayerSightFocus(Vector3.zero, PlayerSightFocus.Priority.AddScene);
			ctrl.sceneCtrl.InitHUD();
			CBattleLogicModule.NetCore.CS_ReadyToStart(ctrl.data.currentRandomSeed).Forget();
		}
		catch (OperationCanceledException)
		{
			await RestoreScenePhasing(resumeSmallTheatre: true);
			return;
		}
		catch (Exception ex4)
		{
			LogGame.LogError("战斗启动报错：" + ex4);
			await RestoreScenePhasing(resumeSmallTheatre: true);
		}
		finally
		{
			_enteringBattleCount--;
		}
	}

	public async UniTask RequestLeaveBattle()
	{
		await RestoreScenePhasing();
		CBattleLogicModule.NetCore.CS_RequestLeave();
	}

	private async UniTask RestoreScenePhasing(bool resumeSmallTheatre = false)
	{
		try
		{
			if (_curSceneArea != null)
			{
				IGameplaySceneArea curSceneArea = _curSceneArea;
				_curSceneArea = null;
				await curSceneArea.SwitchPhasing(GameScenePhasing.Main);
			}
		}
		finally
		{
			if (resumeSmallTheatre)
			{
				Singleton<SmallTheatreModule>.Instance.TryResume(SmallTheatrePauseReason.Battle);
			}
		}
	}

	private async UniTask Initialize(BattleEnterPOD battleEnterPod)
	{
		_handledRestartCount = 0;
		await BattleScriptableLoader.Initialize();
		CancellationTokenSource cancel = (_loadingCancel = new CancellationTokenSource());
		_ctrl = new BattleRenderContrller();
		_toneShapeStateBeforeBattle = GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.ToneShape);
		GameRenderLOD.Instance.SetState(GameRender.FeatureStateType.ToneShape, state: false);
		try
		{
			await _ctrl.Initialize(battleEnterPod, cancel.Token);
			cancel.Token.ThrowIfCancellationRequested();
			Singleton<BattleEffectManager>.Instance.Enable();
			ManagerCenter.Render.OnEnterBattle();
			ManagerCenter.MonoDriver.updateEvent += Update;
			ManagerCenter.MonoDriver.lateUpdateEvent += LateUpdate;
		}
		finally
		{
			ReleaseLoadingCancel(cancel);
		}
	}

	private async UniTask Restart(BattleEnterPOD restartPOD, int restartCount, CancellationToken cancel)
	{
		await _ctrl.Restart(restartPOD, restartCount, cancel);
	}

	public void BattleStartNow()
	{
		if (ctrl != null)
		{
			BattleCommandView_Start rCommand = ctrl.queueCtrl.CreateStartCommandView();
			ctrl.queueCtrl.EnQueue(rCommand);
		}
	}

	public void RequestRestart()
	{
		if (ctrl != null && _loadingCancel == null)
		{
			CBattleLogicModule.NetCore.CS_RestartBattle(ctrl.data.enterPod.randomSeed);
		}
	}

	public void RestartBattle(BattleEnterPOD restartPOD, int restartCount)
	{
		long num = ctrl?.data?.battleId ?? _enterPod?.battleId ?? 0;
		if (ctrl != null && restartPOD.battleId == num && restartCount > _handledRestartCount)
		{
			_handledRestartCount = restartCount;
			_enterPod = restartPOD;
			_loadingCancel?.Cancel();
			RestartBattleAsync(restartPOD, restartCount, _loadingCancel = new CancellationTokenSource()).Forget();
		}
	}

	public void TryEnqueueUpdates(BattleUpdatesPOD updates)
	{
		if (ctrl != null && _loadingCancel == null)
		{
			ctrl.queueCtrl.EnQueue(updates);
		}
	}

	public void TryEnqueueEnd(BattleEndPOD battleEndPod)
	{
		if (ctrl != null && _loadingCancel == null)
		{
			if (battleEndPod.stopNow)
			{
				ctrl.queueCtrl.InterruptAndPlayEnd(battleEndPod);
				return;
			}
			BattleCommandView_End rCommand = ctrl.queueCtrl.CreateEndCommandView(battleEndPod);
			ctrl.queueCtrl.EnQueue(rCommand);
		}
	}

	private void Update(float deltaTime, float unScaledDeltaTime)
	{
		if (ctrl != null)
		{
			ctrl.Update(deltaTime);
			Singleton<BattleEffectManager>.Instance.Update(deltaTime, unScaledDeltaTime);
		}
	}

	private void LateUpdate()
	{
		ctrl?.LateUpdate();
	}

	public void Cast(BattleSkillPOD rPOD)
	{
		BattleCommandView_WaitCastSkill rCommand = ctrl.queueCtrl.CreateWaitCommandView();
		ctrl.queueCtrl.EnQueue(rCommand);
		CBattleLogicModule.NetCore.CS_CastSkill(rPOD).Forget();
	}

	public void SkillComplete()
	{
		CBattleLogicModule.NetCore.CS_CastComplete();
	}

	[AsyncStateMachine(typeof(_003CAutoBattle_003Ed__39))]
	public UniTask<bool> AutoBattle(bool bAuto)
	{
		_003CAutoBattle_003Ed__39 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.bAuto = bAuto;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Substitute(int oldUnit)
	{
		CBattleLogicModule.NetCore.CS_Substitute(oldUnit);
	}

	public void Skip()
	{
		if (ctrl.pause)
		{
			ctrl.Pause(pause: false);
		}
		CBattleLogicModule.NetCore.CS_SkipBattle();
	}

	public void GiveUp()
	{
		if (ctrl.pause)
		{
			ctrl.Pause(pause: false);
		}
		CBattleLogicModule.NetCore.CS_GiveUpBattle();
	}

	private void ExitBattle()
	{
		GameRenderLOD.Instance.SetState(GameRender.FeatureStateType.ToneShape, _toneShapeStateBeforeBattle);
		int monsterTeamGroup = ctrl.data.enterPod.monsterTeamGroup;
		ManagerCenter.MonoDriver.updateEvent -= Update;
		ManagerCenter.MonoDriver.lateUpdateEvent -= LateUpdate;
		ManagerCenter.Timeline.ClearAudioSheet();
		Singleton<BattleEffectManager>.Instance.StopAll();
		Singleton<BattleEffectManager>.Instance.Disable();
		UniTask unloadSceneTask = ctrl.sceneCtrl.Unload();
		ctrl.Dispose();
		_ctrl = null;
		ManagerCenter.Render.OnExitBattle();
		if (_localBattleTask != null)
		{
			AutoResetUniTaskCompletionSource localBattleTask = _localBattleTask;
			_localBattleTask = null;
			localBattleTask.TrySetResult();
		}
		DispatchExitAfterSceneUnlaod(unloadSceneTask, monsterTeamGroup).Forget();
		if (_audioID > 0)
		{
			ManagerCenter.Audio.RemoveBgm(_audioID);
			_audioID = 0;
		}
		BattleScriptableLoader.Dispose();
	}

	private async UniTask DispatchExitAfterSceneUnlaod(UniTask unloadSceneTask, int monsterGroupCid)
	{
		isUnloadingScene = true;
		try
		{
			await RestoreScenePhasing();
			StopLoadingEffect().Forget();
			await UniTask.Yield();
			await unloadSceneTask;
			MsgDispatcher.Broadcast(MsgEventType.BattleView_Exit, monsterGroupCid);
		}
		finally
		{
			isUnloadingScene = false;
			await RestoreScenePhasing(resumeSmallTheatre: true);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateLocalFakeBattle_003Ed__45))]
	public UniTask<BattleEndData> CreateLocalFakeBattle(int id)
	{
		_003CCreateLocalFakeBattle_003Ed__45 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleEndData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.id = id;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Pause()
	{
		ctrl?.Pause(pause: true);
	}

	public void Resume()
	{
		ctrl?.Pause(pause: false);
	}

	public void ShutDown()
	{
		StopWaitingForStart();
		_loadingCancel?.Cancel();
		if (ctrl != null)
		{
			ExitBattle();
		}
		else
		{
			RestoreScenePhasing().Forget();
		}
	}

	private async UniTaskVoid RestartBattleAsync(BattleEnterPOD restartPOD, int restartCount, CancellationTokenSource cancel)
	{
		_ = 1;
		try
		{
			await ShowLoadingEffect(restartPOD.strikeTeam);
			cancel.Token.ThrowIfCancellationRequested();
			Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Battle, null);
			await Restart(restartPOD, restartCount, cancel.Token);
			cancel.Token.ThrowIfCancellationRequested();
			ctrl.sceneCtrl.InitHUD();
			CBattleLogicModule.NetCore.CS_ReadyToStart(ctrl.data.currentRandomSeed).Forget();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LogGame.LogError("战斗重开表现初始化报错：" + ex2);
		}
		finally
		{
			ReleaseLoadingCancel(cancel);
		}
	}

	private void ReleaseLoadingCancel(CancellationTokenSource cancel)
	{
		if (_loadingCancel == cancel)
		{
			_loadingCancel = null;
		}
		cancel.Dispose();
	}

	public async UniTask ShowLoadingEffect(BattleTeamId strikeTeam)
	{
		string effectPath = strikeTeam switch
		{
			BattleTeamId.Red => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EnterFight.prefab", 
			BattleTeamId.Null => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EnterFight.prefab", 
			_ => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EnterFight_02.prefab", 
		};
		if (_effect != null)
		{
			UIEffectEntityView effect = _effect;
			_effect = null;
			Singleton<UIEffectManager>.Instance.HideEntity(effect);
		}
		GameRenderPostProcess renderPostProcess = GameRenderPostProcess.Instance;
		GameRenderPostProcess.GlobalTextureType textureType = GameRenderPostProcess.GlobalTextureType.MainCameraFinal;
		RectTransform loadingRoot = ManagerCenter.UI.loadingEfxRoot;
		renderPostProcess.RequireGlobalTexture(textureType, loadingRoot);
		try
		{
			await UniTask.NextFrame();
			_effect = Singleton<UIEffectManager>.Instance.CreateEntity(effectPath);
			if (await Singleton<UIEffectManager>.Instance.LoadEntity(_effect, loadingRoot) == EntityLoadState.Error)
			{
				_effect = null;
				return;
			}
		}
		finally
		{
			renderPostProcess.ReleaseGlobalTexture(textureType, loadingRoot);
		}
		if (_effect.controller.threePart && _effect.controller.startDuration > 0f)
		{
			_effect.controller.PlayAutoUpdate(EffectControlBehaviour.EEffectStageType.Start);
			while (_effect != null && (bool)_effect.controller && _effect.controller.curPlayStage == EffectControlBehaviour.EEffectStageType.Start)
			{
				await UniTask.Yield();
			}
		}
	}

	public async UniTask StopLoadingEffect()
	{
		if (_effect == null)
		{
			return;
		}
		UIEffectEntityView rEffect = _effect;
		if (rEffect.controller.threePart && rEffect.controller.endDuration > 0f)
		{
			rEffect.controller.curPlayStage = EffectControlBehaviour.EEffectStageType.End;
			while (rEffect.controller != null && !rEffect.controller.isEnd)
			{
				await UniTask.Yield();
			}
		}
		if (_effect == rEffect)
		{
			_effect = null;
			Singleton<UIEffectManager>.Instance.HideEntity(rEffect);
		}
	}

	public void PlayBgm(int audioId)
	{
		if (audioId > 0)
		{
			if (_audioID <= 0)
			{
				ManagerCenter.Audio.AddBgm(audioId);
			}
			else if (_audioID != audioId)
			{
				ManagerCenter.Audio.SwitchBgm(audioId);
			}
			_audioID = audioId;
		}
	}

	private UniTask WaitForEnterBattle()
	{
		StopWaitingForStart();
		_waitingForEnterTask = AutoResetUniTaskCompletionSource.Create();
		_waitForEnterTimer = Singleton<TimerManager>.Instance.StartTimer(CheckWaitingForStart, 0.1f, -1);
		return _waitingForEnterTask.Task;
	}

	private void CheckWaitingForStart()
	{
		if (_waitingForEnterTask != null && !isUnloadingScene && (!Singleton<LevelPlayModule>.Instance.inLevelPlay || !Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.isShowingSceneAndUI) && !Singleton<PopUpUIModule>.Instance.hasPopUpUI && (_enterPod == null || _enterPod.battleType != BattleType.Level || !GameScenePlayUtil.IsVisuallyCoverScreenSysFuncRunning()))
		{
			AutoResetUniTaskCompletionSource waitingForEnterTask = _waitingForEnterTask;
			_waitingForEnterTask = null;
			waitingForEnterTask.TrySetResult();
			StopWaitingForStart();
		}
	}

	private void StopWaitingForStart()
	{
		if (_waitingForEnterTask != null)
		{
			AutoResetUniTaskCompletionSource waitingForEnterTask = _waitingForEnterTask;
			_waitingForEnterTask = null;
			waitingForEnterTask.TrySetCanceled();
		}
		if (_waitForEnterTimer != 0)
		{
			uint waitForEnterTimer = _waitForEnterTimer;
			_waitForEnterTimer = 0u;
			waitForEnterTimer.StopTimer();
		}
	}
}
