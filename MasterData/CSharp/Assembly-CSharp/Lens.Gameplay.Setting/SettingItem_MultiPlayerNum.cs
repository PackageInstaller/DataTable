using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_MultiPlayerNum : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		AzurWorld.playerMgr?.DispatchEvent(EPlayerEvent.EMultiPlayerNumUpdate, VarList.Get() < value);
	}

	public override int GetDefaultValue()
	{
		IReadOnlyList<int> readOnlyList = TDGameTable.QueryList(ConstType.MULTIMAINCITY_DEFAULTSHOW);
		if (AppConfigManager.IsMobilePlatform)
		{
			return readOnlyList.get_Item(0);
		}
		return readOnlyList.get_Item(1);
	}
}
