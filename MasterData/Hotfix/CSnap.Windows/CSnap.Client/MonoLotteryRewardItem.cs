using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryRewardItem : UIMonoBase
{
	public RawImage rawimgBigBg;

	public Transform FxGroup;

	public Transform PatLightBursts;

	public Image imgItem;

	public GameObject goNum;

	public UITextMeshPro txtNumber;

	public GameObject goReceived;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgBigBg = GetUIObjectByIndex<RawImage>(0);
		FxGroup = GetUIObjectByIndex<Transform>(1);
		PatLightBursts = GetUIObjectByIndex<Transform>(2);
		imgItem = GetUIObjectByIndex<Image>(3);
		goNum = GetUIObjectByIndex<Transform>(4).gameObject;
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(5);
		goReceived = GetUIObjectByIndex<Transform>(6).gameObject;
	}
}
