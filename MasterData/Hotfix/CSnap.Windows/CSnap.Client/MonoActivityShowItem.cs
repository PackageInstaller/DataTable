using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityShowItem : UIMonoBase
{
	public Transform AssetShowItem;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public UITextMeshPro txtSkinBeLong;

	public Image imgSkinQuality;

	public UITextMeshPro txtSkinName;

	public UITextMeshPro txtSkinDesc;

	public Transform CarouselIndicatorItem;

	public UIButton btnPreViewLeft;

	public UIButton btnPreViewRight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		AssetShowItem = GetUIObjectByIndex<Transform>(0);
		btnGotoShow = GetUIObjectByIndex<UIButton>(6);
		imgIcon = GetUIObjectByIndex<Image>(7);
		txtSkinBeLong = GetUIObjectByIndex<UITextMeshPro>(8);
		imgSkinQuality = GetUIObjectByIndex<Image>(9);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(10);
		txtSkinDesc = GetUIObjectByIndex<UITextMeshPro>(11);
		CarouselIndicatorItem = GetUIObjectByIndex<Transform>(12);
		btnPreViewLeft = GetUIObjectByIndex<UIButton>(15);
		btnPreViewRight = GetUIObjectByIndex<UIButton>(16);
	}
}
