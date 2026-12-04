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
using IQIGame.Rendering;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityModule : Singleton<MainCityModule>, IGameplaySceneArea, IGameplayArea, CNetMainCity, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchPhasing_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MainCityModule _003C_003E4__this;

		public GameScenePhasing phasing;

		public Vector3 mainPhasingPos;

		public float rotationY;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MainCityModule mainCityModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				if (num == 1)
				{
					goto IL_0168;
				}
				if (mainCityModule.isSceneReady)
				{
					mainCityModule.ClearSwitchPhasingDelayTimer();
					MainCityPlayerAvatarEntity playerAvatarEntity = mainCityModule.mainController.regionCtrl.entityCtrl.playerAvatarEntity;
					if (phasing == GameScenePhasing.Main)
					{
						if (mainPhasingPos != default(Vector3))
						{
							playerAvatarEntity.Teleport(mainPhasingPos);
							awaiter = mainCityModule.mainController.regionCtrl.sceneCtrl.AwaitBlockLoad(isShowLoading: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00e2;
						}
						if (rotationY != 0f)
						{
							Vector3 eulerAngles = playerAvatarEntity.transform.rotation.eulerAngles;
							eulerAngles.y = rotationY;
							playerAvatarEntity.transform.rotation = Quaternion.Euler(eulerAngles);
						}
					}
					goto IL_013a;
				}
				result = false;
				goto end_IL_000e;
				IL_00e2:
				awaiter.GetResult();
				if (mainCityModule.mainController != null)
				{
					goto IL_013a;
				}
				result = false;
				goto end_IL_000e;
				IL_013a:
				float value = ((phasing == GameScenePhasing.Main) ? 30f : 0f);
				mainCityModule.mainController.regionCtrl.entityCtrl.ChangePlayerViewRange(value);
				goto IL_0168;
				IL_0168:
				try
				{
					if (num != 1)
					{
						mainCityModule._switchPhasingDelayTimer = ManagerCenter.Timer.StartOneTimer(0.5f);
						awaiter = mainCityModule._switchPhasingDelayTimer.AwaitTimer().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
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
					mainCityModule._switchPhasingDelayTimer = 0u;
					result = true;
				}
				catch (OperationCanceledException)
				{
					result = false;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					result = false;
				}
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

	private uint _switchPhasingDelayTimer;

	public GameplayAreaType areaType => GameplayAreaType.MainCity;

	public MainCityController mainController { get; private set; }

	public int curRegionCid => mainController.regionCtrl.cfgRegion.Id;

	public TNavigationController navigationCtrl => mainController.regionCtrl.navigationCtrl;

	public bool isInMainCity => mainController != null;

	public bool isSceneReady
	{
		get
		{
			if (isInMainCity)
			{
				return mainController.isSceneReady;
			}
			return false;
		}
	}

	public bool isEntityUIHidden { get; private set; }

	public TCameraController cameraCtrl => mainController.regionCtrl.cameraCtrl;

	public int curDisplayTimeHour => GetCurDisplayTimeHour();

	public TEntityGroupCtrl entityGroupCtrl => mainController.regionCtrl.effectCtrl;

	public ISceneController sceneCtrl => mainController.regionCtrl.sceneCtrl;

	public TViewEntity interactFocusEntity => mainController.regionCtrl.gamepadCtrl.indicateEntity;

	public int playerMapRoom => mainController.regionCtrl.mapRoomCtrl.playerRoomId;

	public static CNetMainCity NetCore => Singleton<MainCityModule>.Instance;

	private MainCityModule()
	{
	}

	public CfgScene InitDataOfScene(object userData)
	{
		int item = GetKeyDataOfUserData(userData).Item1;
		CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(item);
		return TableCenter.scene.Get(cfgRegionInstance.SceneId);
	}

	public async UniTask OnEnter(object userData)
	{
		GameRenderLOD.Instance.SetSceneToneShapeEnable(enable: false);
		mainController = new MainCityController();
		var (regionCid, portalMcid) = GetKeyDataOfUserData(userData);
		await mainController.Enter(regionCid, portalMcid);
	}

	private (int, int) GetKeyDataOfUserData(object userData)
	{
		EnterMainCityData enterMainCityData = userData as EnterMainCityData;
		int item = ((enterMainCityData == null || enterMainCityData.regionCid == 0) ? 2 : enterMainCityData.regionCid);
		int item2 = enterMainCityData?.portalMcid ?? 0;
		return (item, item2);
	}

	public void OnLeave()
	{
		GameRenderLOD.Instance.SetSceneToneShapeEnable(enable: true);
		ClearSwitchPhasingDelayTimer();
		Singleton<StoryManager>.Instance.ForceShutDownSync();
		mainController.Dispose();
		mainController = null;
		Singleton<CBattleLogicModule>.Instance.ShutdownLocalBattle();
		Singleton<CLevelLogicModule>.Instance.ShutdownLocalLevelService();
		Singleton<BattleManager>.Instance.ShutDown();
		Singleton<UniAnimModule>.Instance.Dispose();
		ManagerCenter.UI.CloseAllWindow();
		Singleton<PuzzleAdvModule>.Instance.Dispose();
	}

	public TViewEntity GetPlayerAvatarEntity()
	{
		if (!isSceneReady)
		{
			return null;
		}
		return mainController.regionCtrl.entityCtrl.playerAvatarEntity;
	}

	public TViewEntity GetEntityByMcid(int id)
	{
		if (!isSceneReady)
		{
			return null;
		}
		return mainController.regionCtrl.entityCtrl.GetEntityByMcid(id);
	}

	public TViewEntity GetEntityById(int id)
	{
		if (!isSceneReady)
		{
			return null;
		}
		return mainController.regionCtrl.entityCtrl.GetEntityById(id);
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
			foreach (MainCityBaseEntity value in mainController.regionCtrl.entityCtrl.entities.Values)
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
		Rect rectRangeV = GameMathUtil.GetRectRangeV2(mainController.regionCtrl.entityCtrl.playerAvatarEntity.transform.position, radius);
		List<MainCityBaseEntity> list = ListPool<MainCityBaseEntity>.Get();
		mainController.regionCtrl.entityCtrl.QTQueryObjects(list, rectRangeV);
		foreach (MainCityBaseEntity item in list)
		{
			entities.Add(item);
		}
		ListPool<MainCityBaseEntity>.Put(list);
	}

	public bool IsPlayerMoving()
	{
		if (!isSceneReady)
		{
			return false;
		}
		return mainController.regionCtrl.gamepadCtrl.isMoving;
	}

	public TViewEntity GetTrackingEntity()
	{
		if (!isSceneReady)
		{
			return null;
		}
		MainCityEntityCtrl entityCtrl = mainController.regionCtrl.entityCtrl;
		if (entityCtrl == null)
		{
			return null;
		}
		if (entityCtrl.manualTrackingEntity == 0)
		{
			return null;
		}
		return GetEntityById(entityCtrl.manualTrackingEntity);
	}

	public UniTask MarkTrackingEntity(int entityId)
	{
		if (!isSceneReady)
		{
			return UniTask.CompletedTask;
		}
		return mainController.MarkTrackingEntity(entityId);
	}

	public async UniTask TeleportToRegion(int regionCid, int portalMcid)
	{
		if (isSceneReady)
		{
			MainCityRegionCtrl regionCtrl = mainController.regionCtrl;
			if (regionCid == regionCtrl.cfgRegion.Id)
			{
				TeleportInRegion(portalMcid, Vector3.zero);
			}
			else
			{
				await mainController.SwitchRegion(regionCid, portalMcid);
			}
		}
	}

	private void TeleportInRegion(int portalMcid, Vector3 offset)
	{
		MainCityEntityCtrl entityCtrl = mainController.regionCtrl.entityCtrl;
		MainCityBaseEntity entityByMcid = entityCtrl.GetEntityByMcid(portalMcid);
		if (entityByMcid == null)
		{
			LogGame.LogError($"找不到传送点实体。id：{portalMcid}");
			return;
		}
		MainCityPlayerAvatarEntity playerAvatarEntity = entityCtrl.playerAvatarEntity;
		Vector3 position = entityByMcid.transform.position + offset;
		playerAvatarEntity.Teleport(position);
		playerAvatarEntity.transform.rotation = entityByMcid.transform.rotation;
		mainController.regionCtrl.cameraCtrl.SetCameraRotationY(entityByMcid.transform.rotation.eulerAngles.y);
	}

	[AsyncStateMachine(typeof(_003CSwitchPhasing_003Ed__46))]
	public UniTask<bool> SwitchPhasing(GameScenePhasing phasing, Vector3 mainPhasingPos = default(Vector3), float rotationY = 0f)
	{
		_003CSwitchPhasing_003Ed__46 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.phasing = phasing;
		stateMachine.mainPhasingPos = mainPhasingPos;
		stateMachine.rotationY = rotationY;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void ClearSwitchPhasingDelayTimer()
	{
		if (_switchPhasingDelayTimer != 0)
		{
			_switchPhasingDelayTimer.StopTimer();
			_switchPhasingDelayTimer = 0u;
		}
	}

	public UniTask ChangeDisplayTime(int hourBefore, int hour24)
	{
		if (!isSceneReady)
		{
			return UniTask.CompletedTask;
		}
		return mainController.regionCtrl.sceneCtrl.ChangeSceneRenderTime(hourBefore, hour24);
	}

	public (bool, int) CheckCondition(int conditionCid, TViewEntity interactingEntity)
	{
		if (interactingEntity != null && !(interactingEntity is MainCityBaseEntity))
		{
			LogGame.LogError("参数interactingEntity不是当前模块的类型（MainCityBaseEntity）");
			return (false, 0);
		}
		ConditionBlackboard conditionBlackboard = ClassPool<ConditionBlackboard>.Get();
		conditionBlackboard.enviroment = mainController.regionCtrl;
		conditionBlackboard.curPlayer = mainController.playerData;
		conditionBlackboard.curEntity = (MainCityBaseEntity)interactingEntity;
		(bool, int) result = Singleton<ConditionModule>.Instance.Check(conditionCid, conditionBlackboard);
		ClassPool<ConditionBlackboard>.Put(conditionBlackboard);
		return result;
	}

	public async UniTask SetEntityUIVisible(bool isVisible)
	{
		if (mainController?.regionCtrl != null)
		{
			isEntityUIHidden = !isVisible;
			while (mainController.regionCtrl.isShowingSceneAndUI)
			{
				await UniTask.Yield();
			}
			await mainController.regionCtrl.SetEntityUIVisible(isVisible);
		}
	}

	public UniTask PrepareMiniGame()
	{
		return mainController.regionCtrl.PrepareMiniGame();
	}

	public UniTask RecoverSceneAfterMiniGame(Vector3 mainPos, float rotationY)
	{
		return mainController.regionCtrl.RecoverSceneAfterMiniGame(mainPos, rotationY);
	}

	private int GetCurDisplayTimeHour()
	{
		int recoredHour = Singleton<QuestDisplayModule>.Instance.recoredHour;
		if (recoredHour != -1)
		{
			return recoredHour;
		}
		return GameDataCenter.ClientDisplayTime.Hour;
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		MainCityData mainCityData = MainCityData.Create(playerPOD.mainCityPOD);
		GameDataCenter.PlayerData.mainCityData = mainCityData;
	}

	public void ClearModule()
	{
	}

	ISession CNetMainCity.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	private void UpdateNpcDataInDataCenter(int regionCid, MainCityNpcPOD npcPOD)
	{
		if (GameDataCenter.PlayerData.mainCityData.regions.TryGetValue(regionCid, out var value))
		{
			if (value.npcs.TryGetValue(npcPOD.id, out var value2))
			{
				value2.Init(npcPOD);
				return;
			}
			value2 = new MainCityNpcData();
			value2.Init(npcPOD);
			value.npcs.Add(value2.id, value2);
		}
	}

	void CNetMainCity.SC_notifyWeather(ISession session, int weatherCid)
	{
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		GameDataCenter.PlayerData.mainCityData.regions.get_Item(curSceneArea.curRegionCid).weatherCid = weatherCid;
	}

	void CNetMainCity.SC_notifyNpcUpdate(ISession session, int regionCid, MainCityNpcPOD npcPOD, int excutionId)
	{
		UpdateNpcDataInDataCenter(regionCid, npcPOD);
		(mainController?.regionCtrl)?.entityCtrl.UpdateEntity(regionCid, npcPOD.id, excutionId);
	}

	void CNetMainCity.SC_notifyNpcDrop(ISession session, int regionCid, int entityId, List<ItemShowPOD> items, int excutionId)
	{
		if (!isInMainCity || regionCid != mainController.regionCtrl.dynRegion.cfgRegion.Id)
		{
			return;
		}
		mainController.regionCtrl.entityCtrl.ShowEntityDrop(entityId, items).Forget();
		if (items == null)
		{
			return;
		}
		foreach (ItemShowPOD item in items)
		{
			PODPool<ItemShowPOD>.Put(item);
		}
		items.Clear();
	}

	void CNetMainCity.SC_notifyExecution(ISession session, int regionCid, int entityId, int executionId)
	{
		if (!isInMainCity)
		{
			return;
		}
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		if (curSceneArea == null || regionCid != curSceneArea.curRegionCid)
		{
			return;
		}
		BaseNonLevelExecution baseNonLevelExecution = MainCityServiceFactory.CreateExecution(TableCenter.nonLevelExecution.Get(executionId));
		if (baseNonLevelExecution == null)
		{
			return;
		}
		MainCityBaseEntity mainCityBaseEntity = null;
		if (entityId != 0)
		{
			mainCityBaseEntity = Singleton<MainCityModule>.Instance.GetEntityById(entityId) as MainCityBaseEntity;
			if (mainCityBaseEntity == null)
			{
				LogGame.LogError($"SC_notifyExecution Error. 根据entityId:{entityId}找不到实体。");
			}
		}
		baseNonLevelExecution.InitHost(mainCityBaseEntity);
		baseNonLevelExecution.Execute();
		if (baseNonLevelExecution.autoRelease)
		{
			MainCityServiceFactory.ReleaseExecution(baseNonLevelExecution);
		}
	}
}
