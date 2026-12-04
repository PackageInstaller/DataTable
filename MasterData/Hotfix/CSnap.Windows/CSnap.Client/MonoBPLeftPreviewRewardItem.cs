using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPLeftPreviewRewardItem : UIMonoBase
{
	public UIButton btnPreViewLeft;

	public Image imgIcon;

	public UIButton btnPreViewRight;

	public UIButton btnPreView;

	public UITextMeshPro txtRewardInfo;

	public Image imgRewardName;

	public Image imgQuality;

	public Image imgQuality1;

	public Image imgQuality2;

	public UITextMeshPro txtTitle;

	public Transform CarouselIndicatorItem;

	public Transform AssetShowItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnPreViewLeft = GetUIObjectByIndex<UIButton>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		btnPreViewRight = GetUIObjectByIndex<UIButton>(2);
		btnPreView = GetUIObjectByIndex<UIButton>(3);
		txtRewardInfo = GetUIObjectByIndex<UITextMeshPro>(4);
		imgRewardName = GetUIObjectByIndex<Image>(5);
		imgQuality = GetUIObjectByIndex<Image>(6);
		imgQuality1 = GetUIObjectByIndex<Image>(7);
		imgQuality2 = GetUIObjectByIndex<Image>(8);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(9);
		CarouselIndicatorItem = GetUIObjectByIndex<Transform>(10);
		AssetShowItem = GetUIObjectByIndex<Transform>(13);
	}
}
