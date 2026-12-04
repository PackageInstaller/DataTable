using Model;
using UnityEngine;

namespace CSnap.Client;

public class MonoComTopTabBtnItem : UIMonoBase
{
	public UITextMeshPro txtTabName;

	public UITextMeshPro txtTabNameNoSel;

	public GameObject goLine;

	public RedDotItem reddotRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTabNameNoSel = GetUIObjectByIndex<UITextMeshPro>(1);
		goLine = GetUIObjectByIndex<Transform>(2).gameObject;
		reddotRedDot = GetUIObjectByIndex<RedDotItem>(3);
	}
}
