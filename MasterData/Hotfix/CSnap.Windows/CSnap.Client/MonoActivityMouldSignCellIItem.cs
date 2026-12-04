using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldSignCellIItem : UIMonoBase
{
	public RawImage rawimgNormalBg;

	public RawImage rawimgSpBg;

	public Image imgItemBg;

	public Image imgItemIcon;

	public Image imgSkinIcon;

	public GameObject goGrpNum;

	public UITextMeshPro txtItemNum;

	public UITextMeshPro txtDay;

	public GameObject goRecived;

	public GameObject goCanRecive;

	public GameObject goNext;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgNormalBg = GetUIObjectByIndex<RawImage>(0);
		rawimgSpBg = GetUIObjectByIndex<RawImage>(1);
		imgItemBg = GetUIObjectByIndex<Image>(2);
		imgItemIcon = GetUIObjectByIndex<Image>(3);
		imgSkinIcon = GetUIObjectByIndex<Image>(4);
		goGrpNum = GetUIObjectByIndex<Transform>(5).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(6);
		txtDay = GetUIObjectByIndex<UITextMeshPro>(7);
		goRecived = GetUIObjectByIndex<Transform>(8).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(9).gameObject;
		goNext = GetUIObjectByIndex<Transform>(10).gameObject;
	}
}
