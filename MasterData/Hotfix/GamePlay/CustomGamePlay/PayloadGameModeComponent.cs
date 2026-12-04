#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PayloadGameModeComponent : BaseComponent
{
	[DontSerialize]
	private PayloadGameModeComponent_HoldingTeamGroupId_OnRepNotify _OnRep_HoldingTeamGroupId;

	public uint PayloadEntityId;

	public uint ScoreEntityId_1;

	public uint ScoreEntityId_2;

	[DontSerialize]
	public HashSet<uint> InBoundarySet = new HashSet<uint>();

	public uint OwnedTeamGroupId;

	public uint HoldingTeamGroupId;

	[DontSerialize]
	public uint HoldingTeamGroupIdRend;

	[DontSerialize]
	public float3 HoldingDir;

	public uint CheckPointTriggerTeamGroupId;

	[DontSerialize]
	public bool[] CheckPointStateArray = new bool[2];

	public float CheckPointPauseEndTime = -1f;

	public int PayloadEntityCurSplineIndex;

	public int PayloadEntityNextSplineIndex;

	public float TargetMoveDis;

	public float CheckPointDis;

	public float InitMoveDis;

	public int team1Num;

	public int team2Num;

	[DontSerialize]
	public uint DurationFrame_1;

	[DontSerialize]
	public uint DurationFrame_2;

	[DontSerialize]
	public uint PushTimeStamp;

	public float MoveDis_1;

	public float MoveDis_2;

	[DontSerialize]
	public int BornIndex_1 = -1;

	[DontSerialize]
	public int BornIndex_2 = -1;

	[DontSerialize]
	private int CheckIndex_1 = -1;

	[DontSerialize]
	private int CheckIndex_2 = -1;

	[DontSerialize]
	private int TargetIndex_1 = -1;

	[DontSerialize]
	private int TargetIndex_2 = -1;

	[DontSerialize]
	public float RobotDis;

	[DontSerialize]
	private PayloadInitDataComponent mInitDataCom;

	public PayloadGameModeComponent_HoldingTeamGroupId_OnRepNotify OnRep_HoldingTeamGroupId
	{
		get
		{
			if (_OnRep_HoldingTeamGroupId == null)
			{
				_OnRep_HoldingTeamGroupId = new PayloadGameModeComponent_HoldingTeamGroupId_OnRepNotify();
			}
			return _OnRep_HoldingTeamGroupId;
		}
	}

	public bool Has_OnRep_HoldingTeamGroupId => _OnRep_HoldingTeamGroupId != null;

	public void SetAndSimulateOnRepHoldingTeamGroupId(World world, uint newValue)
	{
		OnRep_HoldingTeamGroupId.SaveOldValueParam(HoldingTeamGroupId);
		OnRep_HoldingTeamGroupId.SaveNewValueParam(newValue);
		HoldingTeamGroupId = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_HoldingTeamGroupId);
	}

	protected override void OnPartialReset()
	{
		_OnRep_HoldingTeamGroupId?.Reset();
	}

	private PayloadInitDataComponent GetInitDataCom(World _world)
	{
		if (mInitDataCom == null)
		{
			mInitDataCom = _world.GetSingletonComponent<PayloadInitDataComponent>(createNew: false);
			if (mInitDataCom == null)
			{
				Log.Error($"[PayloadGameModeComponent]:Client 快照同步时机之前尝试获取 {new StackTrace()}");
				return null;
			}
		}
		return mInitDataCom;
	}

	public void ReliableInitData(World _world)
	{
		S2CPayloadInitDataReliableMsg s2CPayloadInitDataReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<S2CPayloadInitDataReliableMsg>.Index) as S2CPayloadInitDataReliableMsg;
		PayloadInitDataComponent initDataCom = GetInitDataCom(_world);
		if (s2CPayloadInitDataReliableMsg == null)
		{
			return;
		}
		s2CPayloadInitDataReliableMsg.TargetIndex_1 = initDataCom.TargetIndex_1;
		s2CPayloadInitDataReliableMsg.TargetIndex_2 = initDataCom.TargetIndex_2;
		s2CPayloadInitDataReliableMsg.BornIndex_1 = initDataCom.BornIndex_1;
		s2CPayloadInitDataReliableMsg.BornIndex_2 = initDataCom.BornIndex_2;
		foreach (float3 splinePoint in initDataCom.SplinePointList)
		{
			s2CPayloadInitDataReliableMsg.SplinePointList.Add(splinePoint);
		}
		foreach (float splineDis in initDataCom.SplineDisList)
		{
			s2CPayloadInitDataReliableMsg.SplineDisList.Add(splineDis);
		}
		s2CPayloadInitDataReliableMsg.SplinePointCount = initDataCom.SplinePointCount;
		s2CPayloadInitDataReliableMsg.CheckPointDis = CheckPointDis;
		s2CPayloadInitDataReliableMsg.InitMoveDis = InitMoveDis;
		ReliableEventUtil.ServerSendReliableEvent(_world, s2CPayloadInitDataReliableMsg);
	}

	public void InitPayloadEntity(Entity _entity)
	{
		if (_entity == null)
		{
			Log.Error("[LevelProcess]PayloadGameModeComponent SetPayloadEntity Error!!! Entity Is Null!!!");
			return;
		}
		PayloadEntityId = _entity.ID;
		OwnedTeamGroupId = 0u;
		World world = _entity.GetEntityWorld() as World;
		GetInitDataCom(world).InitSpline(world, _entity);
		world.GetSingletonEntity().ModifyComponent<PayloadInitDataComponent>(1);
	}

	public void InitPayloadInteracts(World _world)
	{
		IMatcher matcher = Matcher<Game>.AllOf<InteractNetDataComponent>();
		Entity[] entities = _world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
			if (combatActor.CheckSubLogicType(EInteractTypeEnum.PayloadCheckPoint))
			{
				InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent, Game>();
				uint teamGroupId = TeamUtils.GetTeamGroupId(_world, entity);
				if (1 == teamGroupId)
				{
					CheckIndex_1 = component.SubInstanceId - 1;
					Log.Publish($"[Payload]PayloadGameModeComponent InitPayloadInteracts CheckIndex_1 : {CheckIndex_1}");
				}
				else
				{
					CheckIndex_2 = component.SubInstanceId - 1;
					Log.Publish($"[Payload]PayloadGameModeComponent InitPayloadInteracts CheckIndex_2 : {CheckIndex_2}");
				}
			}
			else if (combatActor.CheckSubLogicType(EInteractTypeEnum.PayloadScoreEntity))
			{
				InitScoreEntity(entity);
			}
			else if (combatActor.CheckSubLogicType(EInteractTypeEnum.PayloadTargetPoint))
			{
				InteractNetDataComponent component2 = entity.GetComponent<InteractNetDataComponent, Game>();
				uint teamGroupId2 = TeamUtils.GetTeamGroupId(_world, entity);
				if (1 == teamGroupId2)
				{
					TargetIndex_1 = component2.SubInstanceId - 1;
					GetInitDataCom(_world).TargetIndex_1 = TargetIndex_1;
					Log.Publish($"[Payload]PayloadGameModeComponent InitPayloadInteracts TargetIndex_1 : {TargetIndex_1}");
				}
				else
				{
					TargetIndex_2 = component2.SubInstanceId - 1;
					GetInitDataCom(_world).TargetIndex_2 = TargetIndex_2;
					Log.Publish($"[Payload]PayloadGameModeComponent InitPayloadInteracts TargetIndex_2 : {TargetIndex_2}");
				}
				_world.GetSingletonEntity().ModifyComponent<PayloadInitDataComponent>(1);
			}
		}
	}

	public void InitScoreEntity(Entity _entity)
	{
		if (_entity == null)
		{
			Log.Error("[LevelProcess]PayloadGameModeComponent SetScoreEntity Error!!! Entity Is Null!!!");
			return;
		}
		InteractNetDataComponent component = _entity.GetComponent<InteractNetDataComponent, Game>();
		uint teamGroupId = TeamUtils.GetTeamGroupId(_entity.GetEntityWorld() as World, _entity);
		if (1 == teamGroupId)
		{
			ScoreEntityId_1 = _entity.ID;
			MoveDis_1 = 0f;
			BornIndex_1 = component.SubInstanceId - 1;
			GetInitDataCom(_entity.GetEntityWorld() as World).BornIndex_1 = BornIndex_1;
		}
		else
		{
			ScoreEntityId_2 = _entity.ID;
			MoveDis_2 = 0f;
			BornIndex_2 = component.SubInstanceId - 1;
			GetInitDataCom(_entity.GetEntityWorld() as World).BornIndex_2 = BornIndex_2;
		}
	}

	public void InitTargetDisAndCheckDis(World _world)
	{
		if (!(TargetMoveDis > 0f) && GetInitDataCom(_world).SplinePointList.Count != 0 && TargetIndex_1 >= 0)
		{
			TargetMoveDis = CalcSplinePointDis(BornIndex_1, TargetIndex_1);
			InitMoveDis = CalcSplinePointDis(BornIndex_1, BornIndex_2);
			if (CheckIndex_1 > 0)
			{
				CheckPointDis = CalcSplinePointDis(BornIndex_1, CheckIndex_1);
			}
		}
	}

	public bool CheckBotOpen(World _world)
	{
		if (PayloadEntityId == 0)
		{
			return false;
		}
		if (!LevelUtils.CheckMatchPhase(_world, EGameMatchPhaseExtend.kMatchRoundInProgress))
		{
			return false;
		}
		float floatData = GameConfigManager.GetTables(_world).TbGameConst.Get(60022).FloatData;
		return _world.CommandFrameTime > floatData + LevelUtils.GetMathPhaseStartTime(_world);
	}

	public float3 GetSplinePointPos(int _index)
	{
		return mInitDataCom.SplinePointList.get_Item(_index);
	}

	public float CalcSplinePointDis(int _fromIndex, int _toIndex, bool _debug = false)
	{
		return mInitDataCom.CalcSplinePointDis(_fromIndex, _toIndex, _debug);
	}

	public float CalcPosDisInSpline(float3 _position, int _fromIndex, int _toIndex, bool _debug = false)
	{
		return mInitDataCom.CalcPosDisInSpline(_position, _fromIndex, _toIndex, _debug);
	}

	public Entity GetPayloadEntity(World _world)
	{
		return _world.GetEntity(PayloadEntityId);
	}

	public Entity GetScoreEntity(World _world, uint _teamGroupId)
	{
		if (1 == _teamGroupId)
		{
			return _world.GetEntity(ScoreEntityId_1);
		}
		if (2 == _teamGroupId)
		{
			return _world.GetEntity(ScoreEntityId_2);
		}
		return null;
	}

	public void ChangeOwnedTeamGroupId(World _world, uint _teamGroupId)
	{
		if (_teamGroupId == OwnedTeamGroupId)
		{
			return;
		}
		if (PushTimeStamp != 0)
		{
			ETeam ownedTeamGroupId = (ETeam)OwnedTeamGroupId;
			uint num = _world.CommandFrame - PushTimeStamp;
			switch (ownedTeamGroupId)
			{
			case ETeam.TeamPlayer1:
				DurationFrame_1 += num;
				break;
			case ETeam.TeamPlayer2:
				DurationFrame_2 += num;
				break;
			case ETeam.Max:
				DurationFrame_1 += num;
				DurationFrame_2 += num;
				break;
			}
		}
		OwnedTeamGroupId = _teamGroupId;
		PushTimeStamp = _world.CommandFrame;
	}

	public uint GetOwnedTeamGroupId()
	{
		return OwnedTeamGroupId;
	}

	public void ChangeHoldingTeamGroupId(uint _teamGroupId)
	{
		if (_teamGroupId != HoldingTeamGroupId)
		{
			HoldingTeamGroupId = _teamGroupId;
		}
	}

	public uint GetHoldingTeamGroupId()
	{
		return HoldingTeamGroupId;
	}

	public uint GetHoldingScoreEntityId()
	{
		if (HoldingTeamGroupId == 0)
		{
			return 0u;
		}
		if (1 != HoldingTeamGroupId)
		{
			return ScoreEntityId_2;
		}
		return ScoreEntityId_1;
	}

	public bool CheckHoldingTeamGroup(World _world, Entity _entity)
	{
		return GetHoldingTeamGroupId() == TeamUtils.GetTeamGroupId(_world, _entity);
	}

	public bool CheckHoldingTeamGroup(uint _teamGroupId)
	{
		return _teamGroupId == GetHoldingTeamGroupId();
	}

	public bool CheckHoldingScoreEntity(World _world, Entity _scoreEntity)
	{
		return GetHoldingScoreEntityId() == _scoreEntity.ID;
	}

	public bool CheckHoldingScoreEntity(World _world, uint _scoreEntityId)
	{
		return GetHoldingScoreEntityId() == _scoreEntityId;
	}

	public float3 GetScoreEntitySpawnPosition(World _world, uint _teamGroupId)
	{
		Entity scoreEntity = GetScoreEntity(_world, _teamGroupId);
		if (scoreEntity == null)
		{
			return float3.zero;
		}
		return scoreEntity.GetComponent<InteractNetDataComponent, Game>()?.position ?? float3.zero;
	}

	public float3 GetScoreEntitySpawnEuler(World _world, uint _teamGroupId)
	{
		Entity scoreEntity = GetScoreEntity(_world, _teamGroupId);
		if (scoreEntity == null)
		{
			return float3.zero;
		}
		return scoreEntity.GetComponent<InteractNetDataComponent, Game>()?.euler ?? float3.zero;
	}

	public float3 GetScoreEntityLogicPosition(World _world, uint _teamGroupId)
	{
		return PawnUtil.GetCombatActor<CombatActorInteract>(GetScoreEntity(_world, _teamGroupId))?.GetLogicPos() ?? float3.zero;
	}

	public float3 GetScoreEntityLogicEuler(World _world, uint _teamGroupId)
	{
		return PawnUtil.GetCombatActor<CombatActorInteract>(GetScoreEntity(_world, _teamGroupId))?.GetLogicEuler() ?? float3.zero;
	}

	public int GetScoreEntityStartPointIndex(World _world, uint _teamGroupId)
	{
		if (1 != _teamGroupId)
		{
			return BornIndex_2;
		}
		return BornIndex_1;
	}

	public int GetScoreEntityTargetPointIndex(World _world, uint _teamGroupId)
	{
		if (1 != _teamGroupId)
		{
			return TargetIndex_2;
		}
		return TargetIndex_1;
	}

	public int GetCheckPointIndex(World _world, uint _teamGroupId)
	{
		if (1 != _teamGroupId)
		{
			return CheckIndex_2;
		}
		return CheckIndex_1;
	}

	public void ChangeScoreEntityData(World _world, uint _teamGroupId, float3 _payloadPos, quaternion _payloadQuat, float _moveDis)
	{
		Entity scoreEntity = GetScoreEntity(_world, _teamGroupId);
		if (scoreEntity != null && !(((1 == _teamGroupId) ? MoveDis_1 : MoveDis_2) > _moveDis))
		{
			PawnUtil.GetCombatActor<CombatActorInteract>(scoreEntity);
			scoreEntity.GetComponent<InteractNetDataComponent, Game>();
			TransformPositionComponent component = scoreEntity.GetComponent<TransformPositionComponent, Game>();
			TransformRotationComponent component2 = scoreEntity.GetComponent<TransformRotationComponent, Game>();
			component.LogicPosition = _payloadPos + math.mul(_payloadQuat, HoldingDir);
			component2.LogicRotation = _payloadQuat.ToEulerAngles();
			if (CheckFirstArrivalCheckPoint(_teamGroupId, _moveDis))
			{
				OnFirstArrivalCheckPoint(_world, _teamGroupId);
			}
			else if (CheckArrivalTargetPoint(_teamGroupId, _moveDis))
			{
				OnArrivalTargetPoint(_world, _teamGroupId);
			}
			else if (1 == _teamGroupId)
			{
				MoveDis_1 = _moveDis;
			}
			else
			{
				MoveDis_2 = _moveDis;
			}
		}
	}

	public float GetMoveDis(World _world, uint _teamGroupId)
	{
		Entity scoreEntity = GetScoreEntity(_world, _teamGroupId);
		if (scoreEntity == null)
		{
			return 0f;
		}
		if (1 != _teamGroupId)
		{
			return MoveDis_2;
		}
		return MoveDis_1;
	}

	public int GetMoveDisCM(World _world, uint _teamGroupId)
	{
		return (int)(GetMoveDis(_world, _teamGroupId) * 100f);
	}

	private bool CheckFirstArrivalCheckPoint(uint _teamGroupId, float _moveDis)
	{
		if (CheckPointDis > 0f)
		{
			if (1 != _teamGroupId && 2 != _teamGroupId)
			{
				return false;
			}
			if (CheckPointStateArray[_teamGroupId - 1])
			{
				return false;
			}
			if (!LevelUtils.Approximately(_moveDis, CheckPointDis))
			{
				return _moveDis > CheckPointDis;
			}
			return true;
		}
		return false;
	}

	private void OnFirstArrivalCheckPoint(World _world, uint _teamGroupId)
	{
		Log.Publish($"[Payload]OnFirstArrivalCheckPoint _teamGroupId : {_teamGroupId}");
		if (1 == _teamGroupId || 2 == _teamGroupId)
		{
			if (1 == _teamGroupId)
			{
				MoveDis_1 = CheckPointDis;
			}
			else
			{
				MoveDis_2 = CheckPointDis;
			}
			_world.GetService<IMessageSystem>("MessageService").DoBroadCast(30006u, GetScoreEntity(_world, _teamGroupId).ID, arg2: false);
		}
	}

	private bool CheckArrivalTargetPoint(uint _teamGroupId, float _moveDis)
	{
		if (1 != _teamGroupId && 2 != _teamGroupId)
		{
			return false;
		}
		if (!LevelUtils.Approximately(_moveDis, TargetMoveDis))
		{
			return _moveDis > TargetMoveDis;
		}
		return true;
	}

	private void OnArrivalTargetPoint(World _world, uint _teamGroupId)
	{
		if (1 == _teamGroupId || 2 == _teamGroupId)
		{
			if (1 == _teamGroupId)
			{
				MoveDis_1 = TargetMoveDis;
			}
			else
			{
				MoveDis_2 = TargetMoveDis;
			}
			Log.Publish($"[Payload]OnArrivalTargetPoint _teamGroupId : {_teamGroupId} TargetMoveDis : {TargetMoveDis} MoveDis_1 : {MoveDis_1} MoveDis_2 : {MoveDis_2}");
			_world.GetService<IMessageSystem>("MessageService").DoBroadCast(30005u, _teamGroupId);
		}
	}

	public override void OnReset()
	{
		BornIndex_1 = -1;
		BornIndex_2 = -1;
		CheckIndex_1 = -1;
		CheckIndex_2 = -1;
		TargetIndex_1 = -1;
		TargetIndex_2 = -1;
		ScoreEntityId_1 = 0u;
		MoveDis_1 = 0f;
		ScoreEntityId_2 = 0u;
		MoveDis_2 = 0f;
		PayloadEntityId = 0u;
		if (CheckPointStateArray != null)
		{
			Array.Fill(CheckPointStateArray, value: false);
		}
		CheckPointPauseEndTime = -1f;
		team1Num = 0;
		team2Num = 0;
		PayloadEntityCurSplineIndex = -1;
		PayloadEntityNextSplineIndex = -1;
		mInitDataCom = null;
		HoldingTeamGroupIdRend = 0u;
		HoldingTeamGroupId = 0u;
		HoldingDir = float3.zero;
		InBoundarySet.Clear();
	}
}
