using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPVEDataPanelController : UIMonoBase
{
	public Transform Root;

	public UISelectScrollView scrollMenuTab;

	public GameObject goBtnTab;

	public UIButton btnThumbsUp;

	public Image imgThumbsUpIcon;

	public UIButton btnAddFriend;

	public Image imgAddFriendIcon;

	public UIButton btnReport;

	public Image imgReport;

	public UITextMeshPro txtBattleRes;

	public UIList_New listStage;

	public GameObject goNormalTitle;

	public GameObject goBdTitle;

	public GameObject goAdvanceTitle;

	public UIList_New listPlayer;

	public Transform contentBdDetail;

	public UIList_New listBdDetail;

	public UIButton btnCancelBDContent;

	public Transform grpDetailNone;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		scrollMenuTab = GetUIObjectByIndex<UISelectScrollView>(1);
		goBtnTab = GetUIObjectByIndex<Transform>(6).gameObject;
		btnThumbsUp = GetUIObjectByIndex<UIButton>(7);
		imgThumbsUpIcon = GetUIObjectByIndex<Image>(8);
		btnAddFriend = GetUIObjectByIndex<UIButton>(9);
		imgAddFriendIcon = GetUIObjectByIndex<Image>(10);
		btnReport = GetUIObjectByIndex<UIButton>(11);
		imgReport = GetUIObjectByIndex<Image>(12);
		txtBattleRes = GetUIObjectByIndex<UITextMeshPro>(13);
		listStage = GetUIObjectByIndex<UIList_New>(14);
		goNormalTitle = GetUIObjectByIndex<Transform>(15).gameObject;
		goBdTitle = GetUIObjectByIndex<Transform>(16).gameObject;
		goAdvanceTitle = GetUIObjectByIndex<Transform>(17).gameObject;
		listPlayer = GetUIObjectByIndex<UIList_New>(18);
		contentBdDetail = GetUIObjectByIndex<Transform>(61);
		listBdDetail = GetUIObjectByIndex<UIList_New>(62);
		btnCancelBDContent = GetUIObjectByIndex<UIButton>(70);
		grpDetailNone = GetUIObjectByIndex<Transform>(71);
	}
}
