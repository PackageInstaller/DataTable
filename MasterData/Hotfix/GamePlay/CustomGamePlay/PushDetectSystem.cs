#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class PushDetectSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, IExecuteSystem, ILeaveStateSystem
{
	private const int DetectRadiusId = 36001;

	private const int OuterId = 36003;

	private IMatcher mPlayerMatcher;

	private bool mFrameOwnedChanged;

	private GameStaticsDetailComponent mGameStaticsDetailComp;

	private float mOpenTime = -1f;

	private float mLastControlAddCoinTime = -1f;

	private int mControlAddCoinInterval = -1;

	private int mControlAddCoinICount = -1;

	private float mCheckRoleRadiusSqr;

	private float mCheckInteractRadius;

	private float mCheckInteractRadiusSqr;

	private float mMoveDis;

	private float _outerRadiusSqr;

	private uint lastOwnTeamId;

	public void EnterState()
	{
		World world = GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			lastOwnTeamId = 0u;
			float floatData = GameConfigManager.GetTables(world).TbGameConst.Get(60022).FloatData;
			mOpenTime = floatData + LevelUtils.GetMathPhaseStartTime(world);
			mGameStaticsDetailComp = world.GetSingletonComponent<GameStaticsDetailComponent>();
			mGameStaticsDetailComp.RegisterPayloadTeamStaticsDetail(1u, new PayloadPermanentStaticsDetail(mOpenTime));
			mGameStaticsDetailComp.RegisterPayloadTeamStaticsDetail(2u, new PayloadPermanentStaticsDetail(mOpenTime));
			List<float> floatArray = GameConfigManager.GetTables(world).TbGameConst.Get(36001).FloatArray;
			mCheckRoleRadiusSqr = floatArray[0] * floatArray[0];
			mCheckInteractRadius = floatArray[1];
			mCheckInteractRadiusSqr = mCheckInteractRadius * mCheckInteractRadius;
			mPlayerMatcher = CommonMatcher.AllPawnNotOBMatcher;
			GameConst gameConst = GameConfigManager.GetTables(world).TbGameConst?.Get(36003);
			float num = ((gameConst != null && gameConst.FloatData > 0f) ? gameConst.FloatData : 8f);
			_outerRadiusSqr = num * num;
			GameModeConst gameModeConst = GameConfigManager.GetGameModeConst(GetWorld());
			if (gameModeConst.PayloadControlCoin.Count > 1)
			{
				mControlAddCoinInterval = gameModeConst.PayloadControlCoin[0];
				mControlAddCoinICount = gameModeConst.PayloadControlCoin[1];
			}
			else
			{
				mControlAddCoinInterval = -1;
				mControlAddCoinICount = -1;
			}
			world.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, uint, HashSet<uint>>(3352u, OnPlayerDeadEvent);
		}
	}

	public void LeaveState()
	{
		World world = GetWorld();
		lastOwnTeamId = 0u;
		mOpenTime = -1f;
		mLastControlAddCoinTime = -1f;
		mControlAddCoinInterval = -1;
		mControlAddCoinICount = -1;
		world.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, uint, HashSet<uint>>(3352u, OnPlayerDeadEvent);
	}

	public void Execute()
	{
		World world = GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null || !singletonComponent.CheckBotOpen(world))
		{
			return;
		}
		Entity payloadEntity = singletonComponent.GetPayloadEntity(world);
		CombatActor combatActor = PawnUtil.GetCombatActor(payloadEntity);
		if (combatActor != null)
		{
			TickRoleInBoundary(world, combatActor, singletonComponent);
			if (singletonComponent.CheckPointPauseEndTime > 0f)
			{
				TickCheckPointPauseTime(world, singletonComponent, payloadEntity);
			}
			else if (!mFrameOwnedChanged)
			{
				TickPayloadEntitySplineIndex(world, payloadEntity, singletonComponent);
				CalcRobotMoveDis(world, payloadEntity, combatActor, singletonComponent);
				TickHoldingDirty(world, combatActor, singletonComponent, payloadEntity);
				TickPushMoveDis(world, payloadEntity, combatActor, singletonComponent);
			}
		}
	}

	private void TickRoleInBoundary(World _world, CombatActor _payloadActor, PayloadGameModeComponent _payloadCom)
	{
		HashSet<uint> hashSet = CollectionPool<HashSet<uint>, uint>.Get();
		HashSet<uint> hashSet2 = CollectionPool<HashSet<uint>, uint>.Get();
		bool flag = false;
		uint num = 0u;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		Entity[] entities = GetContext<Game>().GetGroup(mPlayerMatcher).GetEntities();
		foreach (Entity entity in entities)
		{
			Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(_world, entity);
			if (playerControlRole == null || PawnUtil.IsDead(playerControlRole))
			{
				continue;
			}
			CombatActorRole combatActor = PawnUtil.GetCombatActor<CombatActorRole>(playerControlRole);
			if (!CheckInRadius(_payloadActor, combatActor, _outerRadiusSqr))
			{
				continue;
			}
			uint teamGroupId = TeamUtils.GetTeamGroupId(_world, playerControlRole);
			switch (teamGroupId)
			{
			case 1u:
				num4++;
				break;
			case 2u:
				num5++;
				break;
			}
			if (!CheckInRadius(_payloadActor, combatActor, mCheckRoleRadiusSqr))
			{
				continue;
			}
			if (!_payloadCom.InBoundarySet.Contains(entity.ID))
			{
				flag = true;
				hashSet2.Add(entity.ID);
				PayloadPlayerPermanentStaticsDetail payloadPlayerPermanentStaticsDetail = mGameStaticsDetailComp.TryGetPayloadPlayerStaticsDetail(entity.ID);
				if (payloadPlayerPermanentStaticsDetail.firstInAreaTime < 0f)
				{
					payloadPlayerPermanentStaticsDetail.firstInAreaTime = (int)(_world.CommandFrameTime - mOpenTime);
				}
			}
			hashSet.Add(entity.ID);
			switch (teamGroupId)
			{
			case 1u:
				num2++;
				break;
			case 2u:
				num3++;
				break;
			}
		}
		if (num5 <= 0 || num4 <= 0)
		{
			num = ((num2 + num3 != 0) ? ((num2 > 0 && num3 > 0) ? 999u : ((num2 > 0) ? 1u : 2u)) : 0u);
		}
		else
		{
			num = 999u;
			num2 = num4;
			num3 = num5;
		}
		if (!flag)
		{
			foreach (uint item in _payloadCom.InBoundarySet)
			{
				if (!hashSet.Contains(item))
				{
					flag = true;
					break;
				}
			}
		}
		CollectionPool<HashSet<uint>, uint>.Release(_payloadCom.InBoundarySet);
		_payloadCom.InBoundarySet = hashSet;
		uint ownedTeamGroupId = _payloadCom.GetOwnedTeamGroupId();
		mFrameOwnedChanged = num != ownedTeamGroupId;
		if (mFrameOwnedChanged)
		{
			_payloadCom.ChangeOwnedTeamGroupId(_world, num);
		}
		_payloadCom.team1Num = num2;
		_payloadCom.team2Num = num3;
		if (flag)
		{
			GamePushCarrierEvent oneObject = CommonObjectPool.Instance().GetOneObject<GamePushCarrierEvent>();
			oneObject.InBoundaryList.AddRange(hashSet);
			oneObject.TeamGroupId = num;
			GameStatisEventUtil.AddEvent(GetWorld(), oneObject);
		}
		if (mFrameOwnedChanged)
		{
			mLastControlAddCoinTime = -1f;
			OnOwnedChanged(_world, _payloadCom, _payloadActor, ownedTeamGroupId, _payloadCom.OwnedTeamGroupId);
		}
		else if (999 == ownedTeamGroupId)
		{
			mLastControlAddCoinTime = -1f;
			OnStayCompete(_world, _payloadCom, hashSet2);
		}
		else if (1 == ownedTeamGroupId || 2 == ownedTeamGroupId)
		{
			mGameStaticsDetailComp.TryGetPayloadTeamStaticsDetail(ownedTeamGroupId).TotalOwnedTime += _world.ConstantCommandFrameInterval;
			OnControlBotCoinAdd(ownedTeamGroupId);
		}
		CollectionPool<HashSet<uint>, uint>.Release(hashSet2);
	}

	private void TickCheckPointPauseTime(World _world, PayloadGameModeComponent _payloadCom, Entity _payloadEntity)
	{
		if (_payloadCom.CheckPointPauseEndTime > 0f && _world.CommandFrameTime > _payloadCom.CheckPointPauseEndTime)
		{
			_payloadCom.CheckPointPauseEndTime = -1f;
		}
	}

	private void TickPayloadEntitySplineIndex(World _world, Entity _payloadEnity, PayloadGameModeComponent _payloadCom)
	{
		AIDispatchComponent component = _payloadEnity.GetComponent<AIDispatchComponent, Game>();
		if (component != null && (component.CurIndexOfPath != _payloadCom.PayloadEntityCurSplineIndex || component.NextIndexOfPath != _payloadCom.PayloadEntityNextSplineIndex))
		{
			_payloadCom.PayloadEntityCurSplineIndex = component.CurIndexOfPath;
			_payloadCom.PayloadEntityNextSplineIndex = component.NextIndexOfPath;
		}
	}

	private void TickHoldingDirty(World _world, CombatActor _payloadActor, PayloadGameModeComponent _payloadCom, Entity _payloadEntity)
	{
		uint ownedTeamGroupId = _payloadCom.GetOwnedTeamGroupId();
		uint holdingTeamGroupId = _payloadCom.GetHoldingTeamGroupId();
		if (holdingTeamGroupId != 0)
		{
			if (ownedTeamGroupId == 0 || 999 == ownedTeamGroupId || ownedTeamGroupId != holdingTeamGroupId)
			{
				_payloadCom.ChangeHoldingTeamGroupId(0u);
				((_payloadEntity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain())?.SendEvent(AIEventUtils.GetEventString(EAIEvent.PayloadDropDown), 0, null);
				_world.GetService<IMessageSystem>("MessageService").DoBroadCast(3014u, holdingTeamGroupId, 0u, float3.zero);
			}
		}
		else if (ownedTeamGroupId != 0)
		{
			CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(_payloadCom.GetScoreEntity(_world, ownedTeamGroupId));
			bool flag = CheckInRadius(_payloadActor, combatActor, mCheckInteractRadiusSqr);
			if (!flag && mMoveDis > _payloadCom.GetMoveDis(_world, ownedTeamGroupId))
			{
				flag = true;
			}
			if (flag)
			{
				_payloadCom.ChangeHoldingTeamGroupId(ownedTeamGroupId);
				_payloadCom.HoldingDir = new float3(0f, (combatActor.GetLogicPos() - _payloadActor.GetLogicPos()).y, mCheckInteractRadius);
				((_payloadEntity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain())?.SendEvent(AIEventUtils.GetEventString(EAIEvent.PayloadPickUp), 1, null);
				_world.GetService<IMessageSystem>("MessageService").DoBroadCast(3014u, 0u, ownedTeamGroupId, float3.zero);
			}
		}
	}

	private void CalcRobotMoveDis(World _world, Entity _payloadEntity, CombatActor _payloadActor, PayloadGameModeComponent _payloadCom)
	{
		mMoveDis = 0f;
		if (_payloadCom.OwnedTeamGroupId == 0 || 999 == _payloadCom.OwnedTeamGroupId)
		{
			return;
		}
		int payloadEntityCurSplineIndex = _payloadCom.PayloadEntityCurSplineIndex;
		int payloadEntityNextSplineIndex = _payloadCom.PayloadEntityNextSplineIndex;
		if (payloadEntityCurSplineIndex < 0 || payloadEntityNextSplineIndex < 0)
		{
			return;
		}
		int scoreEntityStartPointIndex = _payloadCom.GetScoreEntityStartPointIndex(_world, _payloadCom.OwnedTeamGroupId);
		int scoreEntityTargetPointIndex = _payloadCom.GetScoreEntityTargetPointIndex(_world, _payloadCom.OwnedTeamGroupId);
		if (scoreEntityStartPointIndex < scoreEntityTargetPointIndex)
		{
			if (payloadEntityCurSplineIndex < scoreEntityStartPointIndex)
			{
				return;
			}
		}
		else if (payloadEntityCurSplineIndex > scoreEntityStartPointIndex)
		{
			return;
		}
		float num = ((scoreEntityStartPointIndex == payloadEntityCurSplineIndex) ? 0f : _payloadCom.CalcSplinePointDis(scoreEntityStartPointIndex, payloadEntityCurSplineIndex));
		float num2 = _payloadCom.CalcPosDisInSpline(_payloadActor.GetLogicPos(), payloadEntityCurSplineIndex, payloadEntityNextSplineIndex);
		mMoveDis = num + num2;
		_payloadCom.RobotDis = mMoveDis;
	}

	private void TickPushMoveDis(World _world, Entity _payloadEntity, CombatActor _payloadActor, PayloadGameModeComponent _payloadCom)
	{
		if (_payloadCom.HoldingTeamGroupId != 0)
		{
			float3 logicPos = _payloadActor.GetLogicPos();
			quaternion logicRotation = _payloadActor.GetLogicRotation();
			_payloadCom.ChangeScoreEntityData(_world, _payloadCom.HoldingTeamGroupId, logicPos, logicRotation, mMoveDis);
		}
	}

	private bool CheckInRadius(CombatActor _centerActor, CombatActor _checkActor, float _radiusSqr, bool _log = false)
	{
		if (_centerActor == null || _checkActor == null)
		{
			return false;
		}
		if (_log)
		{
			Log.Error($"[Payload]CheckInRadius _centerActor : {_centerActor.AttachedEntity.ID} pos : 【{_centerActor.GetLogicPos()}】 _checkActor : {_checkActor.AttachedEntity.ID} pos : {_checkActor.GetLogicPos()} Dis : {math.sqrMagnitude(_centerActor.GetLogicPos() - _checkActor.GetLogicPos())} checkDis : {_radiusSqr}");
		}
		return math.sqrMagnitude(_centerActor.GetLogicPos() - _checkActor.GetLogicPos()) < _radiusSqr;
	}

	private void OnOwnedChanged(World _world, PayloadGameModeComponent _payloadCom, CombatActor _payloadActor, uint _oldOwnedTeam, uint _newOwnedTeam)
	{
		if (_newOwnedTeam == 999)
		{
			OnEnterCompete(_world, _payloadCom, _payloadActor, _oldOwnedTeam, _newOwnedTeam);
		}
		else
		{
			bool flag = _newOwnedTeam - 1 <= 1;
			if (flag && (lastOwnTeamId != _newOwnedTeam || lastOwnTeamId == 0))
			{
				OnEnterOwnedChange(_world, _payloadCom, _payloadActor, lastOwnTeamId, _newOwnedTeam);
				lastOwnTeamId = _newOwnedTeam;
			}
		}
		if (_oldOwnedTeam == 999)
		{
			OnLeaveCompete(_world, _payloadCom, _payloadActor, _oldOwnedTeam, _newOwnedTeam);
		}
		_world.GetService<IMessageSystem>("MessageService").DoBroadCast(3015u, _newOwnedTeam);
	}

	private void OnEnterCompete(World _world, PayloadGameModeComponent _payloadCom, CombatActor _payloadActor, uint _oldOwnedTeam, uint _newOwnedTeam)
	{
		mGameStaticsDetailComp.occupyCompeteTotalCount++;
		CreatePayloadCompeteData(_world, _payloadCom, _payloadActor, 1u, _oldOwnedTeam, _newOwnedTeam);
		CreatePayloadCompeteData(_world, _payloadCom, _payloadActor, 2u, _oldOwnedTeam, _newOwnedTeam);
		OnStayCompete(_world, _payloadCom, _payloadCom.InBoundarySet);
		_world.GetService<IMessageSystem>("MessageService").DoBroadCast(3017u, _newOwnedTeam);
	}

	private void CreatePayloadCompeteData(World _world, PayloadGameModeComponent _payloadCom, CombatActor _payloadActor, uint _statisticTeamId, uint _oldOwnedTeam, uint _newOwnedTeam)
	{
		PayloadPermanentStaticsDetail payloadPermanentStaticsDetail = mGameStaticsDetailComp.TryGetPayloadTeamStaticsDetail(_statisticTeamId);
		if (payloadPermanentStaticsDetail.PayloadCompeteData.Count > 0)
		{
			List<PayloadCompeteData> payloadCompeteData = payloadPermanentStaticsDetail.PayloadCompeteData;
			PayloadCompeteData payloadCompeteData2 = payloadCompeteData[payloadCompeteData.Count - 1];
			if (_world.CommandFrameTime - mOpenTime - payloadCompeteData2.StartTimeFromOpen < 1f)
			{
				return;
			}
		}
		PayloadCompeteData payloadCompeteData3 = new PayloadCompeteData();
		payloadCompeteData3.StartTimeFromOpen = _world.CommandFrameTime - mOpenTime;
		payloadCompeteData3.StartRealPlayerNum = 0;
		payloadCompeteData3.BotPos = _payloadActor.GetLogicPos();
		payloadCompeteData3.MoveDisCM = _payloadCom.GetMoveDisCM(_world, _statisticTeamId);
		payloadCompeteData3.StartOwnerTeam = _oldOwnedTeam;
		payloadCompeteData3.StartInOverTime = ((_world.GetSingletonComponent<PayloadOverTimeComponent>().FirstTriggerTime > 0f) ? 1 : 0);
		foreach (uint item in _payloadCom.InBoundarySet)
		{
			Entity entity = _world.GetEntity(item);
			if (_statisticTeamId == TeamUtils.GetTeamGroupId(_world, entity) && PawnUtil.IsPlayer(entity))
			{
				payloadCompeteData3.StartInBoundaryPlayer.Add(item);
				if (!entity.HasTag(35))
				{
					payloadCompeteData3.StartRealPlayerNum++;
				}
			}
		}
		payloadPermanentStaticsDetail.PayloadCompeteData.Add(payloadCompeteData3);
	}

	private void OnLeaveCompete(World _world, PayloadGameModeComponent _payloadCom, CombatActor _payloadActor, uint _oldOwnedTeam, uint _newOwnedTeam)
	{
		FillCompeteLeaveData(_world, _payloadCom, _payloadActor, 1u, _oldOwnedTeam, _newOwnedTeam);
		FillCompeteLeaveData(_world, _payloadCom, _payloadActor, 2u, _oldOwnedTeam, _newOwnedTeam);
	}

	private void FillCompeteLeaveData(World _world, PayloadGameModeComponent _payloadCom, CombatActor _payloadActor, uint _statisticTeamId, uint _oldOwnedTeam, uint _newOwnedTeam)
	{
		List<PayloadCompeteData> payloadCompeteData = mGameStaticsDetailComp.TryGetPayloadTeamStaticsDetail(_statisticTeamId).PayloadCompeteData;
		PayloadCompeteData payloadCompeteData2 = payloadCompeteData[payloadCompeteData.Count - 1];
		if (payloadCompeteData2.EndTimeFromOpen > 0f)
		{
			return;
		}
		payloadCompeteData2.EndTimeFromOpen = _world.CommandFrameTime - mOpenTime;
		payloadCompeteData2.EndOwnerTeam = _newOwnedTeam;
		payloadCompeteData2.EndInOverTime = ((_world.GetSingletonComponent<PayloadOverTimeComponent>().FirstTriggerTime > 0f) ? 1 : 0);
		payloadCompeteData2.EndRealPlayerNum = 0;
		foreach (uint item in _payloadCom.InBoundarySet)
		{
			Entity entity = _world.GetEntity(item);
			if (_statisticTeamId == TeamUtils.GetTeamGroupId(_world, entity) && PawnUtil.IsPlayer(entity))
			{
				payloadCompeteData2.EndInBoundaryPlayer.Add(item);
				if (!entity.HasTag(35))
				{
					payloadCompeteData2.EndRealPlayerNum++;
				}
			}
		}
	}

	private void OnStayCompete(World _world, PayloadGameModeComponent _payloadCom, HashSet<uint> _newEnterSet)
	{
		mGameStaticsDetailComp.occupyCompeteTotalTime += _world.ConstantCommandFrameInterval;
		FillStayCompete(_world, _payloadCom, 1u, _newEnterSet);
		FillStayCompete(_world, _payloadCom, 2u, _newEnterSet);
	}

	private void FillStayCompete(World _world, PayloadGameModeComponent _payloadCom, uint _statisticTeamId, HashSet<uint> _newEnterSet)
	{
		List<PayloadCompeteData> payloadCompeteData = mGameStaticsDetailComp.TryGetPayloadTeamStaticsDetail(_statisticTeamId).PayloadCompeteData;
		PayloadCompeteData payloadCompeteData2 = payloadCompeteData[payloadCompeteData.Count - 1];
		if (payloadCompeteData2.EndTimeFromOpen > 0f)
		{
			return;
		}
		foreach (uint item in _newEnterSet)
		{
			Entity entity = _world.GetEntity(item);
			if (_statisticTeamId == TeamUtils.GetTeamGroupId(_world, entity) && PawnUtil.IsPlayer(entity))
			{
				payloadCompeteData2.EverEnterBoundaryPlayer.Add(item);
				payloadCompeteData2.TotalEnterCount++;
				if (!entity.HasTag(35))
				{
					payloadCompeteData2.EverEnterBoundaryRealPlayer.Add(item);
					payloadCompeteData2.TotalEnterCountRealPlayer++;
				}
			}
		}
	}

	private void OnControlBotCoinAdd(uint controlTeam)
	{
		if (mControlAddCoinInterval <= 0)
		{
			return;
		}
		if (mLastControlAddCoinTime == -1f)
		{
			mLastControlAddCoinTime = GetWorld().CommandFrameTime;
			return;
		}
		float num = GetWorld().CommandFrameTime - mLastControlAddCoinTime;
		num *= 1000f;
		if (num >= (float)mControlAddCoinInterval)
		{
			int num2 = (int)num / mControlAddCoinInterval;
			GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3207u, controlTeam, num2 * mControlAddCoinICount, EEnterBackPackWay.PayloadControlBot);
			mLastControlAddCoinTime = GetWorld().CommandFrameTime;
		}
	}

	private void OnEnterOwnedChange(World _world, PayloadGameModeComponent _payloadCom, CombatActor _payloadActor, uint _oldOwnedTeam, uint _newOwnedTeam)
	{
		CreateOwnedChangeData(_world, _payloadCom, _payloadActor, 1u, _oldOwnedTeam, _newOwnedTeam);
		CreateOwnedChangeData(_world, _payloadCom, _payloadActor, 2u, _oldOwnedTeam, _newOwnedTeam);
		mGameStaticsDetailComp.TryGetPayloadTeamStaticsDetail(_newOwnedTeam).TotalOwnedCount++;
	}

	private void CreateOwnedChangeData(World _world, PayloadGameModeComponent _payloadCom, CombatActor _payloadActor, uint _statisticTeamId, uint _oldOwnedTeam, uint _newOwnedTeam)
	{
		PayloadPermanentStaticsDetail payloadPermanentStaticsDetail = mGameStaticsDetailComp.TryGetPayloadTeamStaticsDetail(_statisticTeamId);
		if (payloadPermanentStaticsDetail.PayloadOwnedChangeData.Count > 0)
		{
			List<PayloadOwnedChangeData> payloadOwnedChangeData = payloadPermanentStaticsDetail.PayloadOwnedChangeData;
			PayloadOwnedChangeData payloadOwnedChangeData2 = payloadOwnedChangeData[payloadOwnedChangeData.Count - 1];
			if (_world.CommandFrameTime - mOpenTime - payloadOwnedChangeData2.time < 1f)
			{
				return;
			}
		}
		PayloadOwnedChangeData payloadOwnedChangeData3 = new PayloadOwnedChangeData();
		payloadOwnedChangeData3.time = _world.CommandFrameTime - mOpenTime;
		payloadOwnedChangeData3.BeforeOwnedTeam = _oldOwnedTeam;
		payloadOwnedChangeData3.AfterOwnedTeam = _newOwnedTeam;
		payloadOwnedChangeData3.MoveDis = _payloadCom.GetMoveDisCM(_world, _statisticTeamId);
		payloadOwnedChangeData3.BotPos = _payloadActor.GetLogicPos();
		payloadOwnedChangeData3.InOverTime = ((_world.GetSingletonComponent<PayloadOverTimeComponent>().FirstTriggerTime > 0f) ? 1 : 0);
		payloadOwnedChangeData3.InBoundaryRealPlayerNum = 0;
		foreach (uint item in _payloadCom.InBoundarySet)
		{
			Entity entity = _world.GetEntity(item);
			if (_statisticTeamId == TeamUtils.GetTeamGroupId(_world, entity) && PawnUtil.IsPlayer(entity))
			{
				payloadOwnedChangeData3.InBoundaryPlayer.Add(item);
				if (!entity.HasTag(35))
				{
					payloadOwnedChangeData3.InBoundaryRealPlayerNum++;
				}
			}
		}
		payloadPermanentStaticsDetail.PayloadOwnedChangeData.Add(payloadOwnedChangeData3);
	}

	private void OnPlayerDeadEvent(uint killerEntityId, uint casualtyEntityID, HashSet<uint> boundaryInteractSet)
	{
		World world = GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null || singletonComponent.OwnedTeamGroupId != 999)
		{
			return;
		}
		uint playerEntityIdByRoleId = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, casualtyEntityID);
		if (singletonComponent.InBoundarySet.Contains(playerEntityIdByRoleId))
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntityIdByRoleId);
			List<PayloadCompeteData> payloadCompeteData = mGameStaticsDetailComp.TryGetPayloadTeamStaticsDetail(teamGroupId).PayloadCompeteData;
			PayloadCompeteData payloadCompeteData2 = payloadCompeteData[payloadCompeteData.Count - 1];
			payloadCompeteData2.EverDeadInBoundaryPlayer.Add(playerEntityIdByRoleId);
			payloadCompeteData2.TotalDeadInBoundaryCount++;
			if (!world.GetEntity(playerEntityIdByRoleId).HasTag(35))
			{
				payloadCompeteData2.EverDeadInBoundaryRealPlayer.Add(playerEntityIdByRoleId);
				payloadCompeteData2.TotalDeadInBoundaryCountRealPlayer++;
			}
		}
	}
}
