using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSignInLogicItem : UIMonoBase
{
	public Image imgShowIcon;

	public UITextMeshPro txtShowName;

	public UIScrollView scrollItem;

	public Transform transSignInPreviewModelItem;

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
		imgShowIcon = GetUIObjectByIndex<Image>(0);
		txtShowName = GetUIObjectByIndex<UITextMeshPro>(1);
		scrollItem = GetUIObjectByIndex<UIScrollView>(2);
		transSignInPreviewModelItem = GetUIObjectByIndex<Transform>(3);
		txtDay = GetUIObjectByIndex<UITextMeshPro>(4);
		imgItemIcon = GetUIObjectByIndex<Image>(5);
		goGrpNum = GetUIObjectByIndex<Transform>(6).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(7);
		goRecived = GetUIObjectByIndex<Transform>(8).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(9).gameObject;
		btnItemClick = GetUIObjectByIndex<UIButton>(10);
	}
}
