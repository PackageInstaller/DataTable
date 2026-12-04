using UnityEngine;

namespace CSnap.Client;

public class MonoRoleDetailsStrategyNumItem : UIMonoBase
{
	public GameObject goNml;

	public UITextMeshPro txtNml;

	public GameObject goSel;

	public UITextMeshPro txtSel;

	public GameObject goLabel;

	public GameObject goNext;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNml = GetUIObjectByIndex<Transform>(0).gameObject;
		txtNml = GetUIObjectByIndex<UITextMeshPro>(1);
		goSel = GetUIObjectByIndex<Transform>(2).gameObject;
		txtSel = GetUIObjectByIndex<UITextMeshPro>(3);
		goLabel = GetUIObjectByIndex<Transform>(4).gameObject;
		goNext = GetUIObjectByIndex<Transform>(5).gameObject;
	}
}
