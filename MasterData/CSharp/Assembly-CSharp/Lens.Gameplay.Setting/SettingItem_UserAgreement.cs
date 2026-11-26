using Lens.Framework.Managers;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_UserAgreement : SettingItemButton
{
	public override void ApplyCommon()
	{
		LuaManager.GetTable("L_LoginPlatformManager").DoAction("showAgreementInfo", "user_agreement");
	}
}
