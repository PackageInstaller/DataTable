using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComHeroHeadFrameItem : UIMonoBase
{
	public UIButton btnHead;

	public Image imgHead;

	public Transform transGrey;

	public Image imgHeadFrame;

	public Transform transLv;

	public UITextMeshPro txtLvNum;

	public Image imgSelected;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnHead = GetUIObjectByIndex<UIButton>(0);
		imgHead = GetUIObjectByIndex<Image>(1);
		transGrey = GetUIObjectByIndex<Transform>(2);
		imgHeadFrame = GetUIObjectByIndex<Image>(3);
		transLv = GetUIObjectByIndex<Transform>(4);
		txtLvNum = GetUIObjectByIndex<UITextMeshPro>(5);
		imgSelected = GetUIObjectByIndex<Image>(6);
	}
}
