using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryNightLimitPanelController : UIMonoBase
{
	public TextMeshProUGUI txtTitleHint;

	public TextMeshProUGUI txtSubject01;

	public TextMeshProUGUI txtSubject02;

	public GameObject goComItem;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public UIButton btnPurchase;

	public UITextMeshPro txtPurchase;

	public Image imgDrawIcon;

	public UITextMeshPro txtDrawNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitleHint = GetUIObjectByIndex<TextMeshProUGUI>(0);
		txtSubject01 = GetUIObjectByIndex<TextMeshProUGUI>(1);
		txtSubject02 = GetUIObjectByIndex<TextMeshProUGUI>(2);
		goComItem = GetUIObjectByIndex<Transform>(3).gameObject;
		btnConfirm = GetUIObjectByIndex<UIButton>(18);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(19);
		btnPurchase = GetUIObjectByIndex<UIButton>(20);
		txtPurchase = GetUIObjectByIndex<UITextMeshPro>(21);
		imgDrawIcon = GetUIObjectByIndex<Image>(22);
		txtDrawNum = GetUIObjectByIndex<UITextMeshPro>(23);
	}
}
