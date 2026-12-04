using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActiveTaskProductItem : UIMonoBase
{
	public Image imgQuality;

	public Image imgItem;

	public UITextMeshPro txtCount;

	public GameObject goDarkMask;

	public GameObject goReceived;

	public GameObject goLock;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtRemain;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgQuality = GetUIObjectByIndex<Image>(0);
		imgItem = GetUIObjectByIndex<Image>(1);
		txtCount = GetUIObjectByIndex<UITextMeshPro>(2);
		goDarkMask = GetUIObjectByIndex<Transform>(3).gameObject;
		goReceived = GetUIObjectByIndex<Transform>(4).gameObject;
		goLock = GetUIObjectByIndex<Transform>(5).gameObject;
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(6);
		txtRemain = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
