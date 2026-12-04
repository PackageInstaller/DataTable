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
using IQIGame.Onigao.Logic;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using RecastUnity;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayController : TController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareLocalLevel_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LevelPlayController> _003C_003Et__builder;

		public LevelPlayController _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayController CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			LevelPlayController result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals5.isLocal = true;
					awaiter = CS_0024_003C_003E8__locals5.LoadLocalModelConfig().GetAwaiter();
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
				if (!awaiter.GetResult())
				{
					result = null;
				}
				else
				{
					LogicHelper.GetLevelRegionPackConfig = (int regionCid) => (!CS_0024_003C_003E8__locals5.gameplayConfigsForLocal.TryGetValue(regionCid, out var value)) ? null : value;
					LogicHelper.InitNavMesh = (int regionCid) => CS_0024_003C_003E8__locals5.navFilesForLocal.TryGetValue(regionCid, out var value) ? RecastDll.RecastLoad(regionCid, value, value.Length, isTileCache: true) : IntPtr.Zero;
					LogicHelper.CleanNavMeshScenePtr = (IntPtr intPtr) =>
					{
						RecastDll.RecastClear(intPtr);
					};
					result = CS_0024_003C_003E8__locals5;
				}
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public ResLoader resloader;

		public Dictionary<int, LevelRegionPackConfig> packConfigMap;

		public Dictionary<int, byte[]> navConfigMap;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLocalModelConfig_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LevelPlayController _003C_003E4__this;

		private _003C_003Ec__DisplayClass69_0 _003C_003E8__1;

		private Dictionary<int, CfgRegionInstance> _003CcfgRegionsMap_003E5__2;

		private List<UniTask> _003Ctasks_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayController levelPlayController = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass69_0();
					_003CcfgRegionsMap_003E5__2 = new Dictionary<int, CfgRegionInstance>();
					IEnumerator<int> enumerator = levelPlayController.cfgLevel.Regions.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(current);
							if (cfgRegionInstance != null)
							{
								_003CcfgRegionsMap_003E5__2.Add(current, cfgRegionInstance);
								continue;
							}
							LogGame.LogError($"Cfg RegionInstance is null,levelId[{levelPlayController.cfgLevel}] regionId[{current}]");
							result = false;
							goto end_IL_000e;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003Ctasks_003E5__3 = ListPool<UniTask>.Get();
					_003C_003E8__1.resloader = ResLoader.Create();
					_003C_003E8__1.packConfigMap = new Dictionary<int, LevelRegionPackConfig>();
					_003C_003E8__1.navConfigMap = new Dictionary<int, byte[]>();
					Dictionary<int, CfgRegionInstance>.Enumerator enumerator2 = _003CcfgRegionsMap_003E5__2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<int, CfgRegionInstance> current2 = enumerator2.Current;
							_003C_003Ec__DisplayClass69_0 obj = _003C_003E8__1;
							int regionId = current2.Key;
							CfgRegionInstance cfg = current2.Value;
							_003Ctasks_003E5__3.Add(UniTask.Create(async () =>
							{
								LevelRegionPackConfig levelRegionPackConfig = await LevelPlayUtil.LoadRegionCfg(cfg, obj.resloader);
								if (levelRegionPackConfig != null)
								{
									obj.packConfigMap.Add(regionId, levelRegionPackConfig);
								}
							}));
							_003Ctasks_003E5__3.Add(UniTask.Create(async () =>
							{
								string navMeshCfg = PathConstant.GetNavMeshCfg(TableCenter.scene.Get(cfg.SceneId).NavMesh);
								TextAsset textAsset = await obj.resloader.LoadABAssetAwait<TextAsset>(navMeshCfg);
								if (textAsset == null)
								{
									LogGame.LogError("Load NavMesh failed");
								}
								else
								{
									obj.navConfigMap.Add(regionId, textAsset.bytes);
								}
							}));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					awaiter = UniTask.WhenAll(_003Ctasks_003E5__3).GetAwaiter();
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
				_003C_003E8__1.resloader.Put2Pool();
				ListPool<UniTask>.Put(_003Ctasks_003E5__3);
				if (_003C_003E8__1.packConfigMap.Count != _003CcfgRegionsMap_003E5__2.Count || _003C_003E8__1.navConfigMap.Count != _003CcfgRegionsMap_003E5__2.Count)
				{
					result = false;
				}
				else
				{
					levelPlayController.gameplayConfigsForLocal = _003C_003E8__1.packConfigMap;
					levelPlayController.navFilesForLocal = _003C_003E8__1.navConfigMap;
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CcfgRegionsMap_003E5__2 = null;
				_003Ctasks_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CcfgRegionsMap_003E5__2 = null;
			_003Ctasks_003E5__3 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchPhasing_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Vector3 mainPos;

		public GameScenePhasing phasing;

		public float rotationY;

		public LevelPlayController _003C_003E4__this;

		private UniTask<CNetLevelLogic.SwitchPhasingResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayController levelPlayController = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<CNetLevelLogic.SwitchPhasingResultData>.Awaiter awaiter;
				if (num != 0)
				{
					IQIGame.Onigao.Framework.Vector3Int vector3Int = GameMathUtil.UnityPos2LogicPosInt(mainPos);
					awaiter = CLevelLogicModule.NetCore.CS_SwitchPhasing(phasing, vector3Int.x, vector3Int.y, vector3Int.z, rotationY).GetAwaiter();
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
				if (!awaiter.GetResult().IsSuccess)
				{
					result = false;
				}
				else
				{
					LevelCharacterEntity mainCharacter = levelPlayController.regionCtrl.entityCtrl.GetMainCharacter();
					DynLevelHeroEntity dynEntity = mainCharacter.dynEntity;
					dynEntity.gameScenePhasing = phasing;
					if (mainPos != default(Vector3) && rotationY != 0f)
					{
						Vector3 euler = GameMathUtil.IntEulerToVector3(dynEntity.dirEuler);
						euler.y = rotationY;
						dynEntity.ClientSetDir(GameMathUtil.Euler2Int(euler));
						mainCharacter.transform.rotation = Quaternion.Euler(euler);
					}
					result = true;
				}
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

	private bool _isMarkingEntity;

	private Queue<int> _waitingMarkingEntity = new Queue<int>();

	public LevelPlayRegionController regionCtrl { get; private set; }

	public CfgLevel cfgLevel { get; private set; }

	public bool isLocal { get; private set; }

	public long levelId { get; private set; }

	public DynLevelPlayer levelPlayer { get; private set; }

	public Dictionary<long, DynLevelPlayer> players { get; private set; } = new Dictionary<long, DynLevelPlayer>();

	public Dictionary<int, int> levelParams { get; private set; }

	public int customTimeHour { get; private set; } = -1;

	public int curTimeHour
	{
		get
		{
			if (customTimeHour == -1)
			{
				if (regionCtrl.cfgRegionPack.cfgScene.DefaultTime == -1)
				{
					if (Singleton<QuestDisplayModule>.Instance.recoredHour == -1)
					{
						return GameDataCenter.ClientDisplayTime.Hour;
					}
					return Singleton<QuestDisplayModule>.Instance.recoredHour;
				}
				return regionCtrl.cfgRegionPack.cfgScene.DefaultTime;
			}
			return customTimeHour;
		}
	}

	public LevelPermanentResource permanentResource { get; private set; }

	public Dictionary<int, LevelRegionPackConfig> gameplayConfigsForLocal { get; private set; }

	public Dictionary<int, byte[]> navFilesForLocal { get; private set; }

	public bool isLevelPlayStarted { get; private set; }

	public bool isSceneReady
	{
		get
		{
			if (regionCtrl != null)
			{
				return regionCtrl.isSceneReady;
			}
			return false;
		}
	}

	public LevelOccupationAffectUI occupationAffectUI { get; set; }

	public bool InitLevelController(CfgLevel cfgLevel)
	{
		this.cfgLevel = cfgLevel;
		if (cfgLevel.Regions.Count <= 0)
		{
			LogGame.LogError("CfgLevel RegionInstance is null,levelId:" + cfgLevel.Id);
			return false;
		}
		ManagerCenter.MonoDriver.updateEvent += Update;
		MsgDispatcher.AddListener<EnterLevelPOD>(MsgEventType.Level_Enter, NotifyEnterLevel);
		MsgDispatcher.AddListener<LevelRegionPOD>(MsgEventType.Level_EnterRegion, NotifyEnterRegion);
		MsgDispatcher.AddListener<int, int>(MsgEventType.Level_NotifyLevelParamChange, NotifyLevelParamChange);
		MsgDispatcher.AddListener<int>(MsgEventType.Level_NotifyHeroFollowerChange, NotifyHeroFollowerChange);
		MsgDispatcher.AddListener<int>(MsgEventType.Level_NotifyLevelTimeShowChange, OnNotifyLevelTimeShowChange);
		return true;
	}

	[AsyncStateMachine(typeof(_003CPrepareLocalLevel_003Ed__59))]
	public UniTask<LevelPlayController> PrepareLocalLevel()
	{
		_003CPrepareLocalLevel_003Ed__59 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LevelPlayController>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void NotifyEnterLevel(EnterLevelPOD level)
	{
		AsyncNotifyEnterLevel(level).Forget();
	}

	private async UniTaskVoid AsyncNotifyEnterLevel(EnterLevelPOD levelPOD)
	{
		if (levelPOD.cid != cfgLevel.Id)
		{
			throw new Exception("levelPOD.cid != cfgLevel.Id");
		}
		Singleton<Level2SysMsgSyncManager>.Instance.Switch(Level2SysMsgSyncManager.SyncArea.Level);
		LevelRegionPOD regionPOD = levelPOD.region;
		int cid = regionPOD.cid;
		levelPlayer = DynLevelPlayer.CreateByPOD(levelPOD.player, cid);
		players.Add(levelPlayer.id, levelPlayer);
		foreach (LevelOtherPlayerPOD otherPlayer in levelPOD.otherPlayers)
		{
			DynLevelPlayer dynLevelPlayer = DynLevelPlayer.CreateByPOD(otherPlayer, cid);
			players.Add(dynLevelPlayer.id, dynLevelPlayer);
		}
		levelId = levelPOD.id;
		levelParams = levelPOD.levelParams;
		customTimeHour = levelPOD.timeHour;
		permanentResource = new LevelPermanentResource();
		await permanentResource.LoadResource();
		await EnterRegion(regionPOD);
		Singleton<LevelPlayModule>.Instance.TryCompleteLevelSwitchTask();
	}

	public void OnLevelPlayStart()
	{
		isLevelPlayStarted = true;
	}

	private void NotifyEnterRegion(LevelRegionPOD regionPOD)
	{
		EnterRegion(regionPOD).Forget();
	}

	private async UniTask EnterRegion(LevelRegionPOD regionPOD)
	{
		LeaveRegion();
		regionCtrl = AddSubController<LevelPlayRegionController>();
		await regionCtrl.EnterRegion(regionPOD);
		await GameScenePlayUtil.RefreshEntityTrack();
		Singleton<LevelPlayModule>.Instance.CompleteChangeRegionTask(isOK: true);
	}

	private void LeaveRegion()
	{
		if (regionCtrl != null)
		{
			RemoveSubController(regionCtrl);
			regionCtrl = null;
		}
	}

	private void NotifyLevelParamChange(int key, int value)
	{
		levelParams.set_Item(key, value);
	}

	private void NotifyHeroFollowerChange(int id)
	{
		levelPlayer.ChangeFollower(id);
	}

	private void OnNotifyLevelTimeShowChange(int timeHour)
	{
		int oldTimeHour = curTimeHour;
		customTimeHour = timeHour;
		regionCtrl.sceneCtrl.ChangeSceneRenderTime(oldTimeHour, curTimeHour);
	}

	[AsyncStateMachine(typeof(_003CLoadLocalModelConfig_003Ed__69))]
	private UniTask<bool> LoadLocalModelConfig()
	{
		_003CLoadLocalModelConfig_003Ed__69 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void UpdateBattleSettlementInfo(BattleSettlementPOD settlementPOD)
	{
		levelPlayer.AddBattleSettlementData(BattleSettlementPodToData(settlementPOD));
		levelPlayer.UpdateHeroAttrBattleChange(settlementPOD.statisticsPOD.units);
	}

	private BattleSettlementData BattleSettlementPodToData(BattleSettlementPOD settlementPOD)
	{
		return new BattleSettlementData
		{
			resultType = settlementPOD.resultType,
			statisticsPods = settlementPOD.statisticsPOD.units
		};
	}

	public void ClearHeroBuff(long pid, long heroId, bool isForceClearAll)
	{
		if (players.TryGetValue(pid, out var value))
		{
			DynLevelHero value2;
			if (heroId == 0L)
			{
				value.buffHolder.Clear(isForceClearAll);
			}
			else if (value.formationHeroes.TryGetValue(heroId, out value2))
			{
				value2.buffHolder.Clear(isForceClearAll);
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.Level_ClearBuff, pid, heroId, isForceClearAll);
	}

	public void SyncHeroAttr(long pid, List<LevelHeroAttrSyncPOD> heroAttrs, AttrChangeReason reason)
	{
		if (players.TryGetValue(pid, out var value))
		{
			foreach (LevelHeroAttrSyncPOD heroAttr in heroAttrs)
			{
				if (value.formationHeroes.TryGetValue(heroAttr.id, out var value2))
				{
					int hp = value2.hp;
					int sp = value2.sp;
					value2.RefreshHpSp(heroAttr.hp, heroAttr.sp);
					if (value2.id == levelPlayer.leaderHeroId)
					{
						int arg = heroAttr.hp - hp;
						int arg2 = heroAttr.sp - sp;
						MsgDispatcher.Broadcast(MsgEventType.Level_LeaderHeroAddHpSp, value2.id, arg, arg2, reason);
					}
				}
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.Level_UpdateHeroHpSp);
	}

	public void RevivePlayer(long pid)
	{
		if (levelPlayer.id == pid)
		{
			regionCtrl.playerCharacterCtrl.QuitStandby(StandbyStateLockReason.TeamWipe);
			levelPlayer.OnRevive();
		}
		regionCtrl.entityCtrl.PlayRevive(pid);
	}

	[AsyncStateMachine(typeof(_003CSwitchPhasing_003Ed__75))]
	public UniTask<bool> SwitchPhasing(GameScenePhasing phasing, Vector3 mainPos = default(Vector3), float rotationY = 0f)
	{
		_003CSwitchPhasing_003Ed__75 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.phasing = phasing;
		stateMachine.mainPos = mainPos;
		stateMachine.rotationY = rotationY;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask MarkTrackingEntity(int entityId)
	{
		if (!isSceneReady)
		{
			return;
		}
		if (_isMarkingEntity)
		{
			_waitingMarkingEntity.Enqueue(entityId);
			return;
		}
		_isMarkingEntity = true;
		CNetLevelLogic.MarkTrackingEntityResultData markTrackingEntityResultData = await CLevelLogicModule.NetCore.CS_MarkTrackingEntity(entityId);
		if (markTrackingEntityResultData.IsCanceled)
		{
			_isMarkingEntity = false;
			return;
		}
		if (markTrackingEntityResultData.IsFail)
		{
			_isMarkingEntity = false;
			LogGame.LogError("标记跟踪实体失败，code：" + markTrackingEntityResultData.code);
			return;
		}
		levelPlayer.manualTrackingEntity = entityId;
		MsgDispatcher.Broadcast(MsgEventType.TrackEntityChanged, regionCtrl.levelRegion.cid, entityId);
		if (regionCtrl.entityCtrl.GetMainCharacter() == null)
		{
			_isMarkingEntity = false;
			LogGame.LogError("找不到玩家实体");
		}
		else
		{
			await GameScenePlayUtil.RefreshEntityTrack();
			_isMarkingEntity = false;
		}
	}

	public void Update(float deltaTime, float unscaledDeltaTime)
	{
		if (regionCtrl != null)
		{
			regionCtrl.Update(deltaTime);
		}
		if (!_isMarkingEntity && _waitingMarkingEntity.Count > 0)
		{
			int entityId = _waitingMarkingEntity.Dequeue();
			MarkTrackingEntity(entityId).Forget();
		}
	}

	public void BeforeLeaveLevel()
	{
		Singleton<Level2SysMsgSyncManager>.Instance.Switch(Level2SysMsgSyncManager.SyncArea.System);
	}

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<EnterLevelPOD>(MsgEventType.Level_Enter, NotifyEnterLevel);
		MsgDispatcher.RemoveListener<LevelRegionPOD>(MsgEventType.Level_EnterRegion, NotifyEnterRegion);
		MsgDispatcher.RemoveListener<int, int>(MsgEventType.Level_NotifyLevelParamChange, NotifyLevelParamChange);
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_NotifyHeroFollowerChange, NotifyHeroFollowerChange);
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_NotifyLevelTimeShowChange, OnNotifyLevelTimeShowChange);
		ManagerCenter.MonoDriver.updateEvent -= Update;
		LeaveRegion();
		permanentResource?.Dispose();
		permanentResource = null;
		levelPlayer = null;
		players.Clear();
		isLocal = false;
		cfgLevel = null;
		levelId = 0L;
		customTimeHour = -1;
		levelParams?.Clear();
		levelParams = null;
		isLevelPlayStarted = false;
		_waitingMarkingEntity.Clear();
		_isMarkingEntity = false;
	}
}
