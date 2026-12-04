using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivityCardCollectWindowController : UIMonoBase
{
	public Transform transBg;

	public GameObject goBottom;

	public GameObject goScrollDeco;

	public Image imgDecoBg;

	public UIButton btnTab01;

	public UIButton btnTab02;

	public UIButton btnTab03;

	public UIButton btnSimpleclose;

	public Transform transContent;

	public UIButton btnGiveRecord;

	public GameObject goRecordRedDot;

	public UIButton btnMasterCard;

	public GameObject goMasterCard;

	public UITextMeshPro txtNum;

	public ComTitleBar ComTitleBar;

	public UIButton btnChannel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transBg = GetUIObjectByIndex<Transform>(0);
		goBottom = GetUIObjectByIndex<Transform>(1).gameObject;
		goScrollDeco = GetUIObjectByIndex<Transform>(2).gameObject;
		imgDecoBg = GetUIObjectByIndex<Image>(3);
		btnTab01 = GetUIObjectByIndex<UIButton>(4);
		btnTab02 = GetUIObjectByIndex<UIButton>(8);
		btnTab03 = GetUIObjectByIndex<UIButton>(9);
		btnSimpleclose = GetUIObjectByIndex<UIButton>(10);
		transContent = GetUIObjectByIndex<Transform>(11);
		btnGiveRecord = GetUIObjectByIndex<UIButton>(12);
		goRecordRedDot = GetUIObjectByIndex<Transform>(13).gameObject;
		btnMasterCard = GetUIObjectByIndex<UIButton>(14);
		goMasterCard = GetUIObjectByIndex<Transform>(15).gameObject;
		txtNum = GetUIObjectByIndex<UITextMeshPro>(16);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(17);
		btnChannel = GetUIObjectByIndex<UIButton>(28);
	}
}
