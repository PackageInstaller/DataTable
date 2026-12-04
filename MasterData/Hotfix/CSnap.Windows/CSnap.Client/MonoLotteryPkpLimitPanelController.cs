using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoLotteryPkpLimitPanelController : UIMonoBase
{
	public TextMeshProUGUI txtTitleHint;

	public TextMeshProUGUI txtSubject02;

	public TextMeshProUGUI txtSubject01;

	public GameObject goComItem;

	public UIButton btnConfirm;

	public UIButton btnDraw;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitleHint = GetUIObjectByIndex<TextMeshProUGUI>(0);
		txtSubject02 = GetUIObjectByIndex<TextMeshProUGUI>(1);
		txtSubject01 = GetUIObjectByIndex<TextMeshProUGUI>(2);
		goComItem = GetUIObjectByIndex<Transform>(3).gameObject;
		btnConfirm = GetUIObjectByIndex<UIButton>(21);
		btnDraw = GetUIObjectByIndex<UIButton>(26);
	}
}
