using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleSkinRewardItem : UIMonoBase
{
	public GameObject goIsOnRoot;

	public GameObject goNormalRoot;

	public RawImage rawImgSkinBg;

	public RawImage rawImgSkinCard;

	public Transform contentLock;

	public GameObject goName;

	public Image imgSkinNameBg;

	public UITextMeshPro txtSkinName;

	public UITextMeshPro txtRoleName;

	public Image imgSkinQualityLine;

	public Image imgSkinOn;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goIsOnRoot = GetUIObjectByIndex<Transform>(0).gameObject;
		goNormalRoot = GetUIObjectByIndex<Transform>(1).gameObject;
		rawImgSkinBg = GetUIObjectByIndex<RawImage>(2);
		rawImgSkinCard = GetUIObjectByIndex<RawImage>(3);
		contentLock = GetUIObjectByIndex<Transform>(4);
		goName = GetUIObjectByIndex<Transform>(5).gameObject;
		imgSkinNameBg = GetUIObjectByIndex<Image>(6);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(7);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(8);
		imgSkinQualityLine = GetUIObjectByIndex<Image>(9);
		imgSkinOn = GetUIObjectByIndex<Image>(10);
	}
}
