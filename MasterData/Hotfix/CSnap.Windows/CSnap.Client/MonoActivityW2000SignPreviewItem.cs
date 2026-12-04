using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityW2000SignPreviewItem : UIMonoBase
{
	public UITextMeshPro txtDay;

	public Image imgItemIcon;

	public GameObject goGrpNum;

	public UITextMeshPro txtItemNum;

	public GameObject goRecived;

	public GameObject goCanRecive;

	public UIButton btnItemClick;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDay = GetUIObjectByIndex<UITextMeshPro>(0);
		imgItemIcon = GetUIObjectByIndex<Image>(1);
		goGrpNum = GetUIObjectByIndex<Transform>(2).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(3);
		goRecived = GetUIObjectByIndex<Transform>(4).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(5).gameObject;
		btnItemClick = GetUIObjectByIndex<UIButton>(6);
	}
}
