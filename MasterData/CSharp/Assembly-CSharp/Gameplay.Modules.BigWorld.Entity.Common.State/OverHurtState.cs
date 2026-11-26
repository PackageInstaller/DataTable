using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.World.WorldInteract;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class OverHurtState : BaseState
{
	public static string OverHurt_STATE_KEY = "OverHurt";

	public static string OVER_HURT_ENTITYID = "OverHurtEntity";

	public static int RESCUE_INTERACT_ID = 10000;

	private float m_LastPressTime;

	private float m_rescueProgress;

	private float m_sendMsgTimer;

	private int m_interactSId;

	public override void OnReset()
	{
		Clear();
		if (m_interactSId > 0)
		{
			AzurWorld.InteractMgr.RemoveVirtualPointWorldInteract(m_interactSId);
			m_interactSId = -1;
		}
		BattleManager.rescueCenter.RemoveCanRescueEntity(m_entity.GetEntity<AliveEntity>().data.entityId);
		InputManager.RemoveKeyListener(EInputKeyType.EMainAttack, OnClickMainAttack);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.RescueSelfBtnClick, OnClickUIBtn);
		UnRegisterOverHurtHud();
		m_LastPressTime = 0f;
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.CanRescueSelfChange);
		}
		base.OnReset();
	}

	private void Clear()
	{
		m_rescueProgress = 0f;
		m_sendMsgTimer = 0f;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OverHurt, value: true);
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Stun", 0.25f);
		m_entity.GetEntity<AliveEntity>().state.lockState = true;
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
		{
			if (AppConfigManager.IsPcPlatformForUI)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue(OVER_HURT_ENTITYID, m_entity.GetEntity<AliveEntity>().data.entityId);
				WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddVirtualPointWorldInteract(m_entity.GetEntity<AliveEntity>().data.transform.position, RESCUE_INTERACT_ID, null, commonArgs);
				if (worldInteractObject != null)
				{
					m_interactSId = worldInteractObject.GetSID();
				}
			}
			BattleManager.rescueCenter.AddCanRescueEntity(m_entity.GetEntity<AliveEntity>().data.entityId);
		}
		else
		{
			if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
			{
				InputManager.AddKeyListener(EInputKeyType.EMainAttack, OnClickMainAttack);
			}
			else
			{
				EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.RescueSelfBtnClick, OnClickUIBtn);
			}
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.CanRescueSelfChange);
		}
		RegisterOverHurtHud();
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().state.lockState = false;
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OverHurt, value: false);
		if (m_interactSId > 0)
		{
			AzurWorld.InteractMgr.RemoveVirtualPointWorldInteract(m_interactSId);
			m_interactSId = -1;
		}
		BattleManager.rescueCenter.RemoveCanRescueEntity(m_entity.GetEntity<AliveEntity>().data.entityId);
		InputManager.RemoveKeyListener(EInputKeyType.EMainAttack, OnClickMainAttack);
		UnRegisterOverHurtHud();
		m_LastPressTime = 0f;
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.CanRescueSelfChange);
		}
		base.Leave(toStateId);
	}

	public override void OnUpdate()
	{
		RefreshHud();
		if (m_entity.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
		{
			AzurWorld.InteractMgr.ModifyVirtualPointPosition(m_interactSId, m_entity.GetEntity<AliveEntity>().data.GetPosition());
			return;
		}
		float deltaTime = blackBoard.deltaTime;
		m_sendMsgTimer += deltaTime;
		m_rescueProgress += BattleConfigManager.Data.autoRescueSpeed * deltaTime;
		if (m_sendMsgTimer > 0.5f)
		{
			SendRescueMessage();
		}
	}

	private void OnClickMainAttack(bool ispress)
	{
		if (ispress && TimeManager.globalTime - m_LastPressTime > BattleConfigManager.Data.selfRescueCd)
		{
			m_rescueProgress += BattleConfigManager.Data.selfRescueSpeed;
			m_LastPressTime = TimeManager.globalTime;
		}
	}

	private void OnClickUIBtn(EBattleEvents id, VarList args)
	{
		if (TimeManager.globalTime - m_LastPressTime > BattleConfigManager.Data.selfRescueCd)
		{
			m_rescueProgress += BattleConfigManager.Data.selfRescueSpeed;
			m_LastPressTime = TimeManager.globalTime;
		}
	}

	private void SendRescueMessage()
	{
		if (m_rescueProgress > 0f)
		{
			CSRescueObj cSRescueObj = ProtoFactory.Get<CSRescueObj>();
			CSRescueObj.RescueInfo rescueInfo = ProtoFactory.Get<CSRescueObj.RescueInfo>();
			rescueInfo.fromUuid = m_entity.GetEntity<AliveEntity>().data.UUID;
			rescueInfo.tarUuid = m_entity.GetEntity<AliveEntity>().data.UUID;
			rescueInfo.val = (uint)(m_rescueProgress * 100f);
			cSRescueObj.rescueInfos.Add(rescueInfo);
			NetManager.SendMessage(CSProtoIDType.CSProtoRescueObj, cSRescueObj, null, isMask: false);
		}
		Clear();
	}

	private void RegisterOverHurtHud()
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.HeroOverHurt);
		FloatBarToken floatBarToken = ClassManager.Get<FloatBarToken>();
		floatBarToken.owner = m_entity;
		floatBarToken.current = m_entity.GetEntity<AliveEntity>().data.aliveProperty.RescueVal;
		floatBarToken.max = 10000f;
		commonArgs.SetValue("userToken", (WorldHudDefine.IUserTokenData)floatBarToken);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.RegisterHud, commonArgs);
		commonArgs.Free();
		commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.NameBar);
		commonArgs.SetValue("show", value: false);
		commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.EnterOverHurtState);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ShowHud, commonArgs);
		commonArgs.Free();
	}

	private void UnRegisterOverHurtHud()
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.HeroOverHurt);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.UnRegisterHud, commonArgs);
		commonArgs.Free();
		commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.NameBar);
		commonArgs.SetValue("show", value: true);
		commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.EnterOverHurtState);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ShowHud, commonArgs);
		commonArgs.Free();
	}

	private void RefreshHud()
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.HeroOverHurt);
		FloatBarToken floatBarToken = ClassManager.Get<FloatBarToken>();
		floatBarToken.owner = m_entity;
		floatBarToken.current = m_entity.GetEntity<AliveEntity>().data.aliveProperty.RescueVal;
		floatBarToken.max = 10000f;
		commonArgs.SetValue("userToken", (WorldHudDefine.IUserTokenData)floatBarToken);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.RefreshHUD, commonArgs);
		commonArgs.Free();
	}
}
