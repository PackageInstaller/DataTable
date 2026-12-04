using Model;
using UnityEngine;

namespace CSnap.Client;

public class MonoStoreTopTabBtnItem : UIMonoBase
{
	public GameObject goLine;

	public UITextMeshPro txtTabName;

	public UITextMeshPro txtTabNameNoSel;

	public RedDotItem reddotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLine = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTabNameNoSel = GetUIObjectByIndex<UITextMeshPro>(2);
		reddotItem = GetUIObjectByIndex<RedDotItem>(3);
	}
}
