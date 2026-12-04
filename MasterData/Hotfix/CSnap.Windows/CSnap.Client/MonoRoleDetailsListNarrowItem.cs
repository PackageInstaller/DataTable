using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsListNarrowItem : UIMonoBase
{
	public RawImage rawImgRole;

	public Transform transTag;

	public Image imgIcon;

	public Transform transTroop;

	public Transform transLock;

	public Image imgSelectFrame;

	public Transform transReddot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgRole = GetUIObjectByIndex<RawImage>(0);
		transTag = GetUIObjectByIndex<Transform>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		transTroop = GetUIObjectByIndex<Transform>(3);
		transLock = GetUIObjectByIndex<Transform>(4);
		imgSelectFrame = GetUIObjectByIndex<Image>(5);
		transReddot = GetUIObjectByIndex<Transform>(6);
	}
}
