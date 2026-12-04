using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoomUserItem : UIMonoBase
{
	public Image imgPVPBg;

	public Image imgPVEBg;

	public GameObject goInfo;

	public Image imgIcon;

	public GameObject goVoice;

	public GameObject goTitleName;

	public UITextMeshPro txtRoleName;

	public UITextMeshPro txtAIName;

	public Image imgAI;

	public Image imgRoomOwner;

	public Image imgPrepare;

	public UIButton btnMore;

	public Transform Root;

	public UIButton btnChangeRole;

	public GameObject goEmpty;

	public UITextMeshPro txtTitle;

	public GameObject goBtnMenu;

	public GameObject goLayoutBtn;

	public UIButton btnUserInfo;

	public UIButton btnAdd;

	public UIButton btnAddAI;

	public UIButton btnChange;

	public UIButton btnChangeSent;

	public UIButton btnRemoveAI;

	public UIButton btnOut;

	public UIButton btnReturn;

	public Transform transDrag;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgPVPBg = GetUIObjectByIndex<Image>(0);
		imgPVEBg = GetUIObjectByIndex<Image>(1);
		goInfo = GetUIObjectByIndex<Transform>(2).gameObject;
		imgIcon = GetUIObjectByIndex<Image>(3);
		goVoice = GetUIObjectByIndex<Transform>(4).gameObject;
		goTitleName = GetUIObjectByIndex<Transform>(5).gameObject;
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(9);
		txtAIName = GetUIObjectByIndex<UITextMeshPro>(10);
		imgAI = GetUIObjectByIndex<Image>(11);
		imgRoomOwner = GetUIObjectByIndex<Image>(12);
		imgPrepare = GetUIObjectByIndex<Image>(13);
		btnMore = GetUIObjectByIndex<UIButton>(14);
		Root = GetUIObjectByIndex<Transform>(15);
		btnChangeRole = GetUIObjectByIndex<UIButton>(16);
		goEmpty = GetUIObjectByIndex<Transform>(17).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(18);
		goBtnMenu = GetUIObjectByIndex<Transform>(19).gameObject;
		goLayoutBtn = GetUIObjectByIndex<Transform>(20).gameObject;
		btnUserInfo = GetUIObjectByIndex<UIButton>(21);
		btnAdd = GetUIObjectByIndex<UIButton>(22);
		btnAddAI = GetUIObjectByIndex<UIButton>(23);
		btnChange = GetUIObjectByIndex<UIButton>(24);
		btnChangeSent = GetUIObjectByIndex<UIButton>(25);
		btnRemoveAI = GetUIObjectByIndex<UIButton>(26);
		btnOut = GetUIObjectByIndex<UIButton>(27);
		btnReturn = GetUIObjectByIndex<UIButton>(28);
		transDrag = GetUIObjectByIndex<Transform>(29);
	}
}
