using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTowerSelectEnemyDetailsItem : UIMonoBase
{
	public UITextMeshPro txtEnemyTitle;

	public Transform BtnComEnemyHeadItem;

	public Image imgHead;

	public Transform transTag;

	public UITextMeshPro txtHeadTag;

	public UITextMeshPro txtEnemyName;

	public Image imgEnemyIcon;

	public UITextMeshPro txtTag;

	public UITextMeshPro txtSkillTips;

	public UITextMeshPro txtSkillDetailTips;

	public Transform transGrpBottom;

	public Button btnArrowL;

	public Button btnArrowR;

	public UIList listDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtEnemyTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		BtnComEnemyHeadItem = GetUIObjectByIndex<Transform>(1);
		imgHead = GetUIObjectByIndex<Image>(2);
		transTag = GetUIObjectByIndex<Transform>(3);
		txtHeadTag = GetUIObjectByIndex<UITextMeshPro>(4);
		txtEnemyName = GetUIObjectByIndex<UITextMeshPro>(5);
		imgEnemyIcon = GetUIObjectByIndex<Image>(6);
		txtTag = GetUIObjectByIndex<UITextMeshPro>(7);
		txtSkillTips = GetUIObjectByIndex<UITextMeshPro>(8);
		txtSkillDetailTips = GetUIObjectByIndex<UITextMeshPro>(9);
		transGrpBottom = GetUIObjectByIndex<Transform>(10);
		btnArrowL = GetUIObjectByIndex<Button>(11);
		btnArrowR = GetUIObjectByIndex<Button>(12);
		listDot = GetUIObjectByIndex<UIList>(13);
	}
}
