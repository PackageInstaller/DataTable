using UnityEngine;

namespace CSnap.Client;

public class MonoLotteryMainWindowController : UIMonoBase
{
	public Transform transLottery;

	public UISelectScrollView scrollTab;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transLottery = GetUIObjectByIndex<Transform>(0);
		scrollTab = GetUIObjectByIndex<UISelectScrollView>(1);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(2);
	}
}
