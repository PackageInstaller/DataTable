using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Login;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Option;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Setting;

public class SettingItem_LogoutCurAccount : SettingItemButton
{
	public override void ApplyCommon()
	{
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtTitle = TDWordsTable.GetValue("notice_title_hint"),
			txtContent = TDWordsTable.GetValue("notice_logout_account_content"),
			confirmCallback = () =>
			{
				UIManager.Close<PageOption>();
				LoginManager.LogoutAccount();
			}
		});
	}
}
