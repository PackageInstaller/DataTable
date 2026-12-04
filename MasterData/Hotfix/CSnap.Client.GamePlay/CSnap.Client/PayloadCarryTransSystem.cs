#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class PayloadCarryTransSystem : MatchPhaseSystemBase, IMonoUpdateSystem, ISystem, ITearDownSystem, IEnterStateSystem, ILeaveStateSystem
{
	private const string mBindName = "CarryPoint";

	private Transform mBindTrans;

	private Transform mCachedParentTrans;

	private PushCoverEffectController[] mColorCtrl_1;

	private PushCoverEffectController[] mColorCtrl_2;

	private uint currentNeedBeCarryTeamBoard;

	private float currentPickUpFrame;

	public void TearDown()
	{
		mBindTrans = null;
		mCachedParentTrans = null;
	}

	public void EnterState()
	{
		World world = GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			OnReconnectSignal(_value: true);
			world.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, uint, float3>(3014u, OnHoldingChange);
			Signals.Get<ReconnectBattleSignal>().AddListener(OnReconnectSignal);
		}
	}

	public void LeaveState()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReconnectSignal);
		GetWorld().GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, uint, float3>(3014u, OnHoldingChange);
	}

	private void ResetCarryTrans(World _world, PayloadGameModeComponent _payloadCom)
	{
		Entity scoreEntity = _payloadCom.GetScoreEntity(_world, 1u);
		if (scoreEntity != null)
		{
			Transform transformSocket = ((IViewExtend)scoreEntity.GetEntityActor<InteractEntityActor4Client>()).GetTransformSocket(string.Empty);
			mColorCtrl_1 = transformSocket.GetComponentsInChildren<PushCoverEffectController>();
		}
		Entity scoreEntity2 = _payloadCom.GetScoreEntity(_world, 2u);
		if (scoreEntity2 != null)
		{
			Transform transformSocket2 = ((IViewExtend)scoreEntity2.GetEntityActor<InteractEntityActor4Client>()).GetTransformSocket(string.Empty);
			mColorCtrl_2 = transformSocket2.GetComponentsInChildren<PushCoverEffectController>();
		}
		SetScoreEntityColor(1u, _isPickUp: false);
		SetScoreEntityColor(2u, _isPickUp: false);
		mCachedParentTrans = null;
		_payloadCom.HoldingTeamGroupIdRend = 0u;
	}

	private void OnReconnectSignal(bool _value)
	{
		Log.Publish($"[Payload]PayloadCarryTransSystem OnReconnectSignal : 【{_value}】");
		if (!_value)
		{
			return;
		}
		World world = GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			ResetCarryTrans(world, singletonComponent);
			uint holdingTeamGroupId = singletonComponent.HoldingTeamGroupId;
			if (holdingTeamGroupId != 0)
			{
				PickUp(world, singletonComponent, holdingTeamGroupId);
			}
		}
	}

	private void OnHoldingChange(uint _oldHoldingGroupId, uint _holdingTeamGroupId, float3 _pos)
	{
		World world = GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			currentNeedBeCarryTeamBoard = _holdingTeamGroupId;
			currentPickUpFrame = world.CommandFrameTime;
			if (_holdingTeamGroupId == 0)
			{
				DropDown(world, singletonComponent, _oldHoldingGroupId, _pos.ToVector3());
			}
		}
	}

	public void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		if (currentNeedBeCarryTeamBoard != 0)
		{
			float num = world.CommandFrameTime - currentPickUpFrame;
			float num2 = CompareDistanceAndPickUp(world, singletonComponent);
			if ((num2 > 0f && num2 < 0.5f) || num > 0.5f)
			{
				PickUp(world, singletonComponent, currentNeedBeCarryTeamBoard);
				currentNeedBeCarryTeamBoard = 0u;
				currentPickUpFrame = 0f;
			}
		}
		ScoreEntityForceUp(world, singletonComponent);
	}

	private float CompareDistanceAndPickUp(World _world, PayloadGameModeComponent _payloadCom)
	{
		Entity scoreEntity = _payloadCom.GetScoreEntity(_world, currentNeedBeCarryTeamBoard);
		if (scoreEntity == null)
		{
			return -1f;
		}
		Entity payloadEntity = _payloadCom.GetPayloadEntity(_world);
		if (payloadEntity == null)
		{
			return -1f;
		}
		float3 logicPos = payloadEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		float3 logicPos2 = scoreEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		return math.distance(logicPos, logicPos2);
	}

	private void PickUp(World _world, PayloadGameModeComponent _payloadCom, uint _groupId)
	{
		EnsureBindTrans(_world, _payloadCom);
		if (!(null == mBindTrans))
		{
			Entity scoreEntity = _payloadCom.GetScoreEntity(_world, _groupId);
			if (scoreEntity != null)
			{
				Transform transformSocket = ((IViewExtend)scoreEntity.GetEntityActor<InteractEntityActor4Client>()).GetTransformSocket(string.Empty);
				mCachedParentTrans = transformSocket.parent;
				transformSocket.parent = mBindTrans;
				transformSocket.localPosition = Vector3.zero;
				transformSocket.localEulerAngles = Vector3.zero;
				_payloadCom.HoldingTeamGroupIdRend = _groupId;
				SetScoreEntityColor(_groupId, _isPickUp: true);
			}
		}
	}

	private void DropDown(World _world, PayloadGameModeComponent _payloadCom, uint _groupId, Vector3 _pos)
	{
		SetScoreEntityColor(_groupId, _isPickUp: false);
		Entity scoreEntity = _payloadCom.GetScoreEntity(_world, _groupId);
		_payloadCom.HoldingTeamGroupIdRend = 0u;
		if (scoreEntity != null)
		{
			Transform transformSocket = ((IViewExtend)scoreEntity.GetEntityActor<InteractEntityActor4Client>()).GetTransformSocket(string.Empty);
			ScoreEntityGrounding(_world, scoreEntity, transformSocket, _pos);
		}
	}

	private void EnsureBindTrans(World _world, PayloadGameModeComponent _payloadCom)
	{
		if (null == mBindTrans)
		{
			Entity payloadEntity = _payloadCom.GetPayloadEntity(_world);
			if (payloadEntity != null && payloadEntity.GetEntityActor<IEntityActor>() is IViewExtend viewExtend)
			{
				mBindTrans = viewExtend.GetTransformSocket("CarryPoint");
			}
		}
	}

	private void ScoreEntityGrounding(World _world, Entity _entity, Transform _trans, Vector3 _pos)
	{
		if (!(_trans == null))
		{
			_trans.parent = mCachedParentTrans;
			Vector3 halfExtents = _trans.GetComponentInChildren<BoxCollider>().size * 0.5f;
			if (Physics.BoxCast(_pos + (halfExtents.y + 2f) * Vector3.up, halfExtents, Vector3.down, out var hitInfo, _trans.rotation, 10f, PhysicsLayerDefine.GetAoeGroundCheckFlag() << 6))
			{
				_trans.position = new Vector3(_pos.x, hitInfo.point.y, _pos.z);
			}
			else
			{
				_trans.position = _pos;
			}
			Quaternion quaternion2 = Quaternion.FromToRotation(_trans.up, Vector3.up);
			_trans.rotation = quaternion2 * _trans.rotation;
		}
	}

	private void ScoreEntityForceUp(World _world, PayloadGameModeComponent _payloadCom)
	{
		Entity scoreEntity = _payloadCom.GetScoreEntity(_world, _payloadCom.HoldingTeamGroupIdRend);
		if (scoreEntity != null)
		{
			Transform transformSocket = ((IViewExtend)scoreEntity.GetEntityActor<InteractEntityActor4Client>()).GetTransformSocket(string.Empty);
			Quaternion quaternion2 = Quaternion.FromToRotation(transformSocket.up, Vector3.up);
			transformSocket.rotation = quaternion2 * transformSocket.rotation;
		}
	}

	private void SetScoreEntityColor(uint _teamGroupId, bool _isPickUp)
	{
		PushCoverEffectController[] array;
		switch (_teamGroupId)
		{
		case 1u:
			array = mColorCtrl_1;
			break;
		case 2u:
			array = mColorCtrl_2;
			break;
		default:
			return;
		}
		if (array != null)
		{
			PushCoverEffectController[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].SetEmissionColorState(_isPickUp);
			}
		}
	}
}
