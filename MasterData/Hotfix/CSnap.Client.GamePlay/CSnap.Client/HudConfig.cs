using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Client;

public class HudConfig
{
	public static Dictionary<MainWeaponSubType2, bool> AllWeaponQuickAimAndFire = new Dictionary<MainWeaponSubType2, bool>
	{
		{
			MainWeaponSubType2.None,
			false
		},
		{
			MainWeaponSubType2.RifleGun,
			false
		},
		{
			MainWeaponSubType2.SubMachineGun,
			false
		},
		{
			MainWeaponSubType2.ShotGun,
			true
		},
		{
			MainWeaponSubType2.MachineGun,
			false
		},
		{
			MainWeaponSubType2.SniperGun,
			true
		},
		{
			MainWeaponSubType2.Pistol,
			false
		},
		{
			MainWeaponSubType2.Bow,
			false
		},
		{
			MainWeaponSubType2.MainProjectileFire,
			false
		}
	};

	public static Dictionary<MainWeaponSubType2, bool> AllWeaponAutoReloadSetting = new Dictionary<MainWeaponSubType2, bool>
	{
		{
			MainWeaponSubType2.None,
			true
		},
		{
			MainWeaponSubType2.RifleGun,
			true
		},
		{
			MainWeaponSubType2.SubMachineGun,
			true
		},
		{
			MainWeaponSubType2.ShotGun,
			true
		},
		{
			MainWeaponSubType2.MachineGun,
			true
		},
		{
			MainWeaponSubType2.SniperGun,
			true
		},
		{
			MainWeaponSubType2.Pistol,
			true
		},
		{
			MainWeaponSubType2.Bow,
			true
		},
		{
			MainWeaponSubType2.MainProjectileFire,
			true
		}
	};

	public static Dictionary<MainWeaponSubType2, EFireInputMode4SingleFire> AllWeaponFireInputMode4SingleFire = new Dictionary<MainWeaponSubType2, EFireInputMode4SingleFire>
	{
		{
			MainWeaponSubType2.None,
			EFireInputMode4SingleFire.Normal
		},
		{
			MainWeaponSubType2.RifleGun,
			EFireInputMode4SingleFire.Normal
		},
		{
			MainWeaponSubType2.SubMachineGun,
			EFireInputMode4SingleFire.Normal
		},
		{
			MainWeaponSubType2.ShotGun,
			EFireInputMode4SingleFire.UpFire
		},
		{
			MainWeaponSubType2.MachineGun,
			EFireInputMode4SingleFire.Normal
		},
		{
			MainWeaponSubType2.SniperGun,
			EFireInputMode4SingleFire.UpFire
		},
		{
			MainWeaponSubType2.Pistol,
			EFireInputMode4SingleFire.Normal
		},
		{
			MainWeaponSubType2.Bow,
			EFireInputMode4SingleFire.Normal
		},
		{
			MainWeaponSubType2.MainProjectileFire,
			EFireInputMode4SingleFire.Normal
		}
	};

	public static bool MixFireAimEnable = false;

	public static float SafeAutoReloadDelay = 2f;

	public static int BlockInputAreaBCache;

	public static int BlockInputAreaCache;

	public static int BlockInputEnableCache;

	public static GameHandle InputGameHandle { get; set; }

	public static float s_SafeAutoReloadDelay
	{
		get
		{
			return SafeAutoReloadDelay;
		}
		set
		{
			SafeAutoReloadDelay = value;
		}
	}

	public static bool s_AutoAimFire_AR
	{
		get
		{
			return IsQuickAimAndFireActive(MainWeaponSubType2.RifleGun);
		}
		set
		{
			AllWeaponQuickAimAndFire.set_Item(MainWeaponSubType2.RifleGun, value);
		}
	}

	public static bool s_AutoAimFire_SMG
	{
		get
		{
			return IsQuickAimAndFireActive(MainWeaponSubType2.SubMachineGun);
		}
		set
		{
			AllWeaponQuickAimAndFire.set_Item(MainWeaponSubType2.SubMachineGun, value);
		}
	}

	public static bool s_AutoAimFire_SG
	{
		get
		{
			return IsQuickAimAndFireActive(MainWeaponSubType2.ShotGun);
		}
		set
		{
			AllWeaponQuickAimAndFire.set_Item(MainWeaponSubType2.ShotGun, value);
		}
	}

