using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupChallengeDetailUITask : WuDaoCupLevelDetailUITask
{
	protected override string DetailLayerName => "WuDaoCupChallengeDetailUILayer";

	protected override string DetailLayerPath => "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiChallengeUIPrefab.prefab";

	public WuDaoCupChallengeDetailUITask(string _1)
		: base("WuDaoCupChallengeDetailUITask")
	{
	}

	public new static WuDaoCupChallengeDetailUITask StartUITask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupChallengeDetailUITask");
		uIIntentCustom.SetParam("EntryId", _1);
		uIIntentCustom.SetParam("SectId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupChallengeDetailUITask;
	}
}
