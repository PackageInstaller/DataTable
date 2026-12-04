using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoReloadAmmoPanelController : UIMonoBase
{
	public Animation animationCD;

	public UISelectable selectableContent;

	public Transform btnButton;

	public Image imgIcon;

	public Image imgTime;

	public UITextMeshPro txtTime;

	public Animation animationUiFxBtnLight;

	public Image imgForbiden;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animationCD = GetUIObjectByIndex<Animation>(0);
		selectableContent = GetUIObjectByIndex<UISelectable>(1);
		btnButton = GetUIObjectByIndex<Transform>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		imgTime = GetUIObjectByIndex<Image>(4);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(5);
		animationUiFxBtnLight = GetUIObjectByIndex<Animation>(6);
		imgForbiden = GetUIObjectByIndex<Image>(7);
	}
}
