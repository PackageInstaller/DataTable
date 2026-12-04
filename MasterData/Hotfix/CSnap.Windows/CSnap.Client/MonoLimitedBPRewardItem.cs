using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLimitedBPRewardItem : UIMonoBase
{
	public Image imgMainBPBar;

	public UITextMeshPro txtBPLv;

	public GameObject goNormalItem;

	public GameObject goNormalLock;

	public GameObject goNormalGetDone;

	public GameObject goAdvancedItem;

	public GameObject goAdvancedLock;

	public GameObject goAdvancedGetDone;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMainBPBar = GetUIObjectByIndex<Image>(0);
		txtBPLv = GetUIObjectByIndex<UITextMeshPro>(1);
		goNormalItem = GetUIObjectByIndex<Transform>(2).gameObject;
		goNormalLock = GetUIObjectByIndex<Transform>(15).gameObject;
		goNormalGetDone = GetUIObjectByIndex<Transform>(16).gameObject;
		goAdvancedItem = GetUIObjectByIndex<Transform>(17).gameObject;
		goAdvancedLock = GetUIObjectByIndex<Transform>(18).gameObject;
		goAdvancedGetDone = GetUIObjectByIndex<Transform>(19).gameObject;
	}
}
