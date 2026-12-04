using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleStoreBDGoodsItem : UIMonoBase
{
	public Image imgQuality1;

	public Image imgQuality2;

	public GameObject goSkillIconRoot;

	public GameObject goRoleBDCardIconItem;

	public GameObject goBDCardIconItem;

	public GameObject goOther;

	public UITextMeshPro txtName;

	public Transform grpTag;

	public UITextMeshPro txtTagName1;

	public UITextMeshPro txtCost;

	public UITextMeshPro txtDesc;

	public GameObject goSelected;

	public Transform maskRole;

	public Image imgRoleIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgQuality1 = GetUIObjectByIndex<Image>(0);
		imgQuality2 = GetUIObjectByIndex<Image>(1);
		goSkillIconRoot = GetUIObjectByIndex<Transform>(2).gameObject;
		goRoleBDCardIconItem = GetUIObjectByIndex<Transform>(3).gameObject;
		goBDCardIconItem = GetUIObjectByIndex<Transform>(8).gameObject;
		goOther = GetUIObjectByIndex<Transform>(13).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(15);
		grpTag = GetUIObjectByIndex<Transform>(16);
		txtTagName1 = GetUIObjectByIndex<UITextMeshPro>(17);
		txtCost = GetUIObjectByIndex<UITextMeshPro>(18);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(19);
		goSelected = GetUIObjectByIndex<Transform>(20).gameObject;
		maskRole = GetUIObjectByIndex<Transform>(21);
		imgRoleIcon = GetUIObjectByIndex<Image>(22);
	}
}
