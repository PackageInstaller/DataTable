using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Setting;

public class SettingItem_MountFastTakeType : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		StoreManager.GetStore<MountStore>().SetMountFastTakeType((MountStore.EMountFastTakeType)value);
	}

	public override bool GetCanShow()
	{
		bool flag;
		switch (AzurWorld.proxyCenter?.curProxy?.proxyType)
		{
		case EWorldType.Interim:
		case EWorldType.Prologue:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		return !flag;
	}
}
