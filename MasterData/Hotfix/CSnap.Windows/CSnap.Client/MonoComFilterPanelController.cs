using UnityEngine;

namespace CSnap.Client;

public class MonoComFilterPanelController : UIMonoBase
{
	public UIButton btnBg;

	public Transform transFilterInfo;

	public UIList_New listFliterGroup;

	public UIButton btnFilterClear;

	public UITextMeshPro txtEnter;

	public UIButton btnFilterConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		transFilterInfo = GetUIObjectByIndex<Transform>(1);
		listFliterGroup = GetUIObjectByIndex<UIList_New>(2);
		btnFilterClear = GetUIObjectByIndex<UIButton>(6);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(7);
		btnFilterConfirm = GetUIObjectByIndex<UIButton>(8);
	}
}
