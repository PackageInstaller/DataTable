using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBackpackPanelController : UIMonoBase
{
	public Transform contentCardGroup;

	public Transform contentWarehouse;

	public Transform contentLayout1;

	public Transform contentLayout2;

	public DragGrid draggridDiscardBg;

	public Button btnClose;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentCardGroup = GetUIObjectByIndex<Transform>(0);
		contentWarehouse = GetUIObjectByIndex<Transform>(1);
		contentLayout1 = GetUIObjectByIndex<Transform>(2);
		contentLayout2 = GetUIObjectByIndex<Transform>(3);
		draggridDiscardBg = GetUIObjectByIndex<DragGrid>(4);
		btnClose = GetUIObjectByIndex<Button>(5);
	}
}
