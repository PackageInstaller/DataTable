using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDRoleInfoPanelController : UIMonoBase
{
	public UIButton btnClose;

	public Image imgQuality2;

	public Image imgQuality1;

	public Image imgSkillIcon;

	public RawImage rawimgRole;

	public UITextMeshPro txtRoleName;

	public UITextMeshPro txtWinRate;

	public UITextMeshPro txtSkillName;

	public UITextMeshPro txtSkillLevel;

	public GameObject goType;

	public UITextMeshPro txtSkillTag;

	public UIScrollView scrollDes;

	public UITextMeshPro txtSkillDes;

	public UIList_New listRoleFeature;

	public UIList_New listCoreSuit;

	public GameObject goCoreSuitBg;

	public UIButton btnShow;

	public GameObject goFold;

	public UITextMeshPro txtExpandNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		imgQuality2 = GetUIObjectByIndex<Image>(1);
		imgQuality1 = GetUIObjectByIndex<Image>(2);
		imgSkillIcon = GetUIObjectByIndex<Image>(3);
		rawimgRole = GetUIObjectByIndex<RawImage>(4);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(5);
		txtWinRate = GetUIObjectByIndex<UITextMeshPro>(6);
		txtSkillName = GetUIObjectByIndex<UITextMeshPro>(7);
		txtSkillLevel = GetUIObjectByIndex<UITextMeshPro>(8);
		goType = GetUIObjectByIndex<Transform>(9).gameObject;
		txtSkillTag = GetUIObjectByIndex<UITextMeshPro>(10);
		scrollDes = GetUIObjectByIndex<UIScrollView>(11);
		txtSkillDes = GetUIObjectByIndex<UITextMeshPro>(12);
		listRoleFeature = GetUIObjectByIndex<UIList_New>(13);
		listCoreSuit = GetUIObjectByIndex<UIList_New>(16);
		goCoreSuitBg = GetUIObjectByIndex<Transform>(17).gameObject;
		btnShow = GetUIObjectByIndex<UIButton>(20);
		goFold = GetUIObjectByIndex<Transform>(21).gameObject;
		txtExpandNum = GetUIObjectByIndex<UITextMeshPro>(22);
	}
}
