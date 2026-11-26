using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Setting;

public class SettingItem_UploadLog : SettingItemButton
{
	private const string LAST_UPLOAD_DATETIME = "LastUpload_Time";

	public override void ApplyCommon()
	{
		string text = PlayerPrefsUtility.GetString("LastUpload_Time");
		if (string.IsNullOrEmpty(text))
		{
			UIManager.Open("pageUploadLogTip");
			return;
		}
		long num = long.Parse(text);
		if ((long)TimeUtility.NowServer - num > 30)
		{
			UIManager.Open("pageUploadLogTip");
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("ui_pageLogUpload_cdTips");
		pageCommonTipParams.hideCancel = true;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public override bool GetCanShow()
	{
		return true;
	}
}
