using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryProbabilityCellItem : UIMonoBase
{
	public RawImage imgBg;

	public Image imgIcon;

	public UITextMeshPro txtName;

	public UITextMeshPro txtProbability;

	public GameObject goReceived;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<RawImage>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtName = GetUIObjectByIndex<UITextMeshPro>(2);
		txtProbability = GetUIObjectByIndex<UITextMeshPro>(3);
		goReceived = GetUIObjectByIndex<Transform>(4).gameObject;
	}
}
