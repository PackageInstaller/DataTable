using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNDBackpageEnterPanelController : UIMonoBase
{
	public Button btnBackpack;

	public Button btnTeam;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBackpack = GetUIObjectByIndex<Button>(0);
		btnTeam = GetUIObjectByIndex<Button>(1);
	}
}
