using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoIntegratedDropdownView : UIMonoBase
{
	public UITextMeshPro txtCaptionType;

	public Image imgDownType;

	public Image imgUpType;

	public Transform transContent;

	public GameObject goToggle;

	public GameObject goLine;

	public GameObject goSort;

	public GameObject goHide;

	public GameObject goSortItem;

	public GameObject goItem;

	public UITextMeshPro txtItemQuality;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtCaptionType = GetUIObjectByIndex<UITextMeshPro>(0);
		imgDownType = GetUIObjectByIndex<Image>(1);
		imgUpType = GetUIObjectByIndex<Image>(2);
		transContent = GetUIObjectByIndex<Transform>(3);
		goToggle = GetUIObjectByIndex<Transform>(4).gameObject;
		goLine = GetUIObjectByIndex<Transform>(5).gameObject;
		goSort = GetUIObjectByIndex<Transform>(6).gameObject;
		goHide = GetUIObjectByIndex<Transform>(7).gameObject;
		goSortItem = GetUIObjectByIndex<Transform>(8).gameObject;
		goItem = GetUIObjectByIndex<Transform>(9).gameObject;
		txtItemQuality = GetUIObjectByIndex<UITextMeshPro>(10);
	}
}
