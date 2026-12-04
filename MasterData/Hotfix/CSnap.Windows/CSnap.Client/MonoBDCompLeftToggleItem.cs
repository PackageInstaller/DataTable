using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDCompLeftToggleItem : UIMonoBase
{
	public Image imgRoleHeadIcon;

	public UITextMeshPro txtTitle;

	public GameObject goLock;

	public GameObject goSel;

	public RedDotItem reddotNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgRoleHeadIcon = GetUIObjectByIndex<Image>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		goLock = GetUIObjectByIndex<Transform>(2).gameObject;
		goSel = GetUIObjectByIndex<Transform>(3).gameObject;
		reddotNew = GetUIObjectByIndex<RedDotItem>(4);
	}
}
