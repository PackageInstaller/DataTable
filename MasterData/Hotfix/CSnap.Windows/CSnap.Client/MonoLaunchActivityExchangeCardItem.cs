using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivityExchangeCardItem : UIMonoBase
{
	public GameObject goSignleSelect;

	public GameObject goMultSelect;

	public GameObject goQuantitySelectorItem;

	public Transform QuantitySelectorItem;

	public Image imgItem;

	public UITextMeshPro txtPhase;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtCount;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSignleSelect = GetUIObjectByIndex<Transform>(0).gameObject;
		goMultSelect = GetUIObjectByIndex<Transform>(1).gameObject;
		goQuantitySelectorItem = GetUIObjectByIndex<Transform>(2).gameObject;
		QuantitySelectorItem = GetUIObjectByIndex<Transform>(3);
		imgItem = GetUIObjectByIndex<Image>(6);
		txtPhase = GetUIObjectByIndex<UITextMeshPro>(7);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(8);
		txtCount = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}
