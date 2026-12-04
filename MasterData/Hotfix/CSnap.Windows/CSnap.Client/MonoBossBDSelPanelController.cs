using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBossBDSelPanelController : UIMonoBase
{
	public Transform grpTxt;

	public UIList_New listMainInfo;

	public UIButton btnRefresh;

	public Image imgIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		grpTxt = GetUIObjectByIndex<Transform>(0);
		listMainInfo = GetUIObjectByIndex<UIList_New>(1);
		btnRefresh = GetUIObjectByIndex<UIButton>(8);
		imgIcon = GetUIObjectByIndex<Image>(9);
	}
}
