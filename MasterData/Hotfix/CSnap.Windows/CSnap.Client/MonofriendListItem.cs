using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonofriendListItem : UIMonoBase
{
	public Transform Root;

	public GameObject goBg;

	public GameObject goOffBg;

	public GameObject goMaskIon;

	public Transform transFriendListCardMask;

	public GameObject goOffBgCardMask;

	public Transform UserHeadItemView;

	public UITextMeshPro txtName;

	public Image imgIcon;

	public Transform ComUserNameItem;

	public Transform transComTitleItem;

	public Transform ComUserTitleItem;

	public UIButton btnLike;

	public UITextMeshPro txtGoodNum;

	public UITextMeshPro txtState;

	public GameObject goRank;

	public Image imgRankIcon;

	public UITextMeshPro txtRankName;

	public GameObject goGrade;

	public UITextMeshPro txtGrade;

	public GameObject goAction;

	public UIButton btnChat;

	public UIButton btnAdd;

	public GameObject goAddNml;

	public GameObject goAddApplied;

	public UIButton btnInvite;

	public GameObject goInviteNml;

	public GameObject goInviteGrey;

	public GameObject goInviteFinish;

	public UIButton btnJoin;

	public GameObject goJoinNml;

	public GameObject goJoinGrey;

	public GameObject goJoinFinish;

	public UIButton btnDelete;

	public UIButton btnRemove;

	public UIButton btnRefuse;

	public UIButton btnAgree;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		goBg = GetUIObjectByIndex<Transform>(1).gameObject;
		goOffBg = GetUIObjectByIndex<Transform>(2).gameObject;
		goMaskIon = GetUIObjectByIndex<Transform>(3).gameObject;
		transFriendListCardMask = GetUIObjectByIndex<Transform>(4);
		goOffBgCardMask = GetUIObjectByIndex<Transform>(5).gameObject;
		UserHeadItemView = GetUIObjectByIndex<Transform>(6);
		txtName = GetUIObjectByIndex<UITextMeshPro>(7);
		imgIcon = GetUIObjectByIndex<Image>(8);
		ComUserNameItem = GetUIObjectByIndex<Transform>(9);
		transComTitleItem = GetUIObjectByIndex<Transform>(12);
		ComUserTitleItem = GetUIObjectByIndex<Transform>(13);
		btnLike = GetUIObjectByIndex<UIButton>(17);
		txtGoodNum = GetUIObjectByIndex<UITextMeshPro>(18);
		txtState = GetUIObjectByIndex<UITextMeshPro>(19);
		goRank = GetUIObjectByIndex<Transform>(20).gameObject;
		imgRankIcon = GetUIObjectByIndex<Image>(21);
		txtRankName = GetUIObjectByIndex<UITextMeshPro>(22);
		goGrade = GetUIObjectByIndex<Transform>(23).gameObject;
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(24);
		goAction = GetUIObjectByIndex<Transform>(25).gameObject;
		btnChat = GetUIObjectByIndex<UIButton>(26);
		btnAdd = GetUIObjectByIndex<UIButton>(27);
		goAddNml = GetUIObjectByIndex<Transform>(28).gameObject;
		goAddApplied = GetUIObjectByIndex<Transform>(29).gameObject;
		btnInvite = GetUIObjectByIndex<UIButton>(30);
		goInviteNml = GetUIObjectByIndex<Transform>(31).gameObject;
		goInviteGrey = GetUIObjectByIndex<Transform>(32).gameObject;
		goInviteFinish = GetUIObjectByIndex<Transform>(33).gameObject;
		btnJoin = GetUIObjectByIndex<UIButton>(34);
		goJoinNml = GetUIObjectByIndex<Transform>(35).gameObject;
		goJoinGrey = GetUIObjectByIndex<Transform>(36).gameObject;
		goJoinFinish = GetUIObjectByIndex<Transform>(37).gameObject;
		btnDelete = GetUIObjectByIndex<UIButton>(38);
		btnRemove = GetUIObjectByIndex<UIButton>(39);
		btnRefuse = GetUIObjectByIndex<UIButton>(40);
		btnAgree = GetUIObjectByIndex<UIButton>(41);
	}
}
