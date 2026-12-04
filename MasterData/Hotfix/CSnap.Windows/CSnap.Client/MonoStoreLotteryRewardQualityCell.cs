using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreLotteryRewardQualityCell : UIMonoBase
{
	public RawImage rawimgQuality;

	public Animation aniGolden;

	public RawImage rawimgSkinIcon;

	public Image imgIcon;

	public GameObject goTrial;

	public UITextMeshPro txtSkinName;

	public GameObject goNew;

	public GameObject goConvert;

	public UITextMeshPro txtConvertTitle;

	public UITextMeshPro txtConvertNum;

	public Image imgConvertIcon;

	public GameObject goConvertHint;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgQuality = GetUIObjectByIndex<RawImage>(0);
		aniGolden = GetUIObjectByIndex<Animation>(1);
		rawimgSkinIcon = GetUIObjectByIndex<RawImage>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		goTrial = GetUIObjectByIndex<Transform>(4).gameObject;
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(5);
		goNew = GetUIObjectByIndex<Transform>(6).gameObject;
		goConvert = GetUIObjectByIndex<Transform>(7).gameObject;
		txtConvertTitle = GetUIObjectByIndex<UITextMeshPro>(8);
		txtConvertNum = GetUIObjectByIndex<UITextMeshPro>(9);
		imgConvertIcon = GetUIObjectByIndex<Image>(10);
		goConvertHint = GetUIObjectByIndex<Transform>(11).gameObject;
	}
}
