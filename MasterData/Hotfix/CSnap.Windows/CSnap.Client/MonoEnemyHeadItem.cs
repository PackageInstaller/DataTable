using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoEnemyHeadItem : UIMonoBase
{
	public UIButton btnClick;

	public Image imgSelelct;

	public Image imgBg;

	public Image imgHead;

	public Transform transGrey;

	public Transform transTag;

	public UITextMeshPro txtTag;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClick = GetUIObjectByIndex<UIButton>(0);
		imgSelelct = GetUIObjectByIndex<Image>(1);
		imgBg = GetUIObjectByIndex<Image>(2);
		imgHead = GetUIObjectByIndex<Image>(3);
		transGrey = GetUIObjectByIndex<Transform>(4);
		transTag = GetUIObjectByIndex<Transform>(5);
		txtTag = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
