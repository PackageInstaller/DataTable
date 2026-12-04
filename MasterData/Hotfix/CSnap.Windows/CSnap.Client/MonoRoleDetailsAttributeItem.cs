using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsAttributeItem : UIMonoBase
{
	public Image imgAttrIcon;

	public UITextMeshPro txtAttributeName;

	public UITextMeshPro txtSkillLvBefore;

	public UIToggleEx toggleAttr;

	public Transform transRoleDetailsItem;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		toggleAttr = GetUIObjectByIndex<UIToggleEx>(0);
		transRoleDetailsItem = GetUIObjectByIndex<Transform>(1);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
