using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleSkinItem : UIMonoBase
{
	public Transform isOnRoot;

	public Transform normalRoot;

	public RawImage rawImgSkinBg;

	public RawImage rawImgSkinCard;

	public GameObject goTrialCardInfo;

	public UITextMeshPro txtExpiredTime;

	public GameObject goTrialCard;

	public Image imgSkinQualityLine;

	public Image imgSkinOn;

	public Transform contentLock;

	public GameObject goRedDot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		isOnRoot = GetUIObjectByIndex<Transform>(0);
		normalRoot = GetUIObjectByIndex<Transform>(1);
		rawImgSkinBg = GetUIObjectByIndex<RawImage>(2);
		rawImgSkinCard = GetUIObjectByIndex<RawImage>(3);
		goTrialCardInfo = GetUIObjectByIndex<Transform>(4).gameObject;
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(5);
		goTrialCard = GetUIObjectByIndex<Transform>(6).gameObject;
		imgSkinQualityLine = GetUIObjectByIndex<Image>(7);
		imgSkinOn = GetUIObjectByIndex<Image>(8);
		contentLock = GetUIObjectByIndex<Transform>(9);
		goRedDot = GetUIObjectByIndex<Transform>(10).gameObject;
	}
}
