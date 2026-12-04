using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultFivePlayerInfoItem : UIMonoBase
{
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

	public UITextMeshPro txtName;

	public UITextMeshPro txtKNum;

	public UITextMeshPro txtDNum;

	public UITextMeshPro txtANum;

	public Button btnThumbsUp;

	public UITextMeshPro txtThumbsUpNum;

	public Button btnAddFriend1;

	public GameObject goMVP;

	public Transform scorepanel;

	public UITextMeshPro txtGrade;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnComPlayerHeadItem = GetUIObjectByIndex<UIButton>(0);
		transMask = GetUIObjectByIndex<Transform>(1);
		imgSelectBack = GetUIObjectByIndex<Image>(2);
		imgLevelBgSelect = GetUIObjectByIndex<Image>(3);
		txtLevelNumberSelect = GetUIObjectByIndex<UITextMeshPro>(4);
		imgHead = GetUIObjectByIndex<Image>(5);
		transLevel = GetUIObjectByIndex<Transform>(6);
		txtLevelNumber = GetUIObjectByIndex<UITextMeshPro>(7);
		transImgHeadFrame = GetUIObjectByIndex<Transform>(8);
		transImgUse = GetUIObjectByIndex<Transform>(9);
		txtName = GetUIObjectByIndex<UITextMeshPro>(10);
		txtKNum = GetUIObjectByIndex<UITextMeshPro>(11);
		txtDNum = GetUIObjectByIndex<UITextMeshPro>(12);
		txtANum = GetUIObjectByIndex<UITextMeshPro>(13);
		btnThumbsUp = GetUIObjectByIndex<Button>(14);
		txtThumbsUpNum = GetUIObjectByIndex<UITextMeshPro>(15);
		btnAddFriend1 = GetUIObjectByIndex<Button>(16);
		goMVP = GetUIObjectByIndex<Transform>(17).gameObject;
		scorepanel = GetUIObjectByIndex<Transform>(18);
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(19);
	}
}
