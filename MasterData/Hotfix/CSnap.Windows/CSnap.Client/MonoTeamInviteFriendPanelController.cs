using UnityEngine;

namespace CSnap.Client;

public class MonoTeamInviteFriendPanelController : UIMonoBase
{
	public UIButton btnBg;

	public UIButton btnClose;

	public UISelectScrollView scrollTab;

	public Transform contentLayoutGroup;

	public UIScrollView scrollList;

	public GameObject goEmpty;

	public UITextMeshPro txtEmpty;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		btnClose = GetUIObjectByIndex<UIButton>(1);
		scrollTab = GetUIObjectByIndex<UISelectScrollView>(3);
		contentLayoutGroup = GetUIObjectByIndex<Transform>(4);
		scrollList = GetUIObjectByIndex<UIScrollView>(5);
		goEmpty = GetUIObjectByIndex<Transform>(6).gameObject;
		txtEmpty = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
