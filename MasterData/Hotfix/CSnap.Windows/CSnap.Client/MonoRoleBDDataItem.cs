using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleBDDataItem : UIMonoBase
{
	public Transform Root;

	public UITextMeshPro txtIndex;

	public GameObject goRoleEmpty;

	public GameObject goRoleNormal;

	public RawImage rawimgRole;

	public Image imgBgQuality;

	public GameObject goSkillEmpty;

	public GameObject goSkill;

	public GameObject goRoleSkillItem;

	public GameObject goHighlight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		txtIndex = GetUIObjectByIndex<UITextMeshPro>(1);
		goRoleEmpty = GetUIObjectByIndex<Transform>(2).gameObject;
		goRoleNormal = GetUIObjectByIndex<Transform>(3).gameObject;
		rawimgRole = GetUIObjectByIndex<RawImage>(4);
		imgBgQuality = GetUIObjectByIndex<Image>(5);
		goSkillEmpty = GetUIObjectByIndex<Transform>(6).gameObject;
		goSkill = GetUIObjectByIndex<Transform>(7).gameObject;
		goRoleSkillItem = GetUIObjectByIndex<Transform>(8).gameObject;
		goHighlight = GetUIObjectByIndex<Transform>(13).gameObject;
	}
}
