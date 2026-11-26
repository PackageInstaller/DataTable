using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Modules.BigWorld;

public class PopperPartyLuaWrapper
{
	public static void ExitPopperParty()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_partygame_eixt_confirm");
		pageCommonTipParams.confirmCallback = ConfirmCallback;
		pageCommonTipParams.useStaticBackGround = false;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private static void ConfirmCallback()
	{
		StoreManager.GetStore<PopperPartyStore>().SendCSProtoMultiCampaignQuit();
	}
}
