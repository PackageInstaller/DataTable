using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResurrectedTimeLeftItemView : UIMonoBase
{
	public Transform Root;

	public UITextMeshPro txtResurrected;

	public Transform grpBtn;

	public UIButton btnResurrect;

	public Transform bgNormal;

	public Transform bgGrey;

	public Image imgCurrency;

	public UITextMeshPro txtCurrency;

	public UITextMeshPro txtEnterName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		txtResurrected = GetUIObjectByIndex<UITextMeshPro>(1);
		grpBtn = GetUIObjectByIndex<Transform>(2);
		btnResurrect = GetUIObjectByIndex<UIButton>(3);
		bgNormal = GetUIObjectByIndex<Transform>(4);
		bgGrey = GetUIObjectByIndex<Transform>(5);
		imgCurrency = GetUIObjectByIndex<Image>(6);
		txtCurrency = GetUIObjectByIndex<UITextMeshPro>(7);
		txtEnterName = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}
