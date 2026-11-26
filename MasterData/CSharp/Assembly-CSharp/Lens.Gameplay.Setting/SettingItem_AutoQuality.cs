using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Setting;

public class SettingItem_AutoQuality : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
	}

	public override void SetValueByPage(int v)
	{
		if (v == 2)
		{
			base.SetValueByPage(v);
			Singleton<GameSettingManager>.GetInstance().TriggerThermalCheck();
			return;
		}
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtContent = TDWordsTable.GetValue("txt_autoQualityCloseConfirm"),
			confirmCallback = () =>
			{
				base.SetValueByPage(1);
				Singleton<GameSettingManager>.GetInstance().CancelThermalStableCheck();
				RefreshUI();
			}
		});
	}
}
