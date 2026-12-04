using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSignInPreviewModelItem : UIMonoBase
{
	public Transform rawimageBg;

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
		rawimageBg = GetUIObjectByIndex<Transform>(0);
		txtDay = GetUIObjectByIndex<UITextMeshPro>(1);
		imgItemIcon = GetUIObjectByIndex<Image>(2);
		goGrpNum = GetUIObjectByIndex<Transform>(3).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(4);
		goRecived = GetUIObjectByIndex<Transform>(5).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(6).gameObject;
		btnItemClick = GetUIObjectByIndex<UIButton>(7);
	}
}
