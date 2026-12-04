using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryCapsuleLimitPanelController : UIMonoBase
{
	public RawImage rawimgTitle;

	public TextMeshProUGUI txtTitleHint;

	public TextMeshProUGUI txtSubject01;

	public TextMeshProUGUI txtSubject02;

	public GameObject goComItem;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public UIButton btnDraw;

	public UITextMeshPro txtDarw;

	public GameObject goDiscount;

	public UITextMeshPro txtDiscount;

	public Image imgDrawIcon;

	public UITextMeshPro txtDrawNum;

	public GameObject goFxW;

	public Transform PatLightTail;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgTitle = GetUIObjectByIndex<RawImage>(0);
		txtTitleHint = GetUIObjectByIndex<TextMeshProUGUI>(1);
		txtSubject01 = GetUIObjectByIndex<TextMeshProUGUI>(2);
		txtSubject02 = GetUIObjectByIndex<TextMeshProUGUI>(3);
		goComItem = GetUIObjectByIndex<Transform>(4).gameObject;
		btnConfirm = GetUIObjectByIndex<UIButton>(22);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(23);
		btnDraw = GetUIObjectByIndex<UIButton>(24);
		txtDarw = GetUIObjectByIndex<UITextMeshPro>(25);
		goDiscount = GetUIObjectByIndex<Transform>(26).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(27);
		imgDrawIcon = GetUIObjectByIndex<Image>(28);
		txtDrawNum = GetUIObjectByIndex<UITextMeshPro>(29);
		goFxW = GetUIObjectByIndex<Transform>(30).gameObject;
		PatLightTail = GetUIObjectByIndex<Transform>(31);
	}
}
