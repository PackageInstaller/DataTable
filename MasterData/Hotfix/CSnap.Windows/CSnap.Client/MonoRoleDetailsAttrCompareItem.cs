using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsAttrCompareItem : UIMonoBase
{
	public Image imgAttriIcon;

	public UITextMeshPro txtAttributeName;

	public Transform transGrpLv;

	public UITextMeshPro txtSkillLvBefore;

	public GameObject goImgArrow;

	public UITextMeshPro txtSkillLvAfter;

	public Slider sliderAttrAfter;

	public Slider sliderAttr;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgAttriIcon = GetUIObjectByIndex<Image>(0);
		txtAttributeName = GetUIObjectByIndex<UITextMeshPro>(1);
		transGrpLv = GetUIObjectByIndex<Transform>(2);
		txtSkillLvBefore = GetUIObjectByIndex<UITextMeshPro>(3);
		goImgArrow = GetUIObjectByIndex<Transform>(4).gameObject;
		txtSkillLvAfter = GetUIObjectByIndex<UITextMeshPro>(5);
		sliderAttrAfter = GetUIObjectByIndex<Slider>(6);
		sliderAttr = GetUIObjectByIndex<Slider>(7);
	}
}
