using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountPetStrategy : MountStrategy
{
	public override void Initialize(MountEntity entity)
	{
		base.Initialize(entity);
	}

	public override void InitCom()
	{
		base.InitCom();
		MountPetProperty mountPetProperty = m_entity.data.mountProperty as MountPetProperty;
		m_entity.OnSetStarColor(mountPetProperty.StarColorId);
	}

	public override async UniTask InitSystem(CancellationToken? token = null)
	{
		base.InitSystem(token);
		await m_entity.AddSystem(ClassManager.Get<MountRenderSystem>(), token);
		await m_entity.AddSystem(ClassManager.Get<MountSearchSystem>(), token);
		await m_entity.AddSystem(ClassManager.Get<AliveBoneShakerSystem>(), token);
		await m_entity.AddSystem(ClassManager.Get<RailMoveSystem>(), token);
		await m_entity.AddSystem(ClassManager.Get<KiboCatchAimSystem_KiBo>(), token);
	}

	public override void EnterRideSetRider()
	{
		base.EnterRideSetRider();
	}

	public override void RideOffSetRider()
	{
		base.RideOffSetRider();
	}

	protected override void ReplaceMount(MountElementArgs mountElementArgs)
	{
		base.ReplaceMount(mountElementArgs);
	}

	public override void ForceEnterRide()
	{
		base.ForceEnterRide();
	}

	public override void AttachSaddle()
	{
		if (m_entity.data.saddle != null && m_entity.data.saddle != null)
		{
			Transform transform = m_entity.data.saddle.GetTransform(m_entity.data.mountControlConfig.saddlePoint);
			AliveEntity aliveEntity = m_entity.data.rider?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				aliveEntity.data.transform.SetParent(transform);
				aliveEntity.data.transform.localPosition = Vector3.zero;
				aliveEntity.data.transform.localRotation = Quaternion.identity;
				aliveEntity.characterMovement.rootTransform.localPosition = Vector3.zero;
			}
		}
	}

	public override void RefreshFlashParam(bool flashParam)
	{
		if (m_entity.data.createMountData.mountType != EMountType.Kibo)
		{
			return;
		}
		if (flashParam)
		{
			if (m_entity.data.flashParamMediaPackId <= 0)
			{
				m_entity.data.flashParamMediaPackId = MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_MUTE").value, m_entity.MountEntityHandle, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
			}
		}
		else if (m_entity.data.flashParamMediaPackId > 0)
		{
			MediaPackUtility.MediaPackRemove(m_entity.MountEntityHandle, m_entity.data.flashParamMediaPackId);
			m_entity.data.flashParamMediaPackId = 0;
		}
	}

	protected override void GetOnMainControlMount(MountElementArgs mountElementArgs)
	{
		if (m_entity.data.createMountData.mountType == EMountType.Kibo)
		{
			RefreshFlashParam(m_entity.data.createMountData.flashParam);
		}
		if (m_entity.data.rider == null)
		{
			return;
		}
		GlideParagliderStaminaInit();
		RefreshSkillCd();
		m_entity.InitMoveType();
		m_entity.data.readyCallback = mountElementArgs.readyCallback;
		m_entity.data.rideForce = mountElementArgs.isForce;
		m_entity.state.globalData.flyVerticalDir = 0;
		WorldMapPlayerMountStatusType worldMapPlayerMountStatusType = (WorldMapPlayerMountStatusType)mountElementArgs.mountStatus;
		if (Macro.IsBattleSimulator && m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Glide)
		{
			worldMapPlayerMountStatusType = WorldMapPlayerMountStatusType.WmpmstGlide;
		}
		m_entity.data.controlProperty.currentMoveType = TranslateMoveType(worldMapPlayerMountStatusType);
		if (!m_entity.data.controlProperty.IsValidMoveType(m_entity.data.controlProperty.currentMoveType))
		{
			MJLog.LogError("[坐骑] configName:{0} InValidMountStatus:{1}", m_entity.data.configName, worldMapPlayerMountStatusType, ELogModule.PlayerUnit);
		}
		m_entity.data.mountStatus = worldMapPlayerMountStatusType;
		HeroEntity entity = m_entity.data.rider.GetEntity<HeroEntity>();
		entity.data.SetMountPetEntity(m_entity.BindHandle);
		SetSelfColliderActive(active: true);
		(m_entity.model as ICollider)?.GetAllCollider((Collider p, int colliderIndex) =>
		{
			CollisionManager.SetEntityForCollider(p, m_entity.data.rider);
		});
		bool flag = entity.state.IsSwimming();
		if (m_entity.data.isMainControl)
		{
			entity.state.ChangeState(EFsmStateType.Ride);
		}
		else
		{
			entity.state.ChangeStateFromService(EFsmStateType.Entry, EFsmStateType.Ride);
		}
		if (!mountElementArgs.isForce)
		{
			if (flag)
			{
				m_entity.state.ChangeState(EFsmStateType.RideOnW);
			}
			else
			{
				m_entity.state.ChangeState(EFsmStateType.RideOn);
			}
		}
		else
		{
			if (m_entity.data.isMainControl)
			{
				ForceEnterRide();
			}
			PlaySwitchMountEffect();
		}
		ReplaceMount(mountElementArgs);
	}

	private void GlideParagliderStaminaInit()
	{
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(m_entity.data.UUID);
		if (pet != null && pet.paragliderDismountTime > 0.0)
		{
			BaseMountProperty mountProperty = m_entity.data.mountProperty;
			float a = (float)((double)TimeManager.globalTime - pet.paragliderDismountTime);
			float a2 = pet.paragliderDismountStamina + mountProperty.paragliderStaminaRecover * Mathf.Max(a, 0f);
			a2 = Mathf.Min(a2, mountProperty.paragliderMaxStamina);
			m_entity.data.SetParagliderStamina(a2);
			pet.paragliderDismountTime = 0.0;
		}
	}

	private void RefreshSkillCd()
	{
		foreach (SkillProperty.Skill skill in m_entity.data.skillProperty.skills)
		{
			(float, int) skillCDTime = SkillCDManager.GetSkillCDTime(m_entity.data.UUID, skill.id);
			int item = skillCDTime.Item2;
			skill.coolDown.currentChargeCount = ((item > 0) ? item : 0);
			float item2 = skillCDTime.Item1;
			float num = item2 - TimeManager.globalTime;
			if (item2 < 0f || num < 0f)
			{
				SkillCDManager.SetSkillCoolTime(m_entity.data, skill.id, 0f);
				continue;
			}
			num = Mathf.Min(num, skill.coolDown.coolDown);
			SkillCDManager.SetSkillCoolTime(m_entity.data, skill.id, num);
		}
	}

	protected override void GetOffMainControlMount(OutMountArgs outMountArgs)
	{
		m_entity.data.outCallback = outMountArgs.outCallback;
		m_entity.data.mountStatus = WorldMapPlayerMountStatusType.WmpmstDefault;
		if (outMountArgs.castSkill)
		{
			HeroEntity heroEntity = m_entity.data.rider?.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				RideOff();
				m_entity.handler.skillEventHandler.RegisterSkillStopHandler(OnSkillStopEvent);
				if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
				{
					heroEntity.CrossFade("RideOff");
					heroEntity.state.ForceChangeState(EFsmStateType.RideOff);
				}
				else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
				{
					heroEntity.CrossFade("RideOff");
					heroEntity.state.ForceChangeState(EFsmStateType.FlyRideOff);
				}
				else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.HookAir)
				{
					heroEntity.CrossFade("RideOff_H");
					heroEntity.state.ForceChangeState(EFsmStateType.FlyRideOff);
				}
				else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Glide)
				{
					heroEntity.CrossFade("RideOff_P");
					heroEntity.state.ForceChangeState(EFsmStateType.FlyRideOff);
				}
				if (m_isMainContralRide)
				{
					RiderCameraTacticsManager.RideCameraReset(force: false);
				}
				m_isMainContralRide = false;
				heroEntity.data.SetMountPetEntity(null);
			}
		}
		else if (outMountArgs.isForce)
		{
			HeroEntity heroEntity2 = m_entity.data.rider?.GetEntity<HeroEntity>();
			if (heroEntity2 != null)
			{
				heroEntity2.SetPosition(m_entity.data.transform.position);
				RideOff();
				m_entity.state.ForceChangeState(EFsmStateType.Leave);
				heroEntity2.state.lockState = false;
				heroEntity2.state.SetTrigger(heroEntity2.state.globalData.Idle);
				heroEntity2.state.lockState = true;
				heroEntity2.data.animator.Play("Idle");
				heroEntity2.data.SetMountPetEntity(null);
			}
			LeaveRide();
		}
		else
		{
			Entity entity = m_entity.data.rider?.entity;
			if (entity != null && entity.state.GetCurrentStateType() == EFsmStateType.Ride)
			{
				m_entity.data.animator.SetBool(AnimParamHash.Dismount, value: true);
				m_entity.state.SetTrigger(m_entity.state.globalData.Dismount);
			}
		}
	}

	private void OnSkillStopEvent(SkillStopInfo info)
	{
		if (m_entity.IsValid())
		{
			state.ForceChangeState(EFsmStateType.Leave);
			LeaveRide();
			AzurWorld.mountMgr.HandleMountAfterSkillLeave();
		}
	}
}
