#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class CGameFace_Client : BaseGameFace
{
	public BaseGameFace mGameFace { get; set; }

	public BaseGame mBaseGame { get; set; }

	public uint curIDMS { get; private set; }

	public uint curExtendModeID { get; private set; }

	public CGameFace_Client(World world, GameFaceParams faceParams)
		: base(world, GameFaceType.GameFace_Client, faceParams)
	{
		curIDMS = faceParams.battleMapID;
		curExtendModeID = faceParams.extendModeID;
	}

	public CGameFace_Client(World world, GameFaceType gameFaceType, GameFaceParams faceParams)
		: base(world, gameFaceType, faceParams)
	{
		curIDMS = faceParams.battleMapID;
		curExtendModeID = faceParams.extendModeID;
	}

	public override void AfterInitialize(bool firstInit)
	{
		Debug.LogWarning("[[Loading] CGameFace_Client start load level scene");
		base.AfterInitialize(firstInit);
		CustomGamePlay.EntityUtil.TryAddSingletonTagEnumExtendFlag(_world, SingletonTagEnumExtend.LoadSceneTag);
	}

	public override void InitListener_Client()
	{
		base.InitListener_Client();
		WarmUpEntities();
		InitListener_Level();
	}

	public override void RemoveListener_Client()
	{
		base.RemoveListener_Client();
		RemoveListener_Level();
	}

	protected virtual void InitListener_Level()
	{
		AirBoxComponent singletonComponent = _world.GetSingletonComponent<AirBoxComponent>(createNew: false);
		if (singletonComponent != null)
		{
			singletonComponent.OnRep_OpenedDynamicAirBoxGroups.AddOnRepListener(OnDynamicAirBoxChanged);
			OnDynamicAirBoxChanged(singletonComponent.OpenedDynamicAirBoxGroups, singletonComponent.OpenedDynamicAirBoxGroups);
		}
		_world.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false)?.OnRep_LifeCountChangeList.AddOnRepListener(OnLifeCountListChange);
		_world.GetSingletonComponent<GameFaceTipsDataComponent>(createNew: false)?.OnRep_TipsList.AddOnRepListener(OnTipsDataListChange);
		_world.GetSingletonComponent<SingletonMonsDeadNotifyComponent>(createNew: false)?.OnRep_KillNotifyInfos.AddOnRepListener(OnMonsDeadNotify);
		_world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false)?.OnRep_CurrentMatchPhase.AddOnRepListener(OnMatchPhaseChange);
	}

	protected virtual void RemoveListener_Level()
	{
		_world.GetSingletonComponent<AirBoxComponent>(createNew: false)?.OnRep_OpenedDynamicAirBoxGroups.RemoveOnRepListener(OnDynamicAirBoxChanged);
		_world.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false)?.OnRep_LifeCountChangeList.RemoveOnRepListener(OnLifeCountListChange);
		_world.GetSingletonComponent<GameFaceTipsDataComponent>(createNew: false)?.OnRep_TipsList.RemoveOnRepListener(OnTipsDataListChange);
		_world.GetSingletonComponent<SingletonMonsDeadNotifyComponent>(createNew: false)?.OnRep_KillNotifyInfos.RemoveOnRepListener(OnMonsDeadNotify);
		_world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false)?.OnRep_CurrentMatchPhase.RemoveOnRepListener(OnMatchPhaseChange);
	}

	private void OnDynamicAirBoxChanged(VersionList<int> _oldvalue, VersionList<int> _newvalue)
	{
		Log.Publish($"[LevelProcess][AirBox]CGameFace_Client OnDynamicAirBoxChanged _oldvalue : {_oldvalue.Count} _newvalue : {_newvalue.Count}");
		ClientAirBoxService clientAirBoxService = _world.GetService<IAirBoxService>("AirBoxService") as ClientAirBoxService;
		clientAirBoxService.CheckAirBoxOriginalRecordInited(_world);
		clientAirBoxService.CloseAll(_world);
		AirBoxComponent singletonComponent = _world.GetSingletonComponent<AirBoxComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		if (singletonComponent.FixedAirBoxOpened)
		{
			clientAirBoxService.OpenFixedAirBox(_world);
		}
		foreach (int openedDynamicAirBoxGroup in singletonComponent.OpenedDynamicAirBoxGroups)
		{
			if (clientAirBoxService.OpenDynamicAirBox(_world, openedDynamicAirBoxGroup))
			{
				continue;
			}
			foreach (ForceAirBoxData forceAirBoxData in singletonComponent.ForceAirBoxDataList)
			{
				clientAirBoxService.OpenForceDynamicAirBox(_world, forceAirBoxData);
			}
		}
	}

	private void OnLifeCountListChange(VersionList<InteractLifeCountData> oldvalue, VersionList<InteractLifeCountData> newvalue)
	{
		InteractLifeCountSingleComponent singletonComponent = _world.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		Dictionary<uint, InteractLifeCountData> allLifeCountDataDic = singletonComponent.GetAllLifeCountDataDic();
		allLifeCountDataDic.Clear();
		foreach (InteractLifeCountData lifeCountChange in singletonComponent.LifeCountChangeList)
		{
			allLifeCountDataDic.Add(lifeCountChange.EntityId, lifeCountChange);
		}
	}

	private void OnTipsDataListChange(VersionList<uint> oldvalue, VersionList<uint> newvalue)
	{
		HashSet<uint> hashSet = CollectionPool<HashSet<uint>, uint>.Get();
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		for (int i = 0; i < oldvalue.Count; i += 3)
		{
			hashSet.Add(oldvalue.get_Item(i));
		}
		for (int j = 0; j < newvalue.Count; j += 3)
		{
			if (!hashSet.Remove(newvalue.get_Item(j)))
			{
				list.Add(newvalue.get_Item(j));
				list.Add(newvalue.get_Item(j + 1));
				list.Add(newvalue.get_Item(j + 2));
			}
		}
		foreach (uint item in hashSet)
		{
			MonoSingleton<UIViewManager>.Instance.CloseBroadCast((int)item);
		}
		for (int k = 0; k < list.Count; k += 3)
		{
			BroadcastParamData data = new BroadcastParamData
			{
				tipsConfigId = (int)list.get_Item(k),
				uiParam1 = list.get_Item(k + 1),
				iParam1 = (int)list.get_Item(k + 2)
			};
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(data);
		}
	}

	private void OnMonsDeadNotify(VersionList<FKillNotifyInfo> oldvalue, VersionList<FKillNotifyInfo> newvalue)
	{
		foreach (FKillNotifyInfo item in newvalue)
		{
			Entity entity = _world.GetEntity(item.TargetEntityID);
			if (entity != null && !PawnUtil.IsDead(entity))
			{
				CombatActorMonster combatActor = PawnUtil.GetCombatActor<CombatActorMonster>(entity);
				if (combatActor != null)
				{
					BattleKillNotifyKeyMsg obj = CommonObjectPool.Instance().GetOneObject<BattleKillNotifyKeyMsg>();
					obj.KillNotifyInfo = item;
					combatActor.Killed_Client(obj);
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
			}
		}
	}

	private void OnMatchPhaseChange(EGameMatchPhase oldvalue, EGameMatchPhase newvalue)
	{
	}

	public void ResetIDMS(uint idMS, uint extendModeID)
	{
		curIDMS = idMS;
		curExtendModeID = extendModeID;
	}

	protected virtual void WarmUpEntities()
	{
	}

	protected override void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		base.OnRegisterClientShareSystemsCommon(gameMode);
		AddMatchPhaseSystem(new ClientCommonRoundPrepareSystem(), EGameMatchPhaseExtend.kMatchPhaseRoundPrepare);
	}
}
