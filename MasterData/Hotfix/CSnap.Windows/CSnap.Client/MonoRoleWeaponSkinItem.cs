using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleWeaponSkinItem : UIMonoBase
{
	public Transform isOnRoot;

	public Transform normalRoot;

	public RawImage rawImgSkinBg;

	public RawImage rawImgSkinCard;

	public Image imgSkinQualityLight;

	public Transform contentLock;

	public GameObject goImgLock;

	public GameObject goItemNum;

	public UITextMeshPro txtItemNum;

	public GameObject goTrailCardInfo;

	public UITextMeshPro txtExpiredTime;

	public GameObject goTrialCard;

	public Image imgDeadline;

	public Image imgSkinOn;

	public GameObject goWeaponSkin;

	public override void RegisterUI()
	{
		base.RegisterUI();
		isOnRoot = GetUIObjectByIndex<Transform>(0);
		normalRoot = GetUIObjectByIndex<Transform>(1);
		rawImgSkinBg = GetUIObjectByIndex<RawImage>(2);
		rawImgSkinCard = GetUIObjectByIndex<RawImage>(3);
		imgSkinQualityLight = GetUIObjectByIndex<Image>(4);
		contentLock = GetUIObjectByIndex<Transform>(5);
		goImgLock = GetUIObjectByIndex<Transform>(6).gameObject;
		goItemNum = GetUIObjectByIndex<Transform>(7).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(8);
		goTrailCardInfo = GetUIObjectByIndex<Transform>(9).gameObject;
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(10);
		goTrialCard = GetUIObjectByIndex<Transform>(11).gameObject;
		imgDeadline = GetUIObjectByIndex<Image>(12);
		imgSkinOn = GetUIObjectByIndex<Image>(13);
		goWeaponSkin = GetUIObjectByIndex<Transform>(14).gameObject;
	}
}
