using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Setting;

public class SettingItem_ResourceSet : SettingItemButton
{
	public override void ApplyCommon()
	{
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtTitle = TDWordsTable.GetValue("notice_res_check_title"),
			txtContent = TDWordsTable.GetValue("notice_res_check_content"),
			confirmCallback = () =>
			{
				GameUtil.ShowCommonTip(new PageCommonTipParams
				{
					txtTitle = TDWordsTable.GetValue("notice_pageOption_01"),
					txtContent = TDWordsTable.GetValue("notice_pageOption_02")
				});
			}
		});
	}
}
