using Azur.Gameplay.Core.Net;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class RescueUpState : BaseState
{
	private float m_rescueProgress;

	private float m_sendMsgTimer;

	private const string RESCUE_OTHER_EFFCT_KEY = "pre_common_continuously_recovering";

	private int m_EffectId = -1;

	private bool m_Running;

	public override void OnReset()
	{
		Clear();
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			SendEndRescueNotify();
		}
		InputManager.RemoveKeyListener(EInputKeyType.EMainJump, OnJump);
		m_Running = false;
		DestroyRescueEffect();
		base.OnReset();
	}

	private void Clear()
	{
		m_rescueProgress = 0f;
		m_sendMsgTimer = 0f;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Rescue_Start", 0.25f);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Rescue, value: true);
		Clear();
		m_Running = true;
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			BattleManager.rescueCenter.SetLockingTarget(BattleManager.rescueCenter.CurrentHelpTargetId);
			InputManager.AddKeyListener(EInputKeyType.EMainJump, OnJump);
		}
		CreateRescueEffect();
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.Rescue, v: false);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Rescue, value: false);
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			SendRescueMessage();
			SendEndRescueNotify();
			BattleManager.rescueCenter.SetLockingTarget(-1);
			InputManager.RemoveKeyListener(EInputKeyType.EMainJump, OnJump);
		}
		m_Running = false;
		DestroyRescueEffect();
		base.Leave(toStateId);
	}

	public override void OnUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			float deltaTime = blackBoard.deltaTime;
			m_sendMsgTimer += deltaTime;
			if (AppConfigManager.IsPcPlatformForUI && !InputManager.GetKeyCache(EInputKeyType.EMainInteraction))
			{
				m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.Rescue, v: false);
				m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Rescue, value: false);
			}
			PlayerEntity playerEntity = AzurWorld.playerMgr.myPlayerData.playerEntity?.GetEntity<PlayerEntity>();
			if (playerEntity != null && playerEntity.data.playerMoveAxis.magnitude > 0.25f)
			{
				m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.Rescue, v: false);
				m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Rescue, value: false);
			}
			m_rescueProgress += deltaTime * BattleConfigManager.Data.otherRescueSpeed;
			EntityHandle currentHelpTarget = BattleManager.rescueCenter.CurrentHelpTarget;
			if (currentHelpTarget == null || currentHelpTarget.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.OverHurt)
			{
				m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.Rescue, v: false);
				m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Rescue, value: false);
			}
			if (m_sendMsgTimer > 0.5f)
			{
				SendRescueMessage();
			}
		}
	}

	private void OnJump(bool ispress)
	{
		if (ispress)
		{
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.Rescue, v: false);
			m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Rescue, value: false);
		}
	}

	private void SendRescueMessage()
	{
		if (m_rescueProgress > 0f)
		{
			EntityHandle currentHelpTarget = BattleManager.rescueCenter.CurrentHelpTarget;
			if (currentHelpTarget != null)
			{
				_ = currentHelpTarget.GetEntity<AliveEntity>().data.entityId;
				CSRescueObj cSRescueObj = ProtoFactory.Get<CSRescueObj>();
				CSRescueObj.RescueInfo rescueInfo = ProtoFactory.Get<CSRescueObj.RescueInfo>();
				rescueInfo.fromUuid = m_entity.GetEntity<AliveEntity>().data.UUID;
				rescueInfo.tarUuid = currentHelpTarget.GetEntity<AliveEntity>().data.UUID;
				rescueInfo.val = (uint)(m_rescueProgress * 100f);
				cSRescueObj.rescueInfos.Add(rescueInfo);
				NetManager.SendMessage(CSProtoIDType.CSProtoRescueObj, cSRescueObj, null, isMask: false);
			}
		}
		Clear();
	}

	private void SendEndRescueNotify()
	{
		if (m_Running)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoRescueCancel, null, null, isMask: false);
		}
	}

	private void CreateRescueEffect()
	{
		if (m_EffectId <= 0)
		{
			m_EffectId = MediaPackUtility.MediaPackPlay("pre_common_continuously_recovering", m_entity, -1f, EEffectBindType.Local);
		}
	}

	private void DestroyRescueEffect()
	{
		if (m_EffectId > 0)
		{
			MediaPackUtility.MediaPackRemove(m_entity, m_EffectId);
			m_EffectId = -1;
		}
	}
}
