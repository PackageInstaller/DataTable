using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMissionDescribePanelController : UIMonoBase
{
	public ScrollRect scrollView;

	public UIList listMission;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollView = GetUIObjectByIndex<ScrollRect>(0);
		listMission = GetUIObjectByIndex<UIList>(1);
	}
}
