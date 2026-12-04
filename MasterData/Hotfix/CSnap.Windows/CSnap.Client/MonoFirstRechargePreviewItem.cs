using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoFirstRechargePreviewItem : UIMonoBase
{
	public Image imgBg;

	public Image imgItem;

	public GameObject goSkinTag;

	public GameObject goReceived;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		imgItem = GetUIObjectByIndex<Image>(1);
		goSkinTag = GetUIObjectByIndex<Transform>(2).gameObject;
		goReceived = GetUIObjectByIndex<Transform>(3).gameObject;
	}
}
