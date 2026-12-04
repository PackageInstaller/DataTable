using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSevenDaySignPreviewItem : UIMonoBase
{
	public UITextMeshPro txtDay;

	public UIList_New listDayNum;

	public Image imgItemIcon;

	public Image imgSkinTag;

	public GameObject goGrpNum;

	public UITextMeshPro txtItemNum;

	public GameObject goRecived;

	public GameObject goCanRecive;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDay = GetUIObjectByIndex<UITextMeshPro>(0);
		listDayNum = GetUIObjectByIndex<UIList_New>(1);
		imgItemIcon = GetUIObjectByIndex<Image>(3);
		imgSkinTag = GetUIObjectByIndex<Image>(4);
		goGrpNum = GetUIObjectByIndex<Transform>(5).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(6);
		goRecived = GetUIObjectByIndex<Transform>(7).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(8).gameObject;
	}
}
