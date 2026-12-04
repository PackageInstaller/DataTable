using Model;
using UnityEngine;

namespace CSnap.Client;

public class MonoPanelTopTabBtnItem : UIMonoBase
{
	public UITextMeshPro txtTabName;

	public GameObject goLineLeft;

	public GameObject goLineRight;

	public RedDotItem reddotRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(0);
		goLineLeft = GetUIObjectByIndex<Transform>(1).gameObject;
		goLineRight = GetUIObjectByIndex<Transform>(2).gameObject;
		reddotRedDot = GetUIObjectByIndex<RedDotItem>(3);
	}
}
