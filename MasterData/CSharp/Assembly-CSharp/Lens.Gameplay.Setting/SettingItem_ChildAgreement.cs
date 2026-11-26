using Lens.Framework.Managers;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_ChildAgreement : SettingItemButton
{
	public override void ApplyCommon()
	{
		LuaManager.GetTable("L_LoginPlatformManager").DoAction("showAgreementInfo", "children_privacy");
	}
}
