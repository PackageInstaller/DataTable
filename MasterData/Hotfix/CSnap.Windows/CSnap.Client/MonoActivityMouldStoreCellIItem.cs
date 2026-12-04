using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldStoreCellIItem : UIMonoBase
{
	public GameObject goLock;

	public RawImage rawimgLockBg;

	public UITextMeshPro txtTimeLimit;

	public GameObject goNormal;

	public RawImage rawimgNormalBg;

	public UITextMeshPro txtExchangeProgress;

	public UIButton btnClaim;

	public Image imgClaim;

	public UITextMeshPro txtDiscontent;

	public GameObject goExchangeReceived;

	public Transform comItemExchange;

	public GameObject goCoin;

	public Transform comItemResourceCoin;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLock = GetUIObjectByIndex<Transform>(0).gameObject;
		rawimgLockBg = GetUIObjectByIndex<RawImage>(1);
		txtTimeLimit = GetUIObjectByIndex<UITextMeshPro>(2);
		goNormal = GetUIObjectByIndex<Transform>(3).gameObject;
		rawimgNormalBg = GetUIObjectByIndex<RawImage>(4);
		txtExchangeProgress = GetUIObjectByIndex<UITextMeshPro>(5);
		btnClaim = GetUIObjectByIndex<UIButton>(6);
		imgClaim = GetUIObjectByIndex<Image>(7);
		txtDiscontent = GetUIObjectByIndex<UITextMeshPro>(8);
		goExchangeReceived = GetUIObjectByIndex<Transform>(9).gameObject;
		comItemExchange = GetUIObjectByIndex<Transform>(10);
		goCoin = GetUIObjectByIndex<Transform>(28).gameObject;
		comItemResourceCoin = GetUIObjectByIndex<Transform>(29);
	}
}
