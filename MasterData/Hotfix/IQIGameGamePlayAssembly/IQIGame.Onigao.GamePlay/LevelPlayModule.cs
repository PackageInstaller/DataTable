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
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayModule : Singleton<LevelPlayModule>, IGameplaySceneArea, IGameplayArea
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchPhasing_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LevelPlayModule _003C_003E4__this;

		public GameScenePhasing phasing;

		public Vector3 mainPhasingPos;

		public float rotationY;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayModule levelPlayModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				if (levelPlayModule.isSceneReady)
				{
					awaiter = levelPlayModule.levelPlay.SwitchPhasing(phasing, mainPhasingPos, rotationY).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_008c;
				}
				result = false;
				goto end_IL_000e;
				IL_008c:
				result = awaiter.GetResult();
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

	private AutoResetUniTaskCompletionSource _changeRegionTaskSource;

	private AutoResetUniTaskCompletionSource _levelSwitchTaskCompletionSource;

	public bool inLevelPlay { get; private set; }

	public bool isSceneReady
	{
		get
		{
			if (inLevelPlay)
			{
				return levelPlay.isSceneReady;
			}
			return false;
		}
	}

	public LevelPlayController levelPlay { get; private set; }

	public GameplayAreaType areaType => GameplayAreaType.Level;

	public int curRegionCid => levelPlay.regionCtrl.levelRegion.cid;

	public TNavigationController navigationCtrl => levelPlay.regionCtrl.navigationCtrl;

	public bool isEntityUIHidden { get; private set; }

	public TCameraController cameraCtrl => levelPlay.regionCtrl.cameraCtrl;

	public int curDisplayTimeHour => levelPlay.curTimeHour;

	public TEntityGroupCtrl entityGroupCtrl => levelPlay.regionCtrl.effectCtrl?.entityEffectCtrl;

	public ISceneController sceneCtrl => levelPlay.regionCtrl.sceneCtrl;

	public TViewEntity interactFocusEntity => levelPlay.regionCtrl.entityCtrl.toInteractEntity;

	public int playerMapRoom => levelPlay.regionCtrl.mapRoomCtrl.playerRoomId;

	protected LevelPlayModule()
	{
	}

	public CfgScene InitDataOfScene(object userData)
	{
		(int, int, bool) tuple = ((int, int, bool))userData;
		int item = tuple.Item1;
		int item2 = tuple.Item2;
		CfgLevel cfgLevel = TableCenter.level.Get(item);
		if (cfgLevel == null)
		{
			LogGame.LogError("level cfg is null,id:" + item);
		}
		int key = cfgLevel.Regions.get_Item(0);
		if (item2 != 0)
		{
			key = item2;
		}
		CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(key);
		return TableCenter.scene.Get(cfgRegionInstance.SceneId);
	}

	public async UniTask OnEnter(object userData)
	{
		if (inLevelPlay)
		{
			return;
		}
		(int, int, bool) tuple = ((int, int, bool))userData;
		int item = tuple.Item1;
		bool item2 = tuple.Item3;
		CfgLevel cfgLevel = TableCenter.level.Get(item);
		if (cfgLevel != null)
		{
			inLevelPlay = true;
			levelPlay = new LevelPlayController();
			if (levelPlay.InitLevelController(cfgLevel) && item2)
			{
				await levelPlay.PrepareLocalLevel();
			}
		}
	}

	public void OnLeave()
	{
		if (inLevelPlay)
		{
			inLevelPlay = false;
			ClearLevelPlay();
			ManagerCenter.UI.CloseAllWindow();
		}
	}

	private void ClearLevelPlay()
	{
		levelPlay?.Dispose();
		levelPlay = null;
		Singleton<CLevelLogicModule>.Instance.ShutdownLocalLevelService();
		Singleton<CBattleLogicModule>.Instance.ShutdownLocalBattle();
		Singleton<BattleManager>.Instance.ShutDown();
		Singleton<StoryManager>.Instance.ForceShutDownSync();
		Singleton<UniAnimModule>.Instance.Dispose();
		Singleton<PuzzleAdvModule>.Instance.Dispose();
	}

	public TViewEntity GetPlayerAvatarEntity()
	{
		if (!isSceneReady)
		{
			return null;
		}
		return levelPlay.regionCtrl.entityCtrl.GetMainCharacter();
	}

	public TViewEntity GetEntityByMcid(int id)
	{
		if (!isSceneReady)
		{
			return null;
		}
		return levelPlay.regionCtrl.entityCtrl.GetEntityByMcid(id);
	}

	public TViewEntity GetEntityById(int id)
	{
		if (!isSceneReady)
		{
			return null;
		}
		if (levelPlay.regionCtrl.entityCtrl.entitys.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void SearchEntities(List<TViewEntity> result, Func<TViewEntity, bool> searchFunc)
	{
		if (result == null || searchFunc == null)
		{
			LogGame.LogError("参数result和searchFunc均不能为空");
		}
		else
		{
			if (!isSceneReady)
			{
				return;
			}
			foreach (LevelPlayBaseEntity value in levelPlay.regionCtrl.entityCtrl.entitys.Values)
			{
				if (searchFunc(value))
				{
					result.Add(value);
				}
			}
		}
	}

	public void GetEntitiesAround(List<TViewEntity> entities, float radius)
	{
		if (!isSceneReady)
		{
			return;
		}
		levelPlay.regionCtrl.entityCtrl.GetMainCharacter().GetTransformPosXZ(out var x, out var z);
		Rect rectRangeV = GameMathUtil.GetRectRangeV2(x, z, radius);
		List<LevelPlayBaseEntity> list = ListPool<LevelPlayBaseEntity>.Get();
		levelPlay.regionCtrl.entityCtrl.QTRetrieveObjects(list, rectRangeV);
		foreach (LevelPlayBaseEntity item in list)
		{
			entities.Add(item);
		}
		ListPool<LevelPlayBaseEntity>.Put(list);
	}

	public bool IsPlayerMoving()
	{
		if (!isSceneReady)
		{
			return false;
		}
		InteractStateOperational stateOperational = levelPlay.regionCtrl.playerCharacterCtrl.stateOperational;
		if (stateOperational != null && stateOperational.active)
		{
			return stateOperational.isMoving;
		}
		return false;
	}

	public TViewEntity GetTrackingEntity()
	{
		if (!isSceneReady)
		{
			return null;
		}
		int manualTrackingEntity = levelPlay.levelPlayer.manualTrackingEntity;
		if (manualTrackingEntity == 0)
		{
			return null;
		}
		if (levelPlay.regionCtrl.entityCtrl.entitys.TryGetValue(manualTrackingEntity, out var value))
		{
			return value;
		}
		return null;
	}

	public UniTask MarkTrackingEntity(int entityId)
	{
		if (!isSceneReady)
		{
			return UniTask.CompletedTask;
		}
		return levelPlay.MarkTrackingEntity(entityId);
	}

	public async UniTask TeleportToRegion(int regionCid, int portalMcid)
	{
		if (isSceneReady)
		{
			_changeRegionTaskSource = AutoResetUniTaskCompletionSource.Create();
			UniTask task = _changeRegionTaskSource.Task;
			if ((await CLevelLogicModule.NetCore.CS_EnterRegion(regionCid, portalMcid)).IsSuccess)
			{
				await task;
			}
		}
	}

	public void CompleteChangeRegionTask(bool isOK)
	{
		if (_changeRegionTaskSource != null)
		{
			AutoResetUniTaskCompletionSource changeRegionTaskSource = _changeRegionTaskSource;
			_changeRegionTaskSource = null;
			if (isOK)
			{
				changeRegionTaskSource.TrySetResult();
			}
			else
			{
				changeRegionTaskSource.TrySetCanceled();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchPhasing_003Ed__49))]
	public UniTask<bool> SwitchPhasing(GameScenePhasing phasing, Vector3 mainPhasingPos = default(Vector3), float rotationY = 0f)
	{
		_003CSwitchPhasing_003Ed__49 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.phasing = phasing;
		stateMachine.mainPhasingPos = mainPhasingPos;
		stateMachine.rotationY = rotationY;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	UniTask IGameplaySceneArea.ChangeDisplayTime(int hourBefore, int hour24)
	{
		LogGame.LogError("关卡不支持手动修改时间，仅可由内部功能决定。");
		return UniTask.CompletedTask;
	}

	public async UniTask SetEntityUIVisible(bool isVisible)
	{
		isEntityUIHidden = !isVisible;
		while (levelPlay.regionCtrl.isShowingSceneAndUI)
		{
			await UniTask.Yield();
		}
		await levelPlay.regionCtrl.SetEntityUIVisible(isVisible);
	}

	public (bool, int) CheckCondition(int conditionCid, TViewEntity interactingEntity)
	{
		if (interactingEntity != null && !(interactingEntity is LevelPlayBaseEntity))
		{
			LogGame.LogError("参数interactingEntity不是当前模块的类型（LevelPlayBaseEntity）");
			return (false, 0);
		}
		ConditionBlackboard conditionBlackboard = ClassPool<ConditionBlackboard>.Get();
		conditionBlackboard.enviroment = levelPlay.regionCtrl.entityCtrl;
		conditionBlackboard.curPlayer = levelPlay.levelPlayer;
		conditionBlackboard.curEntity = (IConditionEntityPropTypeFetcher)interactingEntity;
		(bool, int) result = Singleton<ConditionModule>.Instance.Check(conditionCid, conditionBlackboard);
		ClassPool<ConditionBlackboard>.Put(conditionBlackboard);
		return result;
	}

	public UniTask NewLevelSwitchTask()
	{
		if (_levelSwitchTaskCompletionSource != null)
		{
			_levelSwitchTaskCompletionSource.TrySetCanceled();
		}
		_levelSwitchTaskCompletionSource = AutoResetUniTaskCompletionSource.Create();
		return _levelSwitchTaskCompletionSource.Task;
	}

	public void CancelLevelSwitchTask()
	{
		if (_levelSwitchTaskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource levelSwitchTaskCompletionSource = _levelSwitchTaskCompletionSource;
			_levelSwitchTaskCompletionSource = null;
			levelSwitchTaskCompletionSource.TrySetCanceled();
		}
	}

	public void TryCompleteLevelSwitchTask()
	{
		if (_levelSwitchTaskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource levelSwitchTaskCompletionSource = _levelSwitchTaskCompletionSource;
			_levelSwitchTaskCompletionSource = null;
			levelSwitchTaskCompletionSource.TrySetResult();
		}
	}

	public UniTask PrepareMiniGame()
	{
		return levelPlay.regionCtrl.PrepareMiniGame();
	}

	public UniTask RecoverSceneAfterMiniGame(Vector3 mainPos, float rotationY)
	{
		return levelPlay.regionCtrl.RecoverSceneAfterMiniGame(mainPos, rotationY);
	}
}
