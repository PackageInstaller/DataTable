using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsStrategyInfoItem : UIMonoBase
{
	public GameObject goLv;

	public GameObject goMaxLv;

	public GameObject goNormalLv;

	public UITextMeshPro txtLv;

	public UIScrollView scrollInfo;

	public GameObject goAttrTitle;

	public TextMeshProUGUI txtAttrTitle;

	public UIList_New listAttr;

	public GameObject goSkillTitle;

	public TextMeshProUGUI txtSkillTitle;

	public GameObject goSkill;

	public GameObject goSkillState;

	public Image imgSkillIcon;

	public UITextMeshPro txtSkillName;

	public GameObject goSkillGrade;

	public GameObject goSkillLvOld;

	public UITextMeshPro txtSkillLvOld;

	public GameObject goArrow;

	public GameObject goSkillLvNew;

	public UITextMeshPro txtSkillLvNew;

	public GameObject goSkillTag;

	public UITextMeshPro txtSkillTag;

	public UIButton btnSkill;

	public GameObject goDesc;

	public UITextMeshPro txtSkillDesc;

	public GameObject goRewardInfo;

	public GameObject goRewardTitle;

	public UIScrollView scrollRewardList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLv = GetUIObjectByIndex<Transform>(0).gameObject;
		goMaxLv = GetUIObjectByIndex<Transform>(1).gameObject;
		goNormalLv = GetUIObjectByIndex<Transform>(2).gameObject;
		txtLv = GetUIObjectByIndex<UITextMeshPro>(3);
		scrollInfo = GetUIObjectByIndex<UIScrollView>(4);
		goAttrTitle = GetUIObjectByIndex<Transform>(5).gameObject;
		txtAttrTitle = GetUIObjectByIndex<TextMeshProUGUI>(6);
		listAttr = GetUIObjectByIndex<UIList_New>(7);
		goSkillTitle = GetUIObjectByIndex<Transform>(16).gameObject;
		txtSkillTitle = GetUIObjectByIndex<TextMeshProUGUI>(17);
		goSkill = GetUIObjectByIndex<Transform>(18).gameObject;
		goSkillState = GetUIObjectByIndex<Transform>(19).gameObject;
		imgSkillIcon = GetUIObjectByIndex<Image>(20);
		txtSkillName = GetUIObjectByIndex<UITextMeshPro>(21);
		goSkillGrade = GetUIObjectByIndex<Transform>(22).gameObject;
		goSkillLvOld = GetUIObjectByIndex<Transform>(23).gameObject;
		txtSkillLvOld = GetUIObjectByIndex<UITextMeshPro>(24);
		goArrow = GetUIObjectByIndex<Transform>(25).gameObject;
		goSkillLvNew = GetUIObjectByIndex<Transform>(26).gameObject;
		txtSkillLvNew = GetUIObjectByIndex<UITextMeshPro>(27);
		goSkillTag = GetUIObjectByIndex<Transform>(28).gameObject;
		txtSkillTag = GetUIObjectByIndex<UITextMeshPro>(29);
		btnSkill = GetUIObjectByIndex<UIButton>(30);
		goDesc = GetUIObjectByIndex<Transform>(31).gameObject;
		txtSkillDesc = GetUIObjectByIndex<UITextMeshPro>(32);
		goRewardInfo = GetUIObjectByIndex<Transform>(33).gameObject;
		goRewardTitle = GetUIObjectByIndex<Transform>(34).gameObject;
		scrollRewardList = GetUIObjectByIndex<UIScrollView>(35);
	}
}
