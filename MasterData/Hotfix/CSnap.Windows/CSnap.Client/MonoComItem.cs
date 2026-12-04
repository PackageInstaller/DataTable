using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComItem : UIMonoBase
{
	public Image imgItem;

	public GameObject goNum;

	public UITextMeshPro txtNumber;

	public GameObject goTrial;

	public GameObject goTag;

	public GameObject goExpire;

	public GameObject goExpireTag;

	public GameObject goUsingTag;

	public UITextMeshPro txtExpire;

	public Image imgNew;

	public GameObject goLock;

	public GameObject goItemName;

	public UITextMeshPro txtName;

	public GameObject goDarkMask;

	public GameObject goReceived;

	public GameObject goCanReceiveFx;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgItem = GetUIObjectByIndex<Image>(0);
		goNum = GetUIObjectByIndex<Transform>(1).gameObject;
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(2);
		goTrial = GetUIObjectByIndex<Transform>(3).gameObject;
		goTag = GetUIObjectByIndex<Transform>(4).gameObject;
		goExpire = GetUIObjectByIndex<Transform>(5).gameObject;
		goExpireTag = GetUIObjectByIndex<Transform>(6).gameObject;
		goUsingTag = GetUIObjectByIndex<Transform>(7).gameObject;
		txtExpire = GetUIObjectByIndex<UITextMeshPro>(8);
		imgNew = GetUIObjectByIndex<Image>(9);
		goLock = GetUIObjectByIndex<Transform>(10).gameObject;
		goItemName = GetUIObjectByIndex<Transform>(11).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(12);
		goDarkMask = GetUIObjectByIndex<Transform>(13).gameObject;
		goReceived = GetUIObjectByIndex<Transform>(14).gameObject;
		goCanReceiveFx = GetUIObjectByIndex<Transform>(15).gameObject;
	}
}
