using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDRoleInfoPopPanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public Image imgHghlight;

	public Image imgQualityBg;

	public Image imgIcon;

	public UITextMeshPro txtName;

	public UITextMeshPro txtDes;

	public UIScrollView scrollList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(2);
		imgHghlight = GetUIObjectByIndex<Image>(3);
		imgQualityBg = GetUIObjectByIndex<Image>(4);
		imgIcon = GetUIObjectByIndex<Image>(5);
		txtName = GetUIObjectByIndex<UITextMeshPro>(6);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(7);
		scrollList = GetUIObjectByIndex<UIScrollView>(8);
	}
}
