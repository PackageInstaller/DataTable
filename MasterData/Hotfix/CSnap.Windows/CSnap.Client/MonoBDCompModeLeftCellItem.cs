using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDCompModeLeftCellItem : UIMonoBase
{
	public Image imgQualityBg;

	public Image imgIcon;

	public UITextMeshPro txtTitle;

	public GameObject goLock;

	public GameObject goSelect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgQualityBg = GetUIObjectByIndex<Image>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		goLock = GetUIObjectByIndex<Transform>(3).gameObject;
		goSelect = GetUIObjectByIndex<Transform>(4).gameObject;
	}
}
