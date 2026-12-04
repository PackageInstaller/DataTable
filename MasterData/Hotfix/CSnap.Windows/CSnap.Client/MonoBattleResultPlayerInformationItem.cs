using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPlayerInformationItem : UIMonoBase
{
	public Image imgHead;

	public Image imgMask;

	public Image imgLevelBg;

	public UITextMeshPro txtLevelNumber;

	public Image imgSelectBack;

	public Image imgLevelBgSelect;

	public UITextMeshPro txtLevelNumberSelect;

	public Image imgUse;

	public Image imgHeadFrame;

	public UITextMeshPro txtName;

	public UITextMeshPro txtKNum;

	public UITextMeshPro txtDNum;

	public UITextMeshPro txtANum;

	public Button btnThumbsUp;

	public UITextMeshPro txtThumbsUpNum;

	public Button btnAddFriend1;

	public GameObject goMvp;

	public Transform scorepanel;

	public UITextMeshPro txtGrade;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgHead = GetUIObjectByIndex<Image>(0);
		imgMask = GetUIObjectByIndex<Image>(1);
		imgLevelBg = GetUIObjectByIndex<Image>(2);
		txtLevelNumber = GetUIObjectByIndex<UITextMeshPro>(3);
		imgSelectBack = GetUIObjectByIndex<Image>(4);
		imgLevelBgSelect = GetUIObjectByIndex<Image>(5);
		txtLevelNumberSelect = GetUIObjectByIndex<UITextMeshPro>(6);
		imgUse = GetUIObjectByIndex<Image>(7);
		imgHeadFrame = GetUIObjectByIndex<Image>(8);
		txtName = GetUIObjectByIndex<UITextMeshPro>(9);
		txtKNum = GetUIObjectByIndex<UITextMeshPro>(10);
		txtDNum = GetUIObjectByIndex<UITextMeshPro>(11);
		txtANum = GetUIObjectByIndex<UITextMeshPro>(12);
		btnThumbsUp = GetUIObjectByIndex<Button>(13);
		txtThumbsUpNum = GetUIObjectByIndex<UITextMeshPro>(14);
		btnAddFriend1 = GetUIObjectByIndex<Button>(15);
		goMvp = GetUIObjectByIndex<Transform>(16).gameObject;
		scorepanel = GetUIObjectByIndex<Transform>(17);
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(18);
	}
}
