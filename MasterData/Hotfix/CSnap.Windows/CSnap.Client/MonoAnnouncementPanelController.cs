using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAnnouncementPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UIButton btnActivityToggle;

	public Transform normalRootAct;

	public Transform isOnRootAct;

	public Transform contentRedPotAct;

	public UIButton btnSystemToggle;

	public Transform normalRootSys;

	public Transform isOnRootSys;

	public Transform contentRedPotSys;

	public UISelectScrollView scrollL;

	public Transform contentL;

	public Transform InforPanelR;

	public Transform transTitle;

	public UITextMeshPro txtAnnounce;

	public ScrollRect scrollInformation;

	public Transform contentR;

	public Transform transImg;

	public Transform waitImg;

	public RawImage rawimgAnnounce;

	public Transform uibtnJump;

	public Transform AnnounceInfoItem;

	public Transform waitTitleImg;

	public RawImage rawimgTitle;

	public UIList_New listContent;

	public Transform scrollbar;

	public GameObject goWait;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		btnActivityToggle = GetUIObjectByIndex<UIButton>(4);
		normalRootAct = GetUIObjectByIndex<Transform>(5);
		isOnRootAct = GetUIObjectByIndex<Transform>(6);
		contentRedPotAct = GetUIObjectByIndex<Transform>(7);
		btnSystemToggle = GetUIObjectByIndex<UIButton>(8);
		normalRootSys = GetUIObjectByIndex<Transform>(9);
		isOnRootSys = GetUIObjectByIndex<Transform>(10);
		contentRedPotSys = GetUIObjectByIndex<Transform>(11);
		scrollL = GetUIObjectByIndex<UISelectScrollView>(12);
		contentL = GetUIObjectByIndex<Transform>(13);
		InforPanelR = GetUIObjectByIndex<Transform>(14);
		transTitle = GetUIObjectByIndex<Transform>(15);
		txtAnnounce = GetUIObjectByIndex<UITextMeshPro>(16);
		scrollInformation = GetUIObjectByIndex<ScrollRect>(17);
		contentR = GetUIObjectByIndex<Transform>(18);
		transImg = GetUIObjectByIndex<Transform>(19);
		waitImg = GetUIObjectByIndex<Transform>(20);
		rawimgAnnounce = GetUIObjectByIndex<RawImage>(21);
		uibtnJump = GetUIObjectByIndex<Transform>(22);
		AnnounceInfoItem = GetUIObjectByIndex<Transform>(23);
		waitTitleImg = GetUIObjectByIndex<Transform>(24);
		rawimgTitle = GetUIObjectByIndex<RawImage>(25);
		listContent = GetUIObjectByIndex<UIList_New>(26);
		scrollbar = GetUIObjectByIndex<Transform>(30);
		goWait = GetUIObjectByIndex<Transform>(31).gameObject;
	}
}
