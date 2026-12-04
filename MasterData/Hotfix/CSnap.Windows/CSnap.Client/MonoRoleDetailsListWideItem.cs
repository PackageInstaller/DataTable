using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsListWideItem : UIMonoBase
{
	public RawImage rawImgRole;

	public GameObject goTroop;

	public GameObject goUserShow;

	public GameObject goLv;

	public UITextMeshPro txtLv;

	public Image imgFrame;

	public Transform transTag;

	public Image imgIcon;

	public GameObject goLock;

	public Image imgLockBg;

	public Transform transReddot;

	public GameObject goNew;

	public GameObject goComFrmRedDotItem;

	public GameObject goTrialCard;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgRole = GetUIObjectByIndex<RawImage>(0);
		goTroop = GetUIObjectByIndex<Transform>(1).gameObject;
		goUserShow = GetUIObjectByIndex<Transform>(2).gameObject;
		goLv = GetUIObjectByIndex<Transform>(3).gameObject;
		txtLv = GetUIObjectByIndex<UITextMeshPro>(4);
		imgFrame = GetUIObjectByIndex<Image>(5);
		transTag = GetUIObjectByIndex<Transform>(6);
		imgIcon = GetUIObjectByIndex<Image>(7);
		goLock = GetUIObjectByIndex<Transform>(8).gameObject;
		imgLockBg = GetUIObjectByIndex<Image>(9);
		transReddot = GetUIObjectByIndex<Transform>(10);
		goNew = GetUIObjectByIndex<Transform>(11).gameObject;
		goComFrmRedDotItem = GetUIObjectByIndex<Transform>(12).gameObject;
		goTrialCard = GetUIObjectByIndex<Transform>(13).gameObject;
	}
}
