using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSubscribeCellItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public Image imgIcon;

	public UIScrollView scrollItem;

	public GameObject goReceived;

	public UITextMeshPro txtEnter;

	public UIButton btnReceive;

	public UIButton btnGoto;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		scrollItem = GetUIObjectByIndex<UIScrollView>(2);
		goReceived = GetUIObjectByIndex<Transform>(3).gameObject;
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(4);
		btnReceive = GetUIObjectByIndex<UIButton>(5);
		btnGoto = GetUIObjectByIndex<UIButton>(6);
	}
}
