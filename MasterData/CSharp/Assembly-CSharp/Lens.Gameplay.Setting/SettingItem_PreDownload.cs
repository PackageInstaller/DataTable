using Azur.VersionCheck;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PreDownload;

namespace Lens.Gameplay.Setting;

public class SettingItem_PreDownload : SettingItemButton
{
	public override bool GetCanShow()
	{
		if (Singleton<PreDownloadManager>.Instance.GetHasPreDownload() && !Singleton<PreDownloadManager>.Instance.IsPreDownloadCompleted())
		{
			return AzurWorld.Instance.inGame;
		}
		return false;
	}

	public override void ApplyMobile()
	{
		Singleton<ResCheckManager>.Instance.SetOpenUiName("PageOption");
		Singleton<PreDownloadManager>.Instance.StartPreDownload();
	}

	public override bool GetHasRedDot()
	{
		if (Singleton<PreDownloadManager>.Instance.GetHasPreDownloadRed())
		{
			return GetCanShow();
		}
		return false;
	}
}
