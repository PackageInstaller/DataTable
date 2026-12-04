using Model;
using UnityEngine;

namespace CSnap.Client;

public class MonoLimitedBPTopTabCellItem : UIMonoBase
{
	public GameObject goLine;

	public UITextMeshPro txtTabName;

	public RedDotItem reddotRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLine = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(1);
		reddotRedDot = GetUIObjectByIndex<RedDotItem>(2);
	}
}
