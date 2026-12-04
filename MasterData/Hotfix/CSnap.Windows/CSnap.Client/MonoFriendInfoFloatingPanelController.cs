using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoFriendInfoFloatingPanelController : UIMonoBase
{
	public UIButton btnBack;

	public Transform transMain;

	public Transform transFriendPopCard;

	public Transform UserHeadItemView;

	public Transform ComUserNameItem;

	public GameObject goTitle;

	public Transform ComUserTitleItem;

	public Image imgNameTitle;

	public GameObject goRank;

	public Image imgRankIcon;

	public UITextMeshPro txtRankName;

	public GameObject goGrade;

	public UITextMeshPro txtGrade;

	public UIButton btnUid;

	public UITextMeshPro txtUserUid;

	public UITextMeshPro txtSignature;

	public GameObject goSignatureEmpty;

	public UIButton btnDel;

	public UIButton btnAdd;

	public UIButton btnChat;

	public UIButton btnInvite;

	public GameObject goInviteIcon;

	public GameObject goInviteFinish;

	public UIButton btnJoin;

	public GameObject goJoinIcon;

	public GameObject goJoinFinish;

	public UIButton btnHome;

	public UIButton btnRemBlack;

	public UIButton btnReportBlack;

	public UIButton btnMore;

	public Image imgMoreIcon;

	public GameObject goBtnGroup;

	public UIButton btnBlackList;

	public UIButton btnReport;

	public RectTransform rectTarget;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBack = GetUIObjectByIndex<UIButton>(0);
		transMain = GetUIObjectByIndex<Transform>(1);
		transFriendPopCard = GetUIObjectByIndex<Transform>(2);
		UserHeadItemView = GetUIObjectByIndex<Transform>(3);
		ComUserNameItem = GetUIObjectByIndex<Transform>(4);
		goTitle = GetUIObjectByIndex<Transform>(8).gameObject;
		ComUserTitleItem = GetUIObjectByIndex<Transform>(9);
		imgNameTitle = GetUIObjectByIndex<Image>(13);
		goRank = GetUIObjectByIndex<Transform>(14).gameObject;
		imgRankIcon = GetUIObjectByIndex<Image>(15);
		txtRankName = GetUIObjectByIndex<UITextMeshPro>(16);
		goGrade = GetUIObjectByIndex<Transform>(17).gameObject;
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(18);
		btnUid = GetUIObjectByIndex<UIButton>(19);
		txtUserUid = GetUIObjectByIndex<UITextMeshPro>(20);
		txtSignature = GetUIObjectByIndex<UITextMeshPro>(21);
		goSignatureEmpty = GetUIObjectByIndex<Transform>(22).gameObject;
		btnDel = GetUIObjectByIndex<UIButton>(23);
		btnAdd = GetUIObjectByIndex<UIButton>(24);
		btnChat = GetUIObjectByIndex<UIButton>(25);
		btnInvite = GetUIObjectByIndex<UIButton>(26);
		goInviteIcon = GetUIObjectByIndex<Transform>(27).gameObject;
		goInviteFinish = GetUIObjectByIndex<Transform>(28).gameObject;
		btnJoin = GetUIObjectByIndex<UIButton>(29);
		goJoinIcon = GetUIObjectByIndex<Transform>(30).gameObject;
		goJoinFinish = GetUIObjectByIndex<Transform>(31).gameObject;
		btnHome = GetUIObjectByIndex<UIButton>(32);
		btnRemBlack = GetUIObjectByIndex<UIButton>(33);
		btnReportBlack = GetUIObjectByIndex<UIButton>(34);
		btnMore = GetUIObjectByIndex<UIButton>(35);
		imgMoreIcon = GetUIObjectByIndex<Image>(36);
		goBtnGroup = GetUIObjectByIndex<Transform>(37).gameObject;
		btnBlackList = GetUIObjectByIndex<UIButton>(38);
		btnReport = GetUIObjectByIndex<UIButton>(39);
		rectTarget = GetUIObjectByIndex<RectTransform>(40);
	}
}
