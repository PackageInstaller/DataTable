using System;
using System.IO;

namespace CustomGamePlay;

[Serializable]
public class PlayerFireInputRecord : IGameRecordEntry
{
	public bool IsStartFire;

	public bool IsStopFire;

	public bool IsFiring;

	public bool IsPlayerFiring;

	public bool IsAiming;

	public bool IsOpenAim;

	public bool IsCloseAim;

	public bool IsReAmmo;

	public bool IsSwitchWeapon;

	public bool IsCancelCharge;

	public bool IsSubFiring;

	public void Write(BinaryWriter binaryWriter)
	{
		binaryWriter.Write(IsStartFire);
		binaryWriter.Write(IsStopFire);
		binaryWriter.Write(IsFiring);
		binaryWriter.Write(IsPlayerFiring);
		binaryWriter.Write(IsAiming);
		binaryWriter.Write(IsOpenAim);
		binaryWriter.Write(IsCloseAim);
		binaryWriter.Write(IsReAmmo);
		binaryWriter.Write(IsSwitchWeapon);
		binaryWriter.Write(IsCancelCharge);
		binaryWriter.Write(IsSubFiring);
	}

	public void Read(BinaryReader binaryReader)
	{
		IsStartFire = binaryReader.ReadBoolean();
		IsStopFire = binaryReader.ReadBoolean();
		IsFiring = binaryReader.ReadBoolean();
		IsPlayerFiring = binaryReader.ReadBoolean();
		IsAiming = binaryReader.ReadBoolean();
		IsOpenAim = binaryReader.ReadBoolean();
		IsCloseAim = binaryReader.ReadBoolean();
		IsReAmmo = binaryReader.ReadBoolean();
		IsSwitchWeapon = binaryReader.ReadBoolean();
		IsCancelCharge = binaryReader.ReadBoolean();
		IsSubFiring = binaryReader.ReadBoolean();
	}

	public void PopulateData(PlayerInputComponent inputComponent)
	{
		IsStartFire = inputComponent.IsStartFire;
		IsStopFire = inputComponent.IsStopFire;
		IsFiring = inputComponent.IsFiring;
		IsPlayerFiring = inputComponent.IsPlayerFiring;
		IsAiming = inputComponent.IsAiming;
		IsOpenAim = inputComponent.IsOpenAim;
		IsCloseAim = inputComponent.IsCloseAim;
		IsReAmmo = inputComponent.IsReAmmo;
		IsSwitchWeapon = inputComponent.IsSwitchWeapon;
		IsCancelCharge = inputComponent.IsCancelCharge;
		IsSubFiring = inputComponent.IsSubFiring;
	}

	public void PushData(ref PlayerInputComponent inputComponent)
	{
		if (IsStartFire)
		{
			inputComponent.IsStartFireList.Add(item: true);
		}
		else
		{
			inputComponent.IsStartFireList.Add(item: false);
		}
		if (IsStopFire)
		{
			inputComponent.IsStopFireList.Add(item: true);
		}
		else
		{
			inputComponent.IsStopFireList.Add(item: false);
		}
		if (IsFiring)
		{
			inputComponent.IsFiringList.Add(item: true);
		}
		else
		{
			inputComponent.IsFiringList.Add(item: false);
		}
		if (IsOpenAim)
		{
			inputComponent.IsOpenAimList.Add(item: true);
		}
		else
		{
			inputComponent.IsOpenAimList.Add(item: false);
		}
		if (IsCloseAim)
		{
			inputComponent.IsCloseAimList.Add(item: true);
		}
		else
		{
			inputComponent.IsCloseAimList.Add(item: false);
		}
		inputComponent.IsPlayerFiring = IsPlayerFiring;
		inputComponent.IsAiming = IsAiming;
		inputComponent.IsReAmmo = IsReAmmo;
		inputComponent.IsSwitchWeapon = IsSwitchWeapon;
		inputComponent.IsCancelCharge = IsCancelCharge;
		inputComponent.IsSubFiring = IsSubFiring;
	}

	public void Reset()
	{
		IsStartFire = false;
		IsStopFire = false;
		IsFiring = false;
		IsPlayerFiring = false;
		IsAiming = false;
		IsOpenAim = false;
		IsCloseAim = false;
		IsReAmmo = false;
		IsSwitchWeapon = false;
		IsCancelCharge = false;
		IsSubFiring = false;
	}
}
