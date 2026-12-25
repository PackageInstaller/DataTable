using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class MajorBattleFieldPendingPanelUITask : UITask
{
	protected override LayerDesc[] LayerDescArray => new LayerDesc[0];

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[0];

	protected MajorBattleFieldPendingPanelUITask(string p1)
		: base(p1)
	{
	}

	protected static void ReportPending(string p1, int p2)
	{
		Debug.LogError("[大战场] " + p1 + " Prefab 尚未接入，EntryId:" + p2);
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TempBlockFunctionTip);
	}
}
