using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoomEditTeamItem : UIMonoBase
{
	public UIList_New listTroop;

	public UIButton btnSwitch;

	public Image imgSwitchBg;

	public Image imgSwitchIcon;

	public UIButton btnWarning;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listTroop = GetUIObjectByIndex<UIList_New>(0);
		btnSwitch = GetUIObjectByIndex<UIButton>(10);
		imgSwitchBg = GetUIObjectByIndex<Image>(11);
		imgSwitchIcon = GetUIObjectByIndex<Image>(12);
		btnWarning = GetUIObjectByIndex<UIButton>(13);
	}
}
