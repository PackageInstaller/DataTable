using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PreDownload;

namespace Lens.Gameplay.Setting;

public class SettingItem_PreDownloadEnd : SettingItemButton
{
	public override bool GetCanShow()
	{
		if (Singleton<PreDownloadManager>.Instance.IsPreDownloadCompleted())
		{
			return AzurWorld.Instance.inGame;
		}
		return false;
	}
}
