using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class InteractHandleStateComponent : BaseComponent
{
	[DontSerialize]
	private InteractHandleStateComponent_HandleStateId_OnRepNotify _OnRep_HandleStateId;

	[DontSerialize]
	private InteractHandleStateComponent_WaitInputList_OnRepNotify _OnRep_WaitInputList;

	[DontSerialize]
	private InteractHandleStateComponent_FillItemList_OnRepNotify _OnRep_FillItemList;

	[ValueChangeNotify]
	public int HandleStateId = -1;

	public int CurHandleOverCount;

	public float LastHandleOverTime;

	public uint LastHandleSuccessEntityId;

	public float CurHandleCd;

	[ValueChangeNotify]
	public VersionList<uint> WaitInputList = new VersionList<uint>();

	[ValueChangeNotify]
	public VersionList<int> FillItemList = new VersionList<int>();

	public uint EnterStateFrame;

	public float EnterStateTime = -1f;

	[DontSerialize]
	public int TimeChangeTargetState = -1;

	[DontSerialize]
	public float TimeChangeTotalTime = -1f;

	[DontSerialize]
	public bool SendBoundaryTeamMsg;

	[DontSerialize]
	public bool SendHandleSuccessMsg;

	[DontSerialize]
	public HashSet<uint> CurHandlingCollectorSet = new HashSet<uint>();

	[DontSerialize]
	public Dictionary<uint, uint> CurHandlingPlayerDic = new Dictionary<uint, uint>();

	[DontSerialize]
	public HashSet<uint> HandledEntitySet = new HashSet<uint>();

	[DontSerialize]
	public Dictionary<uint, float> HandlingTimeRecord = new Dictionary<uint, float>();

	[DontSerialize]
	public List<int> HandlePlayerItemRequiredList = new List<int>();

	[DontSerialize]
	public List<int> HandleTeamItemRequiredList = new List<int>();

	[DontSerialize]
	public List<int> HandlePlayerPassiveRequiredList;

	[DontSerialize]
	public int HandleTeamScoreRequired;

	[DontSerialize]
	public int HandleTeamScoreTipsId;

	[DontSerialize]
	public int SpecialPropMask;

	[DontSerialize]
	public List<int> EnterAddPassiveSkillGroupList;

	[DontSerialize]
	public List<int> ExitRemovePassiveSkillGroupList;

	[DontSerialize]
	public List<int> EnterAddPassiveSkillGroupList_Team;

	[DontSerialize]
	public List<int> ExitRemovePassiveSkillGroupList_Team;

	[DontSerialize]
	public List<int> EnterAddPassiveSkillGroupList_Enemy;

	[DontSerialize]
	public List<int> ExitRemovePassiveSkillGroupList_Enemy;

	[DontSerialize]
	public GamePlayTagContainerCfg MaskBuffTagContainer;

	[DontSerialize]
	public List<int> NextEnterAddPassiveSkillGroupList;

	[DontSerialize]
	public List<int> NextEnterAddPassiveSkillGroupList_Team;

	[DontSerialize]
	public List<int> NextEnterAddPassiveSkillGroupList_Enemy;

	[DontSerialize]
	public GamePlayTagContainerCfg NextMaskBuffTagContainer;

	[DontSerialize]
	public VersionList<InteractMultiHandleData> HandlingTeamList = new VersionList<InteractMultiHandleData>();

	[DontSerialize]
	public InteractMultiHandleData FinalHandlingTeam;

	public InteractHandleStateComponent_HandleStateId_OnRepNotify OnRep_HandleStateId
	{
		get
		{
			if (_OnRep_HandleStateId == null)
			{
				_OnRep_HandleStateId = new InteractHandleStateComponent_HandleStateId_OnRepNotify();
			}
			return _OnRep_HandleStateId;
		}
	}

	public bool Has_OnRep_HandleStateId => _OnRep_HandleStateId != null;

	public InteractHandleStateComponent_WaitInputList_OnRepNotify OnRep_WaitInputList
	{
		get
		{
			if (_OnRep_WaitInputList == null)
			{
				_OnRep_WaitInputList = new InteractHandleStateComponent_WaitInputList_OnRepNotify();
			}
			return _OnRep_WaitInputList;
		}
	}

	public bool Has_OnRep_WaitInputList => _OnRep_WaitInputList != null;

	public InteractHandleStateComponent_FillItemList_OnRepNotify OnRep_FillItemList
	{
		get
		{
			if (_OnRep_FillItemList == null)
			{
				_OnRep_FillItemList = new InteractHandleStateComponent_FillItemList_OnRepNotify();
			}
			return _OnRep_FillItemList;
		}
	}

	public bool Has_OnRep_FillItemList => _OnRep_FillItemList != null;

	public void SetAndSimulateOnRepHandleStateId(World world, int newValue)
	{
		OnRep_HandleStateId.SaveOldValueParam(HandleStateId);
		OnRep_HandleStateId.SaveNewValueParam(newValue);
		HandleStateId = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_HandleStateId);
	}

	public void SetAndSimulateOnRepWaitInputList(World world, VersionList<uint> newValue)
	{
		OnRep_WaitInputList.SaveOldValueParam(WaitInputList);
		OnRep_WaitInputList.SaveNewValueParam(newValue);
		WaitInputList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_WaitInputList);
	}

	public void SetAndSimulateOnRepFillItemList(World world, VersionList<int> newValue)
	{
		OnRep_FillItemList.SaveOldValueParam(FillItemList);
		OnRep_FillItemList.SaveNewValueParam(newValue);
		FillItemList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_FillItemList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_HandleStateId?.Reset();
		_OnRep_WaitInputList?.Reset();
		_OnRep_FillItemList?.Reset();
	}

	public bool AddHandlingCollector(World _world, uint _roleEntityId)
	{
		if (_world == null)
		{
			return false;
		}
		Entity entity = _world.GetEntity(_roleEntityId);
		if (entity == null)
		{
			return false;
		}
		if (!CurHandlingCollectorSet.Add(_roleEntityId))
		{
			return false;
		}
		if (PawnUtil.IsRole(entity))
		{
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(_world, entity);
			if (playerEntityByRole == null)
			{
				return false;
			}
			if (CurHandlingPlayerDic.ContainsKey(playerEntityByRole.ID))
			{
				return true;
			}
			CurHandlingPlayerDic.Add(playerEntityByRole.ID, _roleEntityId);
			return true;
		}
		return true;
	}

	public bool RemoveHandlingCollector(World _world, uint _roleEntityId)
	{
		if (_world == null)
		{
			return false;
		}
		Entity entity = _world.GetEntity(_roleEntityId);
		if (entity == null)
		{
			return false;
		}
		if (PawnUtil.IsRole(entity))
		{
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(_world, entity);
			if (playerEntityByRole == null)
			{
				return false;
			}
			if (!CurHandlingPlayerDic.TryGetValue(playerEntityByRole.ID, out var value))
			{
				return false;
			}
			CurHandlingPlayerDic.Remove(playerEntityByRole.ID);
			return CurHandlingCollectorSet.Remove(value);
		}
		return CurHandlingCollectorSet.Remove(_roleEntityId);
	}

	public bool CheckContainsCurHandlingCollector(World _world, uint _collectorId)
	{
		if (_world == null)
		{
			return false;
		}
		return CheckContainsCurHandlingCollector(_world, _world.GetEntity(_collectorId));
	}

	public bool CheckContainsCurHandlingCollector(World _world, Entity _collector)
	{
		if (_collector == null)
		{
			return false;
		}
		if (!PawnUtil.IsRole(_collector))
		{
			return CurHandlingCollectorSet.Contains(_collector.ID);
		}
		Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(_world, _collector);
		if (playerEntityByRole == null)
		{
			return false;
		}
		return CurHandlingPlayerDic.ContainsKey(playerEntityByRole.ID);
	}

	public void SetNextMaskBuffTagContainer(World _world, List<int> _tagList)
	{
		GamePlayTagContainerCfg oneObject = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		oneObject.AddTagListToContainer(_world, _tagList);
		NextMaskBuffTagContainer = oneObject;
	}

	public void ClearMaskBuffTagContainer()
	{
		bool flag = MaskBuffTagContainer == NextMaskBuffTagContainer;
		if (MaskBuffTagContainer != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref MaskBuffTagContainer);
			MaskBuffTagContainer = null;
		}
		if (flag)
		{
			NextMaskBuffTagContainer = null;
		}
		else if (NextMaskBuffTagContainer != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref NextMaskBuffTagContainer);
			NextMaskBuffTagContainer = null;
		}
	}

	public override void OnReset()
	{
		ClearMaskBuffTagContainer();
		HandlingTimeRecord.Clear();
		CurHandlingCollectorSet.Clear();
		CurHandlingPlayerDic.Clear();
		HandledEntitySet.Clear();
		WaitInputList.Clear();
		HandlePlayerItemRequiredList.Clear();
		HandleTeamItemRequiredList.Clear();
		FillItemList.Clear();
		HandlePlayerPassiveRequiredList = null;
		EnterAddPassiveSkillGroupList = null;
		NextEnterAddPassiveSkillGroupList = null;
		ExitRemovePassiveSkillGroupList = null;
		EnterAddPassiveSkillGroupList_Team = null;
		NextEnterAddPassiveSkillGroupList_Team = null;
		ExitRemovePassiveSkillGroupList_Team = null;
		EnterAddPassiveSkillGroupList_Enemy = null;
		NextEnterAddPassiveSkillGroupList_Enemy = null;
		ExitRemovePassiveSkillGroupList_Enemy = null;
		HandlingTeamList.Clear();
		FinalHandlingTeam = default;
		SendBoundaryTeamMsg = false;
		SendHandleSuccessMsg = false;
		HandleStateId = -1;
		CurHandleOverCount = 0;
		LastHandleOverTime = 0f;
		LastHandleSuccessEntityId = 0u;
		CurHandleCd = 0f;
		TimeChangeTargetState = -1;
		EnterStateTime = -1f;
		EnterStateFrame = 0u;
		TimeChangeTotalTime = -1f;
		HandleTeamScoreRequired = 0;
		HandleTeamScoreTipsId = 0;
		SpecialPropMask = 0;
	}
}
