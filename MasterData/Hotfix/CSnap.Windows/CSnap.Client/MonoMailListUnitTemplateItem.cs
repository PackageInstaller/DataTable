using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMailListUnitTemplateItem : UIMonoBase
{
	public Transform Root;

	public Transform rootNormal;

	public Image imgIconUnselected;

	public UITextMeshPro txtDesUnselected;

	public Transform rootOn;

	public Image imgIconSelect;

	public UITextMeshPro txtDesSelect;

	public ScrollRect scrollTitle;

	public UITextMeshPro txtLabelSelect;

	public GameObject goReward;

	public GameObject goRewardGot;

	public Transform transComFrmRedDotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		rootNormal = GetUIObjectByIndex<Transform>(1);
		imgIconUnselected = GetUIObjectByIndex<Image>(2);
		txtDesUnselected = GetUIObjectByIndex<UITextMeshPro>(3);
		rootOn = GetUIObjectByIndex<Transform>(4);
		imgIconSelect = GetUIObjectByIndex<Image>(5);
		txtDesSelect = GetUIObjectByIndex<UITextMeshPro>(6);
		scrollTitle = GetUIObjectByIndex<ScrollRect>(7);
		txtLabelSelect = GetUIObjectByIndex<UITextMeshPro>(8);
		goReward = GetUIObjectByIndex<Transform>(9).gameObject;
		goRewardGot = GetUIObjectByIndex<Transform>(10).gameObject;
		transComFrmRedDotItem = GetUIObjectByIndex<Transform>(11);
	}
}
