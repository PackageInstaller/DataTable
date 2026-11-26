using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_OpenMultiPlayerPetModel : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		AzurWorld.playerMgr?.RefreshOtherPlayerPetModelBySetting();
	}
}
