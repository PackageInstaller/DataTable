using TMPro;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoQuantitySelectorItem : UIMonoBase
{
	public TMP_InputField inputQuantity;

	public UIButton btnMax;

	public UIButton btnMin;

	public UIButton btnAdd;

	public Image imgIcon;

	public UIButton btnLose;

	public override void RegisterUI()
	{
		base.RegisterUI();
		inputQuantity = GetUIObjectByIndex<TMP_InputField>(0);
		btnMax = GetUIObjectByIndex<UIButton>(1);
		btnMin = GetUIObjectByIndex<UIButton>(2);
		btnAdd = GetUIObjectByIndex<UIButton>(3);
		imgIcon = GetUIObjectByIndex<Image>(4);
		btnLose = GetUIObjectByIndex<UIButton>(5);
	}
}
