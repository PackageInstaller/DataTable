using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUserBuffItem : UIMonoBase
{
	public UIButton btnShow;

	public Image imgIcon;

	public Transform transUIPopMaskBlocker;

	public UIList_New listBuffList;

	public UITextMeshPro txtHint;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnShow = GetUIObjectByIndex<UIButton>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		transUIPopMaskBlocker = GetUIObjectByIndex<Transform>(2);
		listBuffList = GetUIObjectByIndex<UIList_New>(3);
		txtHint = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
