using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGameSettingPanelController : UIMonoBase
{
	public Button btnSetting;

	public Button btnQuit;

	public Button btnReturn;

	public override void RegisterUI()
	{
		btnSetting = GetUIObjectByIndex<Button>(0);
		btnQuit = GetUIObjectByIndex<Button>(1);
		btnReturn = GetUIObjectByIndex<Button>(2);
	}
}
