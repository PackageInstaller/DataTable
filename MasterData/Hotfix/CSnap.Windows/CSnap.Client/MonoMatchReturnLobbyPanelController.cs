using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMatchReturnLobbyPanelController : UIMonoBase
{
	public UITextMeshPro txtTime;

	public UIButton btnReturnLobby;

	public Image imgIconBack;

	public UIButton btnReturnTeam;

	public Image imgIconTeam;

	public UIList_New listTeam;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTime = GetUIObjectByIndex<UITextMeshPro>(0);
		btnReturnLobby = GetUIObjectByIndex<UIButton>(1);
		imgIconBack = GetUIObjectByIndex<Image>(2);
		btnReturnTeam = GetUIObjectByIndex<UIButton>(3);
		imgIconTeam = GetUIObjectByIndex<Image>(4);
		listTeam = GetUIObjectByIndex<UIList_New>(5);
	}
}
