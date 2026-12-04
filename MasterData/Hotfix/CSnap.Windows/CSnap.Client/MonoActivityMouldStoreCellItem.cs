using UnityEngine;

namespace CSnap.Client;

public class MonoActivityMouldStoreCellItem : UIMonoBase
{
	public GameObject goLock;

	public UITextMeshPro txtTimeLimit;

	public GameObject goNormal;

	public UITextMeshPro txtExchangeProgress;

	public UIButton btnClaim;

	public UITextMeshPro txtDiscontent;

	public GameObject goExchangeReceived;

	public Transform comItemExchange;

	public GameObject goCoin;

	public Transform comItemResourceCoin;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLock = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTimeLimit = GetUIObjectByIndex<UITextMeshPro>(1);
		goNormal = GetUIObjectByIndex<Transform>(2).gameObject;
		txtExchangeProgress = GetUIObjectByIndex<UITextMeshPro>(3);
		btnClaim = GetUIObjectByIndex<UIButton>(4);
		txtDiscontent = GetUIObjectByIndex<UITextMeshPro>(5);
		goExchangeReceived = GetUIObjectByIndex<Transform>(6).gameObject;
		comItemExchange = GetUIObjectByIndex<Transform>(7);
		goCoin = GetUIObjectByIndex<Transform>(24).gameObject;
		comItemResourceCoin = GetUIObjectByIndex<Transform>(25);
	}
}
