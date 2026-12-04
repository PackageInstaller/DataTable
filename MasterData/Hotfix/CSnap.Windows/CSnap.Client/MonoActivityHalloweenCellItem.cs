using UnityEngine;

namespace CSnap.Client;

public class MonoActivityHalloweenCellItem : UIMonoBase
{
	public GameObject goTask;

	public GameObject goComplete;

	public GameObject goDoing;

	public GameObject goReceive;

	public UITextMeshPro txtTitle;

	public UIScrollView scrollItem;

	public GameObject goDoingState;

	public UITextMeshPro txtProgress;

	public GameObject goGoto;

	public UITextMeshPro txtGotoProgress;

	public UIButton btnGoto;

	public UIButton btnReceive;

	public GameObject goReceived;

	public GameObject goExchange;

	public GameObject goExchangeReceived;

	public GameObject goNormal;

	public Transform comItemResourceCoin;

	public GameObject goAvailable;

	public UITextMeshPro txtExchangeProgress;

	public UITextMeshPro txtDiscontent;

	public UIButton btnClaim;

	public UITextMeshPro txtEnter;

	public GameObject goTimeLimit;

	public UITextMeshPro txtTimeLimit;

	public Transform comItemExchange;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goTask = GetUIObjectByIndex<Transform>(0).gameObject;
		goComplete = GetUIObjectByIndex<Transform>(1).gameObject;
		goDoing = GetUIObjectByIndex<Transform>(2).gameObject;
		goReceive = GetUIObjectByIndex<Transform>(3).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollItem = GetUIObjectByIndex<UIScrollView>(5);
		goDoingState = GetUIObjectByIndex<Transform>(6).gameObject;
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(7);
		goGoto = GetUIObjectByIndex<Transform>(8).gameObject;
		txtGotoProgress = GetUIObjectByIndex<UITextMeshPro>(9);
		btnGoto = GetUIObjectByIndex<UIButton>(10);
		btnReceive = GetUIObjectByIndex<UIButton>(11);
		goReceived = GetUIObjectByIndex<Transform>(12).gameObject;
		goExchange = GetUIObjectByIndex<Transform>(13).gameObject;
		goExchangeReceived = GetUIObjectByIndex<Transform>(14).gameObject;
		goNormal = GetUIObjectByIndex<Transform>(15).gameObject;
		comItemResourceCoin = GetUIObjectByIndex<Transform>(16);
		goAvailable = GetUIObjectByIndex<Transform>(30).gameObject;
		txtExchangeProgress = GetUIObjectByIndex<UITextMeshPro>(31);
		txtDiscontent = GetUIObjectByIndex<UITextMeshPro>(32);
		btnClaim = GetUIObjectByIndex<UIButton>(33);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(34);
		goTimeLimit = GetUIObjectByIndex<Transform>(35).gameObject;
		txtTimeLimit = GetUIObjectByIndex<UITextMeshPro>(36);
		comItemExchange = GetUIObjectByIndex<Transform>(37);
	}
}
