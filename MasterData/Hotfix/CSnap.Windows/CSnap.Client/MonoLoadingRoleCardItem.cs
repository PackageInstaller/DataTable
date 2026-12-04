using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLoadingRoleCardItem : UIMonoBase
{
	public RawImage rawimgCardBg;

	public Transform transEffect;

	public RawImage rawimgRole;

	public Transform SkinLabelRect;

	public UITextMeshPro txtRoleName;

	public UITextMeshPro txtSkinName;

	public Image imgRank;

	public UITextMeshPro txtPlayerName;

	public Transform transFrame;

	public Transform ComUserLoadingBroderItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgCardBg = GetUIObjectByIndex<RawImage>(0);
		transEffect = GetUIObjectByIndex<Transform>(1);
		rawimgRole = GetUIObjectByIndex<RawImage>(2);
		SkinLabelRect = GetUIObjectByIndex<Transform>(3);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(4);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(5);
		imgRank = GetUIObjectByIndex<Image>(6);
		txtPlayerName = GetUIObjectByIndex<UITextMeshPro>(7);
		transFrame = GetUIObjectByIndex<Transform>(8);
		ComUserLoadingBroderItem = GetUIObjectByIndex<Transform>(9);
	}
}
