using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoEditTeamFilterItem : UIMonoBase
{
	public Transform transItemCheckmarkSingle;

	public Image imgFilterSelectSingle;

	public Transform transItemCheckmark;

	public Image imgFilterSelect;

	public Image imgToggle;

	public UITextMeshPro txtItemType;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transItemCheckmarkSingle = GetUIObjectByIndex<Transform>(0);
		imgFilterSelectSingle = GetUIObjectByIndex<Image>(1);
		transItemCheckmark = GetUIObjectByIndex<Transform>(2);
		imgFilterSelect = GetUIObjectByIndex<Image>(3);
		imgToggle = GetUIObjectByIndex<Image>(4);
		txtItemType = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
