using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLobbyTreasureChestItem : UIMonoBase
{
	public GameObject goNormal;

	public Image imgNormalIcon;

	public GameObject goCost;

	public Image imgItemIcon;

	public UITextMeshPro txtItemNumber;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtTime;

	public GameObject goReceive;

	public Image imgReceiveIcon;

	public GameObject goEmpty;

	public GameObject goLock;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		imgNormalIcon = GetUIObjectByIndex<Image>(1);
		goCost = GetUIObjectByIndex<Transform>(2).gameObject;
		imgItemIcon = GetUIObjectByIndex<Image>(3);
		txtItemNumber = GetUIObjectByIndex<UITextMeshPro>(4);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(5);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(6);
		goReceive = GetUIObjectByIndex<Transform>(7).gameObject;
		imgReceiveIcon = GetUIObjectByIndex<Image>(8);
		goEmpty = GetUIObjectByIndex<Transform>(9).gameObject;
		goLock = GetUIObjectByIndex<Transform>(10).gameObject;
	}
}
