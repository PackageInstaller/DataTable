using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemDetailsSourceItemCell : UIMonoBase
{
	public UITextMeshPro txtSourceDesc;

	public GameObject goGoto;

	public Image imgIcon;

	public UIButton btnClick;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtSourceDesc = GetUIObjectByIndex<UITextMeshPro>(0);
		goGoto = GetUIObjectByIndex<Transform>(1).gameObject;
		imgIcon = GetUIObjectByIndex<Image>(2);
		btnClick = GetUIObjectByIndex<UIButton>(3);
	}
}
