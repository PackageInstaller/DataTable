using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldSignPreviewCellIItem : UIMonoBase
{
	public RawImage rawimgSpBg;

	public Image imgItemBg;

	public Image imgItemIcon;

	public Image imgSkinIcon;

	public GameObject goGrpNum;

	public UITextMeshPro txtItemNum;

	public UITextMeshPro txtDay;

	public GameObject goRecived;

	public GameObject goCanRecive;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgSpBg = GetUIObjectByIndex<RawImage>(0);
		imgItemBg = GetUIObjectByIndex<Image>(1);
		imgItemIcon = GetUIObjectByIndex<Image>(2);
		imgSkinIcon = GetUIObjectByIndex<Image>(3);
		goGrpNum = GetUIObjectByIndex<Transform>(4).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(5);
		txtDay = GetUIObjectByIndex<UITextMeshPro>(6);
		goRecived = GetUIObjectByIndex<Transform>(7).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(8).gameObject;
	}
}
