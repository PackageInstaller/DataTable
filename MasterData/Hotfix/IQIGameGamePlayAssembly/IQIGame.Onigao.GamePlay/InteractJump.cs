using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class InteractJump
{
	private List<EntityParamLedgeData> _ledgeDatas = new List<EntityParamLedgeData>();

	private List<LevelPlayBaseEntity> _ledgeEntitys = new List<LevelPlayBaseEntity>();

	private float _checkTime;

	private bool _isSendingJumpRequest;

	public bool active { get; protected set; }

	public int jumpDistance { get; protected set; }

	public int jumpHeight { get; protected set; }

	public LevelPlayRegionController regionCtrl { get; protected set; }

	public InteractStateOperational stateOperational { get; protected set; }

	public LevelPlayBaseEntity ledgeEntity { get; protected set; }

	public Vector3 endPos { get; set; }

	public InteractJump(InteractStateOperational stateOperational)
	{
		this.stateOperational = stateOperational;
		regionCtrl = stateOperational.regionCtrl;
	}

	public void AddFromLedgeData(EntityParamLedgeData ledgeData, LevelPlayBaseEntity entity)
	{
		active = true;
		_ledgeDatas.Add(ledgeData);
		_ledgeEntitys.Add(entity);
		jumpDistance = ledgeData.jumpDistance;
		jumpHeight = ledgeData.jumpHeight;
		ledgeEntity = entity;
	}

	public void RemoveFromLedgeData(EntityParamLedgeData ledgeData, LevelPlayBaseEntity entity)
	{
		_ledgeDatas.Remove(ledgeData);
		_ledgeEntitys.Remove(entity);
		if (_ledgeDatas.Count > 0)
		{
			ledgeData = _ledgeDatas.get_Item(_ledgeDatas.Count - 1);
			entity = _ledgeEntitys.get_Item(_ledgeEntitys.Count - 1);
			jumpDistance = ledgeData.jumpDistance;
			jumpHeight = ledgeData.jumpHeight;
			ledgeEntity = entity;
		}
		else
		{
			active = false;
			_checkTime = 0f;
			_isSendingJumpRequest = false;
		}
	}

	public void Update(float deltaTime)
	{
		if (!active)
		{
			return;
		}
		if (!stateOperational.isMoving)
		{
			_checkTime = 0f;
		}
		else
		{
			if (_isSendingJumpRequest)
			{
				return;
			}
			if (ledgeEntity == null || ledgeEntity.GetDynEntityData() == null)
			{
				ledgeEntity = null;
				return;
			}
			float y = regionCtrl.entityCtrl.GetMainCharacter().transform.eulerAngles.y;
			int rotationYFromInt = GameMathUtil.GetRotationYFromInt(ledgeEntity.dirEuler);
			if (!GameMathUtil.IsAxisRotationInRange(y, rotationYFromInt, 45f))
			{
				_checkTime = 0f;
				return;
			}
			_checkTime += deltaTime;
			if (_checkTime >= 0.2f)
			{
				_checkTime = 0f;
				_isSendingJumpRequest = true;
				StartJump().Forget();
			}
		}
	}

	private async UniTaskVoid StartJump()
	{
		stateOperational.StopCharacterMove(stopAnimationNow: true);
		if (!regionCtrl.entityCtrl.CheckInTriggerRect(ledgeEntity, ignoreTriggerHeight: true))
		{
			_isSendingJumpRequest = false;
			return;
		}
		Vector3 forward = regionCtrl.entityCtrl.GetMainCharacter().transform.forward;
		regionCtrl.playerCharacterCtrl.Standby(StandbyStateLockReason.ReadyToJump);
		CNetLevelLogic.JumpResultData jumpResultData = await CLevelLogicModule.NetCore.CS_Jump(stateOperational.interactJump.ledgeEntity.id, forward.x, forward.z);
		regionCtrl.playerCharacterCtrl.QuitStandby(StandbyStateLockReason.ReadyToJump);
		if (jumpResultData.IsSuccess)
		{
			stateOperational.interactJump.endPos = GameMathUtil.LogicPos2UnityPos(jumpResultData.x, jumpResultData.y, jumpResultData.z);
			stateOperational.ChangeState(LevelInteractState.Jump);
		}
		else
		{
			LogGame.LogError("逻辑层判定跳跃失败。code：" + jumpResultData.code);
		}
		_isSendingJumpRequest = false;
	}
}
