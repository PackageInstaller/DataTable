using UnityEngine;

namespace CSnap.Client;

public class MonoActivityValentineStorePanelController : UIMonoBase
{
	public UITextMeshPro txtRoleName;

	public Transform ActivityValentineStoreCell1;

	public Transform ActivityValentineStoreCell2;

	public Transform ActivityValentineStoreCell3;

	public Transform ActivityMouldComTitleItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(0);
		ActivityValentineStoreCell1 = GetUIObjectByIndex<Transform>(1);
		ActivityValentineStoreCell2 = GetUIObjectByIndex<Transform>(26);
		ActivityValentineStoreCell3 = GetUIObjectByIndex<Transform>(27);
		ActivityMouldComTitleItem = GetUIObjectByIndex<Transform>(28);
	}
}
