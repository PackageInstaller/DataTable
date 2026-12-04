using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsSkillItem : UIMonoBase
{
	public GameObject goSkillIconItem;

	public Image imgSkillicon;

	public UITextMeshPro txtSkillName;

	public Transform transGrpType;

	public UITextMeshPro txtSkillType;

	public Transform transGrpLv;

	public UITextMeshPro txtSkillLvBefore;

	public UITextMeshPro txtSkillLvAfter;

	public GameObject goBdIconItem;

	public Transform transBuildDeckCardIconItem;

	public UITextMeshPro txtBDName;

	public UITextMeshPro txtSkillContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSkillIconItem = GetUIObjectByIndex<Transform>(0).gameObject;
		imgSkillicon = GetUIObjectByIndex<Image>(1);
		txtSkillName = GetUIObjectByIndex<UITextMeshPro>(2);
		transGrpType = GetUIObjectByIndex<Transform>(3);
		txtSkillType = GetUIObjectByIndex<UITextMeshPro>(4);
		transGrpLv = GetUIObjectByIndex<Transform>(5);
		txtSkillLvBefore = GetUIObjectByIndex<UITextMeshPro>(6);
		txtSkillLvAfter = GetUIObjectByIndex<UITextMeshPro>(7);
		goBdIconItem = GetUIObjectByIndex<Transform>(8).gameObject;
		transBuildDeckCardIconItem = GetUIObjectByIndex<Transform>(9);
		txtBDName = GetUIObjectByIndex<UITextMeshPro>(11);
		txtSkillContent = GetUIObjectByIndex<UITextMeshPro>(12);
	}
}
