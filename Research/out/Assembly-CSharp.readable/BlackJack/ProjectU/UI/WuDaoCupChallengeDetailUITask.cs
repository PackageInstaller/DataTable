using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupChallengeDetailUITask : WuDaoCupLevelDetailUITask
{
	protected override string DetailLayerName => "WuDaoCupChallengeDetailUILayer";

	protected override string DetailLayerPath => "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiChallengeUIPrefab.prefab";

	public WuDaoCupChallengeDetailUITask(string p1)
		: base("WuDaoCupChallengeDetailUITask")
	{
	}

	public new static WuDaoCupChallengeDetailUITask StartUITask(int p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupChallengeDetailUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		uIIntentCustom.SetParam("SectId", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupChallengeDetailUITask;
	}
}
