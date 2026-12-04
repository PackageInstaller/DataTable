using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PlayerWeaponFireInputSystem : MonoUpdateSystemBase<Game>, IPreExecuteSystem, ISystem
{
	public PlayerWeaponFireInputSystem()
		: base((IMatcher)Matcher.AllOfTags(5).NoneOfTags(13))
	{
	}

	public void PreExecute()
	{
		World world = GetWorld();
		if (world.IsRunningClient() && GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState != EConnectionState.Connected)
		{
			return;
		}
		if (GetWorld().IsReplayRecrod())
		{
			PreReplayByRecord();
			return;
		}
		PlayerInputComponent playerInputComponent = null;
		bool flag = false;
		bool flag2 = true;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = true;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = true;
		bool flag9 = false;
		bool flag10 = false;
		bool item = false;
		bool flag11 = false;
		bool flag12 = false;
		bool isSwitchWeapon = false;
		bool isCancelCharge = false;
		if (!PawnUtil.IsDisableInput(GetWorld()))
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			service.PreGetInput();
			flag = service.GetInput(EInputParam.kFireBtnDownInput);
			flag2 = service.GetInput(EInputParam.kFireBtnUpInput);
			flag3 = service.GetInput(EInputParam.kIsFiringInput);
			flag4 = service.GetInput(EInputParam.kLeftFireBtnDownInput);
			flag5 = service.GetInput(EInputParam.kLeftFireBtnUpInput);
			flag6 = service.GetInput(EInputParam.kLeftIsFiringInput);
			flag7 = service.GetInput(EInputParam.kSubFireBtnDownInput);
			flag8 = service.GetInput(EInputParam.kSubFireBtnUpInput);
			flag9 = service.GetInput(EInputParam.kSubIsFiringInput);
			flag10 = service.GetInput(EInputParam.kOpenAimInput);
			item = service.GetInput(EInputParam.kCloseAimInput);
			flag11 = service.GetInput(EInputParam.kIsAimingInput);
			flag12 = service.GetInput(EInputParam.kReAmmoBtnDownInput);
			isSwitchWeapon = service.GetInput(EInputParam.kSwitchWeaponDownInput_4);
			isCancelCharge = service.GetInput(EInputParam.kCancelChargeBtnDownInput);
		}
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		Entity entity = world.GetEntity(singletonComponent.LocalPlayerEntityId);
		Entity entity2 = world.GetEntity(singletonComponent.LocalRoleEntityId);
		if (entity == null || entity2 == null)
		{
			return;
		}
		if (PawnUtil.IsAlive(entity))
		{
			PlayerAutoFireDataComponent component = entity2.GetComponent<PlayerAutoFireDataComponent, Game>();
			playerInputComponent = entity.GetComponent<PlayerInputComponent, Game>();
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity2, world);
			bool flag13 = (flag || component.isStartFire) | flag4 | flag7;
			bool flag14 = flag2 | flag5 | flag8;
			if (flag13 | flag14)
			{
				WeaponFireTypeUtil.SetCancelCharging(world, currentWeaponEntity, value: false);
			}
			if (flag13)
			{
				bool flag15 = false;
				if (currentWeaponEntity != null)
				{
					flag15 = WeaponStateUtil.AmmoColdTimeCanFire(world, entity2, currentWeaponEntity);
				}
				if (flag15)
				{
					bool flag16 = AbilityUtils.CheckVirtualAbilityAvailableBySlot(world, entity2.ID, EAbilitySlotType.StartFire);
					flag13 &= flag16;
				}
			}
			playerInputComponent.IsStartFireList.Add(flag13);
			if (!PawnUtil.IsAlive(entity2))
			{
				flag11 = false;
			}
			bool flag17 = (flag3 || component.isFiring) | flag6 | flag9;
			bool flag18 = flag3 | flag6 | flag9;
			if (flag17 | flag18)
			{
				bool flag19 = false;
				if (currentWeaponEntity != null)
				{
					flag19 = WeaponStateUtil.AmmoColdTimeCanFire(world, entity2, currentWeaponEntity);
				}
				if (flag19)
				{
					bool flag20 = AbilityUtils.CheckVirtualAbilityAvailableBySlot(world, entity2.ID, EAbilitySlotType.Fire);
					flag17 &= flag20;
					flag18 &= flag20;
				}
			}
			playerInputComponent.IsFiringList.Add(flag17);
			playerInputComponent.IsPlayerFiring = flag18;
			playerInputComponent.IsStopFireList.Add((flag2 || component.isStopFire) | flag5 | flag8);
			bool flag21 = flag11;
			if (flag10 | flag21)
			{
				EAbilitySlotType slotType = EAbilitySlotType.Aim;
				if (currentWeaponEntity != null && !WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity))
				{
					slotType = EAbilitySlotType.StartAim;
				}
				bool flag22 = AbilityUtils.CheckVirtualAbilityAvailableBySlot(world, entity2.ID, slotType);
				flag10 &= flag22;
				flag21 &= flag22;
			}
			playerInputComponent.IsOpenAimList.Add(flag10);
			playerInputComponent.IsCloseAimList.Add(item);
			playerInputComponent.IsAiming = flag21;
			bool flag23 = flag12;
			if (flag23)
			{
				flag23 = flag23 && AbilityUtils.CheckVirtualAbilityAvailableBySlot(world, entity2.ID, EAbilitySlotType.Reload);
			}
			playerInputComponent.IsReAmmo = flag23;
			playerInputComponent.IsSwitchWeapon = isSwitchWeapon;
			playerInputComponent.IsCancelCharge = isCancelCharge;
			playerInputComponent.IsSubFiring = flag9;
		}
		else
		{
			playerInputComponent = entity.GetComponent<PlayerInputComponent, Game>();
			if (playerInputComponent != null)
			{
				playerInputComponent.IsAiming = false;
			}
		}
		if (GameRecordUtil.ClientRecordEnabled && playerInputComponent != null)
		{
			GameRecordUtil.RecordPlayerFireInput(world, CommandFrame, playerInputComponent);
		}
	}

	private void PreReplayByRecord()
	{
		World world = GetWorld();
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		Entity entity = world.GetEntity(singletonComponent.LocalPlayerEntityId);
		if (entity != null && PawnUtil.IsAlive(entity))
		{
			PlayerInputComponent inputComponent = entity.GetComponent<PlayerInputComponent, Game>();
			GetWorld().GetSingletonComponent<GameReplayComponent>().FrameRecords.FireInputRecord.PushData(ref inputComponent);
		}
	}
}
