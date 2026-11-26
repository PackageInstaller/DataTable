using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_CDK : SettingItemButton
{
	public override void ApplyCommon()
	{
		GameSettingUtil.OpenCDKTextBox();
	}

	public override bool GetCanShow()
	{
		return AzurWorld.Instance.inGame;
	}
}
