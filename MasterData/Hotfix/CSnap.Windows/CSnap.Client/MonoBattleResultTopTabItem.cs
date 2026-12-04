using UnityEngine;

namespace CSnap.Client;

public class MonoBattleResultTopTabItem : UIMonoBase
{
	public GameObject goLine;

	public UITextMeshPro txtTabName;

	public UITextMeshPro txtTabNameNoSel;

	public Transform transRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLine = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTabNameNoSel = GetUIObjectByIndex<UITextMeshPro>(2);
		transRedDot = GetUIObjectByIndex<Transform>(3);
	}
}
