#define LOG_WARNING
#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class CombatActorWeapon : CombatActor
{
	private Entity _weaponOwnerEntity;

	private bool m_HasAttachedMeshToOwner;

	protected WeaponFSMComponent WeaponFsmComp;

	private IWeaponActor m_WeaponActor;

	private uint weaponId;

	public bool bDelayInitFsmWaitingForOwnerMark;

	private float isJustAfterAdsTimer;

	private WeaponEffectCue weaponEffectCue;

	private EWeaponBattleState _weaponBattleState = EWeaponBattleState.GunNotRaise;

	private int GunRaiseCount;

	private float DelayExitADSTime;

	private float DelayExitADSTimer;

	private bool bDelayAutoTryCancelRaiseGun;

	private WeaponFireLogicData weaponFireLogicData;

	public bool HasAttachedMeshToOwner
	{
		get
		{
			return m_HasAttachedMeshToOwner;
		}
		set
		{
			m_HasAttachedMeshToOwner = value;
		}
	}

	public Entity WeaponOwnerEntity
	{
		get
		{
			if (_weaponOwnerEntity == null)
			{
				WeaponCurrentStateComponent component = AttachedEntity.GetComponent<WeaponCurrentStateComponent, Game>();
				if (component != null)
				{
					uint ownerEntityID = component.OwnerEntityID;
					_weaponOwnerEntity = AttachedWorld.GetEntity(ownerEntityID);
					_ = _weaponOwnerEntity;
				}
			}
			return _weaponOwnerEntity;
		}
	}

	public IEntityActor WeaponOwnerActor => AttachedWorld?.GetEntityActor<IEntityActor>(WeaponOwnerEntity);

	public IWeaponActor WeaponActor
	{
		get
		{
			if (m_WeaponActor == null)
			{
				m_WeaponActor = AttachedWorld?.GetEntityActor<IWeaponActor>(AttachedEntity);
			}
			return m_WeaponActor;
		}
	}

	public uint WeaponId
	{
		get
		{
			if (weaponId == 0)
			{
				weaponId = AttachedEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			}
			return weaponId;
		}
	}

	private MovementFSMComponent MovementFSMComp
	{
		get
		{
			if (WeaponOwnerEntity == null)
			{
				return null;
			}
			return WeaponOwnerEntity.GetComponent<MovementFSMComponent, Game>();
		}
	}

	private PlayerInputComponent ValidPlayerInputComp
	{
		get
		{
			if (WeaponOwnerEntity != null && WeaponOwnerEntity.HasTag(46))
			{
				return AttachedWorld.GetEntity(WeaponOwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId).GetComponent<PlayerInputComponent, Game>();
			}
			return null;
		}
	}

	public bool IsDashingMove
	{
		get
		{
			if (MovementFSMComp != null)
			{
				return MovementFSMComp.MoveState == EMoveState.DashMove;
			}
			Log.Warning($"CombatActorWeapon {_weaponOwnerEntity?.ID} get owner is null or MovementFSMComp == null!");
			return false;
		}
	}

	public bool IsVaultMove
	{
		get
		{
			if (MovementFSMComp != null)
			{
				return MovementFSMComp.MoveState == EMoveState.VaultMove;
			}
			Log.Warning($"CombatActorWeapon {_weaponOwnerEntity?.ID} get owner is null or MovementFSMComp == null!");
			return false;
		}
	}

	public bool IsGallopInput => ValidPlayerInputComp?.IsGallop ?? false;

	public bool IsFiringInput
	{
		get
		{
			if (MovementFSMComp.MoveState == EMoveState.VaultMove)
			{
				return false;
			}
			Entity weaponOwnerEntity = WeaponOwnerEntity;
			if (weaponOwnerEntity != null && (GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, weaponOwnerEntity.ID, EStatusEffectType.Stun) || GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, weaponOwnerEntity.ID, EStatusEffectType.Freeze) || GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, weaponOwnerEntity.ID, EStatusEffectType.BlockShoot)))
			{
				return false;
			}
			return ValidPlayerInputComp?.IsFiring ?? false;
		}
	}

	public bool IsStartFireInput
	{
		get
		{
			if (MovementFSMComp.MoveState == EMoveState.VaultMove)
			{
				return false;
			}
			Entity weaponOwnerEntity = WeaponOwnerEntity;
			if (weaponOwnerEntity != null && (GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, weaponOwnerEntity.ID, EStatusEffectType.Stun) || GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, weaponOwnerEntity.ID, EStatusEffectType.Freeze) || GamePlayStaticUtils.IsInStatusEffect(AttachedWorld, weaponOwnerEntity.ID, EStatusEffectType.BlockShoot)))
			{
				return false;
			}
			PlayerInputComponent validPlayerInputComp = ValidPlayerInputComp;
			if (validPlayerInputComp != null)
			{
				if (WeaponOwnerEntity != null && WeaponOwnerEntity.IsAutonomousEntity(AttachedWorld))
				{
					_ = validPlayerInputComp.IsStartFire;
				}
				return validPlayerInputComp.IsStartFire;
			}
			return false;
		}
	}

	public bool IsStopFire => ValidPlayerInputComp?.IsStopFire ?? false;

	public bool IsAiming
	{
		get
		{
			WeaponFireStateComponent weaponFireStateComponent = AttachedEntity?.GetComponent<WeaponFireStateComponent, Game>();
			if (weaponFireStateComponent == null)
			{
				Log.Warning("[CombatActorWeapon] WeaponFireStateComponent == null");
				return false;
			}
			return weaponFireStateComponent.m_IsAiming;
		}
		set
		{
			WeaponFireStateComponent weaponFireStateComponent = AttachedEntity?.GetComponent<WeaponFireStateComponent, Game>();
			if (weaponFireStateComponent != null)
			{
				weaponFireStateComponent.m_IsAiming = value;
			}
		}
	}

	public bool IsSkillDominate
	{
		get
		{
			WeaponFireStateComponent weaponFireStateComponent = AttachedEntity?.GetComponent<WeaponFireStateComponent, Game>();
			if (weaponFireStateComponent == null)
			{
				Log.Warning("[CombatActorWeapon] WeaponFireStateComponent == null");
				return false;
			}
			return weaponFireStateComponent.m_IsSkillDominateWeapon;
		}
	}

	public bool IsAimingInput
	{
		get
		{
			PlayerInputComponent validPlayerInputComp = ValidPlayerInputComp;
			if (validPlayerInputComp != null)
			{
				if (WeaponFireUtil.CantReload(AttachedWorld, AttachedEntity))
				{
					return false;
				}
				return validPlayerInputComp.IsAiming;
			}
			return false;
		}
	}

	public bool IsOpenAim
	{
		get
		{
			PlayerInputComponent validPlayerInputComp = ValidPlayerInputComp;
			if (validPlayerInputComp != null)
			{
				if (WeaponFireUtil.CantReload(AttachedWorld, AttachedEntity))
				{
					return false;
				}
				return validPlayerInputComp.IsOpenAim;
			}
			return false;
		}
	}

	public bool IsReloadInput
	{
		get
		{
			PlayerInputComponent validPlayerInputComp = ValidPlayerInputComp;
			if (validPlayerInputComp != null)
			{
				if (WeaponFireUtil.CantReload(AttachedWorld, AttachedEntity))
				{
					return false;
				}
				return validPlayerInputComp.IsReAmmo;
			}
			return false;
		}
	}

	public bool IsCancelChargeInput => ValidPlayerInputComp?.IsCancelCharge ?? false;

	public bool IsSubFiringInput => ValidPlayerInputComp?.IsSubFiring ?? false;

	protected CombatActorWeapon(World pWorld, Entity wpEntity)
		: base(pWorld, wpEntity)
	{
		weaponEffectCue = new WeaponEffectCue();
	}

	public BaseFireLogicComponent GetWeaponFireLogicByMode()
	{
		return AttachedEntity.GetComponent<WeaponParamLocalComponent, Game>().AllFireLogics[0];
	}

	public override void OnInitialize(params object[] args)
	{
		base.OnInitialize(args);
		InitWeaponFsm();
		InitializeGetBaseFireLogicData();
		ClipDataComponent component = AttachedEntity.GetComponent<ClipDataComponent, Game>();
		component.OnAmmoCountChanged = (ClipDataComponent.OnAmmoCountChangedDelegate)Delegate.Combine(component.OnAmmoCountChanged, new ClipDataComponent.OnAmmoCountChangedDelegate(OnFirstAmmoCountChange));
		AttachedEntity.GetComponent<ClipDataComponent, Game>().OnRep_FirstAmmoCount.AddOnRepListener(OnFirstAmmoCountChange);
	}

	private void OnFirstAmmoCountChange(ushort oldAmmoCount, ushort newAmmoCount)
	{
		if (!IsAutonomousEntity())
		{
			return;
		}
		float finalValue = 0f;
		bool foundSuccess = false;
		NotPropertyValueUtil.GetFinalCurrentWeaponClipMaxAmmoByRoleAndWeapon(AttachedWorld, WeaponOwnerEntity, AttachedEntity, ref finalValue, ref foundSuccess);
		if (!foundSuccess)
		{
			return;
		}
		if ((float)(int)newAmmoCount >= finalValue)
		{
			if (AttachedWorld.IsRunningDedicatedServer())
			{
				MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
				oneObject.Init(7);
				PassiveSkillUtils.DoCommand(AttachedWorld, WeaponOwnerEntity.ID, WeaponOwnerEntity.ID, CommandID.EOnMoveStateEnter, oneObject);
			}
		}
		else if ((float)(int)oldAmmoCount >= finalValue && (float)(int)newAmmoCount < finalValue && AttachedWorld.IsRunningDedicatedServer())
		{
			MoveStateExitCommandArgs oneObject2 = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject2.Init(7);
			PassiveSkillUtils.DoCommand(AttachedWorld, WeaponOwnerEntity.ID, WeaponOwnerEntity.ID, CommandID.EOnMoveStateExit, oneObject2);
		}
	}

	protected void InitWeaponFsm()
	{
		WeaponFsmComp = AttachedEntity.GetComponent<WeaponFSMComponent, Game>();
		if (WeaponFsmComp != null)
		{
			WeaponFsmComp.SetStartState_ByCurrentStates();
			if (WeaponOwnerEntity == null)
			{
				bDelayInitFsmWaitingForOwnerMark = true;
				Log.Publish($"[WeaponFSM] InitWeaponFsm | {AttachedEntity?.ID} but WeaponOwnerEntity is null, will delay init weapon fsm");
			}
			else
			{
				bDelayInitFsmWaitingForOwnerMark = false;
				InitWeaponFsmAfterOwnerEntityCreated();
				Log.Publish($"[WeaponFSM] InitWeaponFsm | {AttachedEntity?.ID}  OK");
			}
		}
		else
		{
			Log.Error("[WeaponFSM] InitWeaponFsm but WeaponFSMComponent is null");
		}
	}

	public void InitWeaponFsmAfterOwnerEntityCreated()
	{
		WeaponFsmComp.FSMInstance.Init();
		WeaponFsmComp.OnRep_CurrentBaseState.AddOnRepListener(OnRepWeaponFsmBaseStateChanged);
		WeaponFsmComp.OnRep_CurrentUpperAdditiveState.AddOnRepListener(OnRepWeaponFsmAimAdditiveStateChanged);
	}

	public override void OnShutDown()
	{
		Log.Publish($"[WeaponFSM] OnShutDown | {AttachedEntity?.ID}  OK");
		base.OnShutDown();
		bDelayInitFsmWaitingForOwnerMark = false;
		if (WeaponFsmComp != null)
		{
			WeaponFsmComp.OnRep_CurrentBaseState.RemoveOnRepListener(OnRepWeaponFsmBaseStateChanged);
			WeaponFsmComp.OnRep_CurrentUpperAdditiveState.RemoveOnRepListener(OnRepWeaponFsmAimAdditiveStateChanged);
			WeaponFsmComp.OnClear();
		}
		if (AttachedEntity != null)
		{
			ClipDataComponent component = AttachedEntity.GetComponent<ClipDataComponent, Game>();
			if (component != null)
			{
				component.OnAmmoCountChanged = (ClipDataComponent.OnAmmoCountChangedDelegate)Delegate.Remove(component.OnAmmoCountChanged, new ClipDataComponent.OnAmmoCountChangedDelegate(OnFirstAmmoCountChange));
				component.OnRep_FirstAmmoCount.RemoveOnRepListener(OnFirstAmmoCountChange);
			}
		}
		weaponEffectCue = null;
	}

	public override void OnExecute()
	{
		float currentFrameCommandFrameInterval = AttachedWorld.CurrentFrameCommandFrameInterval;
		if (bDelayInitFsmWaitingForOwnerMark && WeaponOwnerEntity != null)
		{
			bDelayInitFsmWaitingForOwnerMark = false;
			InitWeaponFsmAfterOwnerEntityCreated();
		}
		if (!bDelayInitFsmWaitingForOwnerMark)
		{
			CheckTickPlayerWeaponFireLogic(currentFrameCommandFrameInterval);
			TickSomeInput();
		}
		base.OnExecute();
		if (!bDelayInitFsmWaitingForOwnerMark)
		{
			TickWeaponFsm(currentFrameCommandFrameInterval);
			TickDelayAutoTryCancelRaiseGun(currentFrameCommandFrameInterval);
			TickIsJustAfterAds(currentFrameCommandFrameInterval);
		}
	}

	protected void TickWeaponFsm(float dt)
	{
		if (WeaponFsmComp == null)
		{
			return;
		}
		WeaponFSM fSMInstance = WeaponFsmComp.FSMInstance;
		if (fSMInstance == null)
		{
			Log.Error($"[Weapon] TickWeaponFsm but WeaponFsmComp.Fsm is null {fSMInstance == null} or FSMInstanceIsInited = {WeaponFsmComp.FSMInstanceIsInited}");
			return;
		}
		fSMInstance.OnLogic(dt);
		if (IsAutonomousEntity())
		{
			bool flag = false;
			WeaponLayerFSM layerFsm = fSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer);
			if (layerFsm != null)
			{
				flag = true;
				WeaponFsmComp.CurrentBaseState = layerFsm.ActiveStateName;
				WeaponFsmComp.CurrentBaseStateLocal = WeaponFsmComp.CurrentBaseState;
			}
			else
			{
				Log.Error("[Weapon] TickWeaponFsm but mainFsm is null");
			}
			WeaponLayerFSM layerFsm2 = fSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer);
			if (layerFsm2 != null)
			{
				flag = true;
				WeaponFsmComp.CurrentUpperAdditiveState = layerFsm2.ActiveStateName;
				WeaponFsmComp.CurrentUpperAdditiveStateLocal = WeaponFsmComp.CurrentUpperAdditiveState;
			}
			else
			{
				Log.Error("[Weapon] TickWeaponFsm but upperAdditiveFsm is null");
			}
			if (flag)
			{
				AttachedEntity.ModifyComponent<WeaponFSMComponent, Game>(1);
			}
		}
		GetWeaponAdditionOverheatComponent()?.Tick(dt, AttachedWorld, WeaponOwnerEntity, AttachedEntity);
		GetWeaponAdditionEnergyBuffComponent()?.Tick(dt, AttachedWorld, WeaponOwnerEntity, AttachedEntity);
		GetWeaponAdditionSpinUpComponent()?.Tick(dt, AttachedWorld, WeaponOwnerEntity, AttachedEntity);
		GetWeaponAdditionChargeComponent()?.Tick(dt, AttachedWorld, WeaponOwnerEntity, AttachedEntity);
	}

	public void StartIsJustAfterAds()
	{
		if (IsAutonomousEntity())
		{
			AttachedEntity.GetComponent<WeaponFireStateLocalComponent>().IsJustAfterAds = true;
			isJustAfterAdsTimer = 0f;
		}
	}

	public void StopIsJustAfterAds()
	{
		if (IsAutonomousEntity())
		{
			AttachedEntity.GetComponent<WeaponFireStateLocalComponent>().IsJustAfterAds = false;
		}
	}

	protected void TickIsJustAfterAds(float dt)
	{
		if (IsAutonomousEntity() && AttachedEntity.GetComponent<WeaponFireStateLocalComponent>().IsJustAfterAds)
		{
			isJustAfterAdsTimer += dt;
			if (isJustAfterAdsTimer > 1f)
			{
				StopIsJustAfterAds();
			}
			else if (!WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(AttachedEntity))
			{
				StopIsJustAfterAds();
			}
		}
	}

	public virtual void OnRepWeaponFsmBaseStateChanged(byte oldstate, byte newstate)
	{
		if (WeaponFsmComp == null)
		{
			return;
		}
		if (AttachedEntity.IsAutonomousEntity(AttachedWorld) && AttachedWorld.IsRunningClient())
		{
			if (WeaponFsmComp.CurrentBaseStateLocal == 0 || WeaponFsmComp.CurrentBaseStateLocal == 8)
			{
				WeaponFsmComp.RequestStateChange(AttachedWorld, EWeaponLayer.BaseLayer, newstate, AttachedEntity.ID);
			}
			else if (WeaponFsmComp.CurrentBaseState != WeaponFsmComp.CurrentBaseStateLocal)
			{
				WeaponFsmComp.RequestStateChange(AttachedWorld, EWeaponLayer.BaseLayer, WeaponFsmComp.CurrentBaseStateLocal, AttachedEntity.ID);
				if (ReliableMsgManager.Alloc(ReliableEventIndex<WeaponStateNotifyReliableMsg>.Index) is WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg)
				{
					weaponStateNotifyReliableMsg.RequestFrame = 0u;
					weaponStateNotifyReliableMsg.State = WeaponFsmComp.CurrentBaseStateLocal;
					weaponStateNotifyReliableMsg.WeaponLayer = EWeaponLayer.BaseLayer;
					weaponStateNotifyReliableMsg.WeaponEntityId = ((AttachedEntity != null) ? AttachedEntity.ID : 0u);
					weaponStateNotifyReliableMsg.OwnerRoleEntityId = ((WeaponOwnerEntity != null) ? WeaponOwnerEntity.ID : 0u);
					ReliableEventUtil.ClientSendReliableEvent(AttachedWorld, weaponStateNotifyReliableMsg);
				}
			}
		}
		else
		{
			WeaponFsmComp.RequestStateChange(AttachedWorld, EWeaponLayer.BaseLayer, newstate, AttachedEntity.ID);
		}
	}

	public virtual void OnRepWeaponFsmAimAdditiveStateChanged(byte oldstate, byte newstate)
	{
		if (WeaponFsmComp == null)
		{
			return;
		}
		if (AttachedEntity.IsAutonomousEntity(AttachedWorld) && AttachedWorld.IsRunningClient())
		{
			if (WeaponFsmComp.CurrentUpperAdditiveState != WeaponFsmComp.CurrentUpperAdditiveStateLocal)
			{
				WeaponFsmComp.RequestStateChange(AttachedWorld, EWeaponLayer.UpperAdditiveLayer, WeaponFsmComp.CurrentUpperAdditiveStateLocal, AttachedEntity.ID);
				if (ReliableMsgManager.Alloc(ReliableEventIndex<WeaponStateNotifyReliableMsg>.Index) is WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg)
				{
					weaponStateNotifyReliableMsg.RequestFrame = 0u;
					weaponStateNotifyReliableMsg.State = WeaponFsmComp.CurrentUpperAdditiveStateLocal;
					weaponStateNotifyReliableMsg.WeaponLayer = EWeaponLayer.UpperAdditiveLayer;
					weaponStateNotifyReliableMsg.WeaponEntityId = ((AttachedEntity != null) ? AttachedEntity.ID : 0u);
					weaponStateNotifyReliableMsg.OwnerRoleEntityId = ((WeaponOwnerEntity != null) ? WeaponOwnerEntity.ID : 0u);
					ReliableEventUtil.ClientSendReliableEvent(AttachedWorld, weaponStateNotifyReliableMsg);
				}
			}
		}
		else
		{
			WeaponFsmComp.RequestStateChange(AttachedWorld, EWeaponLayer.UpperAdditiveLayer, newstate, AttachedEntity.ID);
		}
	}

	public WeaponFSMState_Base GetCurrentWeaponState()
	{
		return WeaponStateUtil.GetWeaponActiveBaseState(WeaponFsmComp);
	}

	private void CheckTickPlayerWeaponFireLogic(float deltaTime)
	{
		if (AttachedWorld.IsRunningClient() && IsAutonomousEntity())
		{
			BaseFireLogicComponent weaponCurrentFireLogic = WeaponFireUtil.GetWeaponCurrentFireLogic(AttachedEntity);
			if (weaponCurrentFireLogic != null)
			{
				TickWeaponFireLogic_Autonomous(weaponCurrentFireLogic, deltaTime);
			}
		}
	}

	private void TickWeaponFireLogic_Autonomous(BaseFireLogicComponent fireLogic, float deltaTime)
	{
		if (fireLogic.FireLogicType == EWeaponFireLogicType.Instant)
		{
			if (!(fireLogic is WeaponFireLogicInstantComponent fireLogic2))
			{
				Log.Error($"[Weapon] {AttachedEntity?.ID} fireLogic={fireLogic} fireLogicInstant == null");
			}
			else
			{
				WeaponFireLogicInstant_Tick_Autonomous(fireLogic2, deltaTime);
			}
		}
	}

	private void WeaponFireLogicInstant_Tick_Autonomous(WeaponFireLogicInstantComponent fireLogic, float deltaTime)
	{
		if (AttachedWorld.IsRunningClient() && WeaponOwnerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId == AttachedEntity.ID)
		{
			WeaponRecoilManager.ShotFiredTick(AttachedWorld, AttachedEntity, fireLogic, deltaTime);
		}
	}

	private bool CheckValid()
	{
		if (AttachedEntity == null)
		{
			return false;
		}
		Entity entity = AttachedWorld.GetEntity(AttachedEntity.GetComponent<WeaponCurrentStateComponent, Game>().OwnerEntityID);
		if (entity == null)
		{
			return false;
		}
		if (entity.GetComponent<PlayerCurrentWeaponComponent>().CurrentWeaponEntityId != AttachedEntity.ID)
		{
			return false;
		}
		return true;
	}

	public WeaponAdditionOverheatComponent GetWeaponAdditionOverheatComponent()
	{
		WeaponAdditionOverheatComponent result = null;
		List<WeaponAdditionFireLogicComponent> list = AttachedEntity?.GetComponent<WeaponParamLocalComponent, Game>()?.AllAdditionFireLogics;
		if (list == null || list.Count == 0)
		{
			return result;
		}
		for (int i = 0; i < list.Count; i++)
		{
			WeaponAdditionFireLogicComponent weaponAdditionFireLogicComponent = list[i];
			if (weaponAdditionFireLogicComponent.AdditionFireLogicType == EWeaponAdditionFireLogicType.Overheat)
			{
				result = weaponAdditionFireLogicComponent as WeaponAdditionOverheatComponent;
			}
		}
		return result;
	}

	public WeaponAdditionSpinUpComponent GetWeaponAdditionSpinUpComponent()
	{
		WeaponAdditionSpinUpComponent result = null;
		List<WeaponAdditionFireLogicComponent> list = AttachedEntity?.GetComponent<WeaponParamLocalComponent, Game>()?.AllAdditionFireLogics;
		if (list == null || list.Count == 0)
		{
			return result;
		}
		for (int i = 0; i < list.Count; i++)
		{
			WeaponAdditionFireLogicComponent weaponAdditionFireLogicComponent = list[i];
			if (weaponAdditionFireLogicComponent.AdditionFireLogicType == EWeaponAdditionFireLogicType.SpinUp)
			{
				result = weaponAdditionFireLogicComponent as WeaponAdditionSpinUpComponent;
			}
		}
		return result;
	}

	public WeaponAdditionEnergyBuffComponent GetWeaponAdditionEnergyBuffComponent()
	{
		WeaponAdditionEnergyBuffComponent result = null;
		List<WeaponAdditionFireLogicComponent> list = AttachedEntity?.GetComponent<WeaponParamLocalComponent, Game>()?.AllAdditionFireLogics;
		if (list == null || list.Count == 0)
		{
			return result;
		}
		for (int i = 0; i < list.Count; i++)
		{
			WeaponAdditionFireLogicComponent weaponAdditionFireLogicComponent = list[i];
			if (weaponAdditionFireLogicComponent.AdditionFireLogicType == EWeaponAdditionFireLogicType.EnergyBuff)
			{
				result = weaponAdditionFireLogicComponent as WeaponAdditionEnergyBuffComponent;
			}
		}
		return result;
	}

	public WeaponAdditionChargeComponent GetWeaponAdditionChargeComponent()
	{
		WeaponAdditionChargeComponent result = null;
		List<WeaponAdditionFireLogicComponent> list = AttachedEntity?.GetComponent<WeaponParamLocalComponent, Game>()?.AllAdditionFireLogics;
		if (list == null || list.Count == 0)
		{
			return result;
		}
		for (int i = 0; i < list.Count; i++)
		{
			WeaponAdditionFireLogicComponent weaponAdditionFireLogicComponent = list[i];
			if (weaponAdditionFireLogicComponent.AdditionFireLogicType == EWeaponAdditionFireLogicType.Charge)
			{
				result = weaponAdditionFireLogicComponent as WeaponAdditionChargeComponent;
			}
		}
		return result;
	}

	public WeaponEffectCue GetWeaponEffectCue()
	{
		return weaponEffectCue;
	}

	private void TickSomeInput()
	{
		if (IsAutonomousEntity())
		{
			CheckPreInput();
			UpdateSomeInput();
		}
	}

	private void UpdateSomeInput()
	{
		PlayerInputComponent validPlayerInputComp = ValidPlayerInputComp;
		if (validPlayerInputComp == null)
		{
			ResetStopFireMark();
			return;
		}
		WeaponFireStateComponent weaponFireStateComponent = AttachedEntity?.GetComponent<WeaponFireStateComponent, Game>();
		if (weaponFireStateComponent == null)
		{
			return;
		}
		bool flag = 0 == 0 && validPlayerInputComp.IsStartFire;
		bool flag2 = 0 == 0 && validPlayerInputComp.IsFiring;
		bool flag3 = 0 == 0 && validPlayerInputComp.IsStartFireList.Count == 0;
		if (flag | flag2)
		{
			weaponFireStateComponent.m_WillStopFire = false;
			AttachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
		}
		else if (!flag3 && !weaponFireStateComponent.m_WillStopFire)
		{
			weaponFireStateComponent.m_WillStopFire = true;
			AttachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
		}
		if (PawnUtil.IsAlive(WeaponOwnerEntity))
		{
			if (validPlayerInputComp.IsOpenAim)
			{
				weaponFireStateComponent.m_IsAiming = true;
				AttachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
			}
			else if (validPlayerInputComp.IsCloseAim)
			{
				weaponFireStateComponent.m_IsAiming = false;
				AttachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
			}
		}
		else
		{
			weaponFireStateComponent.m_IsAiming = false;
			AttachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
		}
	}

	private void ResetStopFireMark()
	{
		WeaponFireStateComponent weaponFireStateComponent = AttachedEntity?.GetComponent<WeaponFireStateComponent, Game>();
		if (weaponFireStateComponent != null)
		{
			weaponFireStateComponent.m_WillStopFire = true;
			AttachedEntity?.ModifyComponent<WeaponFireStateComponent, Game>(1);
		}
	}

	private void CheckPreInput()
	{
		PlayerInputComponent validPlayerInputComp = ValidPlayerInputComp;
		if (validPlayerInputComp != null)
		{
			if (AttachedEntity.GetComponent<WeaponFireStateComponent, Game>() == null)
			{
				Log.Error("[Weapon] CheckPreInput() | WeaponFireStateComponent == null");
			}
			else if (validPlayerInputComp.IsStartFire)
			{
				StartFire_PreInput();
			}
		}
	}

	private void StartFire_PreInput()
	{
		GetCurrentWeaponState()?.StartFire();
	}

	public EWeaponBattleState GetWeaponBattleState()
	{
		return _weaponBattleState;
	}

	private void RealSetWeaponBattleState(EWeaponBattleState newState)
	{
		_weaponBattleState = newState;
	}

	private bool IsGunRaise()
	{
		return GunRaiseCount > 0;
	}

	private bool IsGunNotRaise()
	{
		return GunRaiseCount <= 0;
	}

	public void TrySetWeaponBattleState(EWeaponBattleState newState)
	{
		switch (newState)
		{
		case EWeaponBattleState.GunRaise:
			GunRaiseCount = math.max(0, GunRaiseCount + 1);
			if (IsGunRaise())
			{
				bDelayAutoTryCancelRaiseGun = false;
				RealSetWeaponBattleState(newState);
			}
			break;
		case EWeaponBattleState.GunNotRaise:
			GunRaiseCount = math.max(0, GunRaiseCount - 1);
			if (IsGunNotRaise())
			{
				bDelayAutoTryCancelRaiseGun = true;
				DelayExitADSTimer = 0f;
				ReInitDelayExitADSTime();
			}
			break;
		}
	}

	private void ReInitDelayExitADSTime()
	{
		if (weaponFireLogicData != null && weaponFireLogicData.FireLogicData != null)
		{
			DelayExitADSTime = weaponFireLogicData.FireLogicData.DelayExitADSTime;
		}
		else
		{
			DelayExitADSTime = 0f;
		}
	}

	private void InitializeGetBaseFireLogicData()
	{
		FireMode currentFireMode = AttachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
		uint num = AttachedEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		weaponFireLogicData = WeaponConfigManager.Manager.GetWeaponFireLogicData(AttachedWorld, num, currentFireMode);
	}

	private void AutoCancelRaiseGun()
	{
		RealSetWeaponBattleState(EWeaponBattleState.GunNotRaise);
		bDelayAutoTryCancelRaiseGun = false;
	}

	private void TickDelayAutoTryCancelRaiseGun(float dt)
	{
		if (!bDelayAutoTryCancelRaiseGun)
		{
			return;
		}
		DelayExitADSTimer += dt;
		if (DelayExitADSTimer >= DelayExitADSTime)
		{
			AutoCancelRaiseGun();
		}
		else if (_weaponOwnerEntity != null)
		{
			MovementFSMComponent component = _weaponOwnerEntity.GetComponent<MovementFSMComponent, Game>();
			if (component != null && component.MoveState == EMoveState.Walk)
			{
				AutoCancelRaiseGun();
			}
		}
	}
}
