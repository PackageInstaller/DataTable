using System;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAReloadDataCollection : IUTCADependDataCollection, IUTCADataCollection, IResetable
{
	public bool bIsReloading;

	public float ReloadViewCurrentAmmoCount;

	public UTCAWeaponBaseDataCollection WeaponBaseDataCollection;

	public UTCAController Controller { get; set; }

	public Action OnValueUpdated { get; set; }

	public void RegisterDependencyData(UTCAController controller)
	{
		WeaponBaseDataCollection = controller.RequestDependProgressDataCollection<UTCAWeaponBaseDataCollection>(this);
	}

	public void Init()
	{
	}

	public void OnUTCAStart()
	{
	}

	public void OnUTCAPause()
	{
	}

	public void Dispose()
	{
		bIsReloading = false;
		ReloadViewCurrentAmmoCount = 0f;
	}

	public void TickValue()
	{
		if (WeaponBaseDataCollection.weapon != null)
		{
			bool flag = WeaponStateUtil.GetWeaponBaseState(WeaponBaseDataCollection.weapon) == EWeaponMainStateType.WS_Reload;
			if (bIsReloading != flag)
			{
				bIsReloading = flag;
				Controller.SendDataCallBack(OnValueUpdated);
			}
		}
	}

	public void Reset()
	{
	}
}
