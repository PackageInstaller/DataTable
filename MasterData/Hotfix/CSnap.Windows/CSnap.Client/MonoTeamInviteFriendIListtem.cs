using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTeamInviteFriendIListtem : UIMonoBase
{
	public CanvasGroup canvasGroupContent;

	public GameObject goBg;

	public GameObject goCard;

	public Transform transCard;

	public Transform UserHeadItemView;

	public Transform ComUserNameItem;

	public UITextMeshPro txtUserName;

	public Transform grpRank;

	public Image imgRankIcon;

	public UITextMeshPro txtRankName;

	public UITextMeshPro txtState;

	public GameObject goAction;

	public GameObject goAdd;

	public UIButton btnAdd;

	public UIButton btnArrow;

	public Image imgJoinArrow;

	public GameObject goInvite;

	public UIButton btnApplyFor;

	public Image imgSelApply;

	public UITextMeshPro txtApply;

	public UIButton btnInvite;

	public Image imgSel;

	public UITextMeshPro txtInvitation;

	public Transform transWait;

	public UITextMeshPro txtInvite;

	public UITextMeshPro txtApplay;

	public override void RegisterUI()
	{
		base.RegisterUI();
		canvasGroupContent = GetUIObjectByIndex<CanvasGroup>(0);
		goBg = GetUIObjectByIndex<Transform>(1).gameObject;
		goCard = GetUIObjectByIndex<Transform>(2).gameObject;
		transCard = GetUIObjectByIndex<Transform>(3);
		UserHeadItemView = GetUIObjectByIndex<Transform>(4);
		ComUserNameItem = GetUIObjectByIndex<Transform>(5);
		txtUserName = GetUIObjectByIndex<UITextMeshPro>(9);
		grpRank = GetUIObjectByIndex<Transform>(10);
		imgRankIcon = GetUIObjectByIndex<Image>(11);
		txtRankName = GetUIObjectByIndex<UITextMeshPro>(12);
		txtState = GetUIObjectByIndex<UITextMeshPro>(13);
		goAction = GetUIObjectByIndex<Transform>(14).gameObject;
		goAdd = GetUIObjectByIndex<Transform>(15).gameObject;
		btnAdd = GetUIObjectByIndex<UIButton>(16);
		btnArrow = GetUIObjectByIndex<UIButton>(17);
		imgJoinArrow = GetUIObjectByIndex<Image>(18);
		goInvite = GetUIObjectByIndex<Transform>(19).gameObject;
		btnApplyFor = GetUIObjectByIndex<UIButton>(20);
		imgSelApply = GetUIObjectByIndex<Image>(21);
		txtApply = GetUIObjectByIndex<UITextMeshPro>(22);
		btnInvite = GetUIObjectByIndex<UIButton>(23);
		imgSel = GetUIObjectByIndex<Image>(24);
		txtInvitation = GetUIObjectByIndex<UITextMeshPro>(25);
		transWait = GetUIObjectByIndex<Transform>(26);
		txtInvite = GetUIObjectByIndex<UITextMeshPro>(27);
		txtApplay = GetUIObjectByIndex<UITextMeshPro>(28);
	}
}
