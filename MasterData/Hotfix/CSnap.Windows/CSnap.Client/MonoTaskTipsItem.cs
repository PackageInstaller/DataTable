using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTaskTipsItem : UIMonoBase
{
	public Animation aniTaskTips;

	public GameObject goTaskTipMain;

	public UIButton btnMainBtn;

	public UITextMeshPro txtTaskDescription;

	public UIButton btnDrop;

	public GameObject goComplete;

	public GameObject goTask;

	public UITextMeshPro txtTaskNum;

	public GameObject goTaskShow;

	public Image imgBlur;

	public UIButton btnItem1;

	public TextMeshProUGUI txtDescription1;

	public Image imgItemBgLeftComplete1;

	public UIButton btnItem2;

	public TextMeshProUGUI txtDescription2;

	public Image imgItemBgLeftComplete2;

	public UIButton btnItem3;

	public TextMeshProUGUI txtDescription3;

	public Image imgItemBgLeftComplete3;

	public Transform transRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		aniTaskTips = GetUIObjectByIndex<Animation>(0);
		goTaskTipMain = GetUIObjectByIndex<Transform>(1).gameObject;
		btnMainBtn = GetUIObjectByIndex<UIButton>(2);
		txtTaskDescription = GetUIObjectByIndex<UITextMeshPro>(3);
		btnDrop = GetUIObjectByIndex<UIButton>(4);
		goComplete = GetUIObjectByIndex<Transform>(5).gameObject;
		goTask = GetUIObjectByIndex<Transform>(6).gameObject;
		txtTaskNum = GetUIObjectByIndex<UITextMeshPro>(7);
		goTaskShow = GetUIObjectByIndex<Transform>(8).gameObject;
		imgBlur = GetUIObjectByIndex<Image>(9);
		btnItem1 = GetUIObjectByIndex<UIButton>(10);
		txtDescription1 = GetUIObjectByIndex<TextMeshProUGUI>(11);
		imgItemBgLeftComplete1 = GetUIObjectByIndex<Image>(12);
		btnItem2 = GetUIObjectByIndex<UIButton>(13);
		txtDescription2 = GetUIObjectByIndex<TextMeshProUGUI>(14);
		imgItemBgLeftComplete2 = GetUIObjectByIndex<Image>(15);
		btnItem3 = GetUIObjectByIndex<UIButton>(16);
		txtDescription3 = GetUIObjectByIndex<TextMeshProUGUI>(17);
		imgItemBgLeftComplete3 = GetUIObjectByIndex<Image>(18);
		transRedDot = GetUIObjectByIndex<Transform>(19);
	}
}
