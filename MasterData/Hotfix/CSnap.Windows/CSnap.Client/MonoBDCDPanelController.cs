using UnityEngine;

namespace CSnap.Client;

public class MonoBDCDPanelController : UIMonoBase
{
	public UIList_New listBd;

	public Transform transTips;

	public UITextMeshPro txtTips;

	public UITextMeshPro txtCd;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listBd = GetUIObjectByIndex<UIList_New>(0);
		transTips = GetUIObjectByIndex<Transform>(1);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(2);
		txtCd = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
