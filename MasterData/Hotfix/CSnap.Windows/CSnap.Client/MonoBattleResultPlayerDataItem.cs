using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPlayerDataItem : UIMonoBase
{
	public GameObject goMyBgLine;

	public GameObject goBgLine;

	public UIButton btnComPlayerHeadItem;

	public Transform transMask;

	public Image imgSelectBack;

	public Image imgLevelBgSelect;

	public UITextMeshPro txtLevelNumberSelect;

	public Image imgHead;

	public Transform transLevel;

	public UITextMeshPro txtLevelNumber;

	public Transform transImgHeadFrame;

	public Transform transImgUse;

	public GameObject goPlayerData;

	public GameObject goFriendPlayerName;

	public UITextMeshPro txtFriendPlayerName;

	public GameObject goMyName;

	public UITextMeshPro txtMyName;

	public GameObject goMask1;

	public Image imgAvatar1;

	public GameObject goEmpty;

	public GameObject goMask2;

	public Image imgAvatar2;

	public GameObject goMask3;

	public Image imgAvatar3;

	public UITextMeshPro txtKNum;

	public UITextMeshPro txtDNum;

	public UITextMeshPro txtANum;

	public UITextMeshPro txtNumScore;

	public UIButton btnInteract;

	public GameObject goThumsUp;

	public GameObject goAddFriend;

	public GameObject goReport;

	public GameObject goPlayerBD;

	public Image imgGrenade;

	public UIList_New listBD;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goMyBgLine = GetUIObjectByIndex<Transform>(0).gameObject;
		goBgLine = GetUIObjectByIndex<Transform>(1).gameObject;
		btnComPlayerHeadItem = GetUIObjectByIndex<UIButton>(2);
		transMask = GetUIObjectByIndex<Transform>(3);
		imgSelectBack = GetUIObjectByIndex<Image>(4);
		imgLevelBgSelect = GetUIObjectByIndex<Image>(5);
		txtLevelNumberSelect = GetUIObjectByIndex<UITextMeshPro>(6);
		imgHead = GetUIObjectByIndex<Image>(7);
		transLevel = GetUIObjectByIndex<Transform>(8);
		txtLevelNumber = GetUIObjectByIndex<UITextMeshPro>(9);
		transImgHeadFrame = GetUIObjectByIndex<Transform>(10);
		transImgUse = GetUIObjectByIndex<Transform>(11);
		goPlayerData = GetUIObjectByIndex<Transform>(12).gameObject;
		goFriendPlayerName = GetUIObjectByIndex<Transform>(13).gameObject;
		txtFriendPlayerName = GetUIObjectByIndex<UITextMeshPro>(14);
		goMyName = GetUIObjectByIndex<Transform>(15).gameObject;
		txtMyName = GetUIObjectByIndex<UITextMeshPro>(16);
		goMask1 = GetUIObjectByIndex<Transform>(17).gameObject;
		imgAvatar1 = GetUIObjectByIndex<Image>(18);
		goEmpty = GetUIObjectByIndex<Transform>(19).gameObject;
		goMask2 = GetUIObjectByIndex<Transform>(20).gameObject;
		imgAvatar2 = GetUIObjectByIndex<Image>(21);
		goMask3 = GetUIObjectByIndex<Transform>(22).gameObject;
		imgAvatar3 = GetUIObjectByIndex<Image>(23);
		txtKNum = GetUIObjectByIndex<UITextMeshPro>(24);
		txtDNum = GetUIObjectByIndex<UITextMeshPro>(25);
		txtANum = GetUIObjectByIndex<UITextMeshPro>(26);
		txtNumScore = GetUIObjectByIndex<UITextMeshPro>(27);
		btnInteract = GetUIObjectByIndex<UIButton>(28);
		goThumsUp = GetUIObjectByIndex<Transform>(29).gameObject;
		goAddFriend = GetUIObjectByIndex<Transform>(30).gameObject;
		goReport = GetUIObjectByIndex<Transform>(31).gameObject;
		goPlayerBD = GetUIObjectByIndex<Transform>(32).gameObject;
		imgGrenade = GetUIObjectByIndex<Image>(33);
		listBD = GetUIObjectByIndex<UIList_New>(34);
	}
}