	public static bool s_AutoAimFire_MG
	{
		get
		{
			return IsQuickAimAndFireActive(MainWeaponSubType2.MachineGun);
		}
		set
		{
			AllWeaponQuickAimAndFire.set_Item(MainWeaponSubType2.MachineGun, value);
		}
	}

	public static bool s_AutoAimFire_SR
	{
		get
		{
			return IsQuickAimAndFireActive(MainWeaponSubType2.SniperGun);
		}
		set
		{
			AllWeaponQuickAimAndFire.set_Item(MainWeaponSubType2.SniperGun, value);
		}
	}

	public static bool s_AutoAimFire_P
	{
		get
		{
			return IsQuickAimAndFireActive(MainWeaponSubType2.Pistol);
		}
		set
		{
			AllWeaponQuickAimAndFire.set_Item(MainWeaponSubType2.Pistol, value);
		}
	}

	public static bool s_AutoReload_AR
	{
		get
		{
			return IsAutoReloadctive(MainWeaponSubType2.RifleGun);
		}
		set
		{
			AllWeaponAutoReloadSetting.set_Item(MainWeaponSubType2.RifleGun, value);
		}
	}

	public static bool s_AutoReload_SMG
	{
		get
		{
			return IsAutoReloadctive(MainWeaponSubType2.SubMachineGun);
		}
		set
		{
			AllWeaponAutoReloadSetting.set_Item(MainWeaponSubType2.SubMachineGun, value);
		}
	}

	public static bool s_AutoReload_SG
	{
		get
		{
			return IsAutoReloadctive(MainWeaponSubType2.ShotGun);
		}
		set
		{
			AllWeaponAutoReloadSetting.set_Item(MainWeaponSubType2.ShotGun, value);
		}
	}

	public static bool s_AutoReload_MG
	{
		get
		{
			return IsAutoReloadctive(MainWeaponSubType2.MachineGun);
		}
		set
		{
			AllWeaponAutoReloadSetting.set_Item(MainWeaponSubType2.MachineGun, value);
		}
	}

	public static bool s_AutoReload_SR
	{
		get
		{
			return IsAutoReloadctive(MainWeaponSubType2.SniperGun);
		}
		set
		{
			AllWeaponAutoReloadSetting.set_Item(MainWeaponSubType2.SniperGun, value);
		}
	}

	public static bool s_AutoReload_P
	{
		get
		{
			return IsAutoReloadctive(MainWeaponSubType2.Pistol);
		}
		set
		{
			AllWeaponAutoReloadSetting.set_Item(MainWeaponSubType2.Pistol, value);
		}
	}

	public static EFireInputMode4SingleFire s_FireMode_SG
	{
		get
		{
			if (AllWeaponFireInputMode4SingleFire.TryGetValue(MainWeaponSubType2.ShotGun, out var value))
			{
				return value;
			}
			return EFireInputMode4SingleFire.Normal;
		}
		set
		{
			AllWeaponFireInputMode4SingleFire.set_Item(MainWeaponSubType2.ShotGun, value);
		}
	}

	public static EFireInputMode4SingleFire s_FireMode_SR
	{
		get
		{
			if (AllWeaponFireInputMode4SingleFire.TryGetValue(MainWeaponSubType2.RifleGun, out var value))
			{
				return value;
			}
			return EFireInputMode4SingleFire.Normal;
		}
		set
		{
			AllWeaponFireInputMode4SingleFire.set_Item(MainWeaponSubType2.RifleGun, value);
		}
	}

	public static bool IsQuickAimAndFireActive(MainWeaponSubType2 mainWeaponType)
	{
		if (AllWeaponQuickAimAndFire.TryGetValue(mainWeaponType, out var value))
		{
			return value;
		}
		return false;
	}

	public static bool IsAutoReloadctive(MainWeaponSubType2 mainWeaponType)
	{
		if (AllWeaponAutoReloadSetting.TryGetValue(mainWeaponType, out var value))
		{
			return value;
		}
		return false;
	}

	public static bool IsBtnUpFire4SingleFire(MainWeaponSubType2 mainWeaponType)
	{
		if (AllWeaponFireInputMode4SingleFire.TryGetValue(mainWeaponType, out var value))
		{
			return value == EFireInputMode4SingleFire.UpFire;
		}
		return false;
	}
}
