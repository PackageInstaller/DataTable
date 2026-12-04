using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.InputRequest, EReplicationCondition.AlwaysRep, true)]
public class PlayerInputComponent : BaseComponent, IMergeComponent
{
	[DontSerialize]
	private PlayerInputComponent_ReqSwitchToWeaponEntity_OnRepNotify _OnRep_ReqSwitchToWeaponEntity;

	public const int kBitStartFire = 1;

	public const int kBitFiring = 2;

	public const int kBitStopFire = 4;

	public const int kBitSecondFire = 8;

	public const int kBitAim = 16;

	public const int kBitReAmmo = 32;

	public const int kBitCloseSight = 64;

	public const int kBitOpenSight = 128;

	public const int kBitStartJump = 256;

	public const int kBitCrouch = 512;

	public const int kBitDash = 1024;

	public const int kBitOpenAim = 2048;

	public const int kBitAutoRun = 4096;

	public const int kBitPlayerFiring = 8192;

	public const int kBitLAutoDash = 16384;

	public const int kBitRAutoDash = 32768;

	public const int kBitBigSkillAbilityBtnDown = 65536;

	public const int kBitBigSkillAbilityBtnPress = 131072;

	public const int kBitBigSkillAbilityBtnUp = 262144;

	public const int kBitBigSkillAbilityCancel = 524288;

	public const int kBitGallop = 1048576;

	public const int kBitSwitchWeapon = 2097152;

	public const int kBitCancelCharge = 4194304;

	public const int kBitSubFiring = 8388608;

	public const int kBitCloseAim = 16777216;

	[SerializeAsHalf]
	public float2 InputAxisMove;

	[DontSerialize]
	public float2 InputAxisRotate;

	[DontSerialize]
	public uint SkillVersionNum;

	public int InputButtonMaskValue;

	[DontSerialize]
	public AbilityTriggerInfo AbilityTriggerInfo;

	public VersionList<uint> SkillFPredictionKeys = new VersionList<uint>();

	public VersionList<bool> IsCloseAimList = new VersionList<bool>();

	public VersionList<bool> IsOpenAimList = new VersionList<bool>();

	public VersionList<bool> IsStartFireList = new VersionList<bool>();

	public VersionList<bool> IsFiringList = new VersionList<bool>();

	public VersionList<bool> IsStopFireList = new VersionList<bool>();

	[ValueChangeNotify]
	public uint ReqSwitchToWeaponEntity;

	public EAbilityInputAction BigSkillAbilityInputAction;

	public PlayerInputComponent_ReqSwitchToWeaponEntity_OnRepNotify OnRep_ReqSwitchToWeaponEntity
	{
		get
		{
			if (_OnRep_ReqSwitchToWeaponEntity == null)
			{
				_OnRep_ReqSwitchToWeaponEntity = new PlayerInputComponent_ReqSwitchToWeaponEntity_OnRepNotify();
			}
			return _OnRep_ReqSwitchToWeaponEntity;
		}
	}

	public bool Has_OnRep_ReqSwitchToWeaponEntity => _OnRep_ReqSwitchToWeaponEntity != null;

	public bool IsStartJump
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 256);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 256, value);
		}
	}

	public bool IsStartDash
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 1024);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 1024, value);
		}
	}

	public bool IsLAutoDash
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 16384);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 16384, value);
		}
	}

	public bool IsRAutoDash
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 32768);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 32768, value);
		}
	}

	public bool IsCrouchInput
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 512);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 512, value);
		}
	}

	public bool IsSwitchWeapon
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 2097152);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 2097152, value);
		}
	}

	public bool IsStartFire
	{
		get
		{
			for (int i = 0; i < IsStartFireList.Count; i++)
			{
				if (IsStartFireList.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsFiring
	{
		get
		{
			for (int i = 0; i < IsFiringList.Count; i++)
			{
				if (IsFiringList.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsPlayerFiring
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 8192);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 8192, value);
		}
	}

	public bool IsStopFire
	{
		get
		{
			for (int i = 0; i < IsStopFireList.Count; i++)
			{
				if (IsStopFireList.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsAiming
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 16);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 16, value);
		}
	}

	public bool IsGallop
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 1048576);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 1048576, value);
		}
	}

	public bool IsAutoRun
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 4096);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 4096, value);
		}
	}

	public bool IsReAmmo
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 32);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 32, value);
		}
	}

	public bool IsCancelCharge
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 4194304);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 4194304, value);
		}
	}

	public bool IsSubFiring
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 8388608);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 8388608, value);
		}
	}

	public bool IsOpenAim
	{
		get
		{
			for (int i = 0; i < IsOpenAimList.Count; i++)
			{
				if (IsOpenAimList.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsCloseAim
	{
		get
		{
			for (int i = 0; i < IsCloseAimList.Count; i++)
			{
				if (IsCloseAimList.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool isBigSkillAbilityBtnDown
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 65536);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 65536, value);
		}
	}

	public bool isBigSkillAbilityBtnPress
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 131072);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 131072, value);
		}
	}

	public bool isBigSkillAbilityBtnUp
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 262144);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 262144, value);
		}
	}

	public bool isBigSkillAbilityCancel
	{
		get
		{
			return Bitwise.GetBit(InputButtonMaskValue, 524288);
		}
		set
		{
			InputButtonMaskValue = Bitwise.SetBit(InputButtonMaskValue, 524288, value);
		}
	}

	public void SetAndSimulateOnRepReqSwitchToWeaponEntity(World world, uint newValue)
	{
		OnRep_ReqSwitchToWeaponEntity.SaveOldValueParam(ReqSwitchToWeaponEntity);
		OnRep_ReqSwitchToWeaponEntity.SaveNewValueParam(newValue);
		ReqSwitchToWeaponEntity = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_ReqSwitchToWeaponEntity);
	}

	protected override void OnPartialReset()
	{
		_OnRep_ReqSwitchToWeaponEntity?.Reset();
	}

	public void SkillVersionIncrease()
	{
		SkillVersionNum = (SkillVersionNum + 1) % 512;
	}

	public override void OnReset()
	{
		InputButtonMaskValue = 0;
		InputAxisMove = float2.zero;
		SkillVersionNum = 0u;
		InputAxisRotate = float2.zero;
		SkillFPredictionKeys.Clear();
		IsOpenAimList.Clear();
		IsCloseAimList.Clear();
		IsStartFireList.Clear();
		IsFiringList.Clear();
		IsStopFireList.Clear();
	}

	public void MergeComponent(BaseComponent sourceComp)
	{
		if (sourceComp is PlayerInputComponent playerInputComponent)
		{
			SkillFPredictionKeys.AddRange(playerInputComponent.SkillFPredictionKeys);
			IsOpenAimList.AddRange(playerInputComponent.IsOpenAimList);
			IsCloseAimList.AddRange(playerInputComponent.IsCloseAimList);
			IsStartFireList.AddRange(playerInputComponent.IsStartFireList);
			IsFiringList.AddRange(playerInputComponent.IsFiringList);
			IsStopFireList.AddRange(playerInputComponent.IsStopFireList);
		}
	}

	public void CleanComponent()
	{
		SkillFPredictionKeys.Clear();
		IsOpenAimList.Clear();
		IsCloseAimList.Clear();
		IsStartFireList.Clear();
		IsFiringList.Clear();
		IsStopFireList.Clear();
	}
}
