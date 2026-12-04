using UnityEngine;

namespace CSnap.Client;

public class MonoUserPersonalCardPanelController : UIMonoBase
{
	public GameObject goBg;

	public UISelectScrollView scrollDecorationCard;

	public GameObject goPersonalIndex;

	public GameObject goComUserInfoItemView;

	public GameObject goFriendList;

	public GameObject goFriendListItem;

	public GameObject goFriendPop;

	public GameObject goFriendInfoFloatingPanelController;

	public UIButton btnSwitchLeftBtn;

	public UIButton btnSwitchRightBtn;

	public UITextMeshPro txtSwitchTxt;

	public Transform transAccountBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		scrollDecorationCard = GetUIObjectByIndex<UISelectScrollView>(1);
		goPersonalIndex = GetUIObjectByIndex<Transform>(2).gameObject;
		goComUserInfoItemView = GetUIObjectByIndex<Transform>(3).gameObject;
		goFriendList = GetUIObjectByIndex<Transform>(21).gameObject;
		goFriendListItem = GetUIObjectByIndex<Transform>(22).gameObject;
		goFriendPop = GetUIObjectByIndex<Transform>(50).gameObject;
		goFriendInfoFloatingPanelController = GetUIObjectByIndex<Transform>(51).gameObject;
		btnSwitchLeftBtn = GetUIObjectByIndex<UIButton>(69);
		btnSwitchRightBtn = GetUIObjectByIndex<UIButton>(70);
		txtSwitchTxt = GetUIObjectByIndex<UITextMeshPro>(71);
		transAccountBtnItem = GetUIObjectByIndex<Transform>(72);
	}
}
