using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLaunchActivitySignRewardItem : UIMonoBase
{
	public GameObject goCanRecive;

	public GameObject goNomal;

	public GameObject goSpecial;

	public Image imgSPitemIcon;

	public GameObject goGrpNum;

	public UITextMeshPro txtSPitemNum;

	public GameObject goCanRecive2;

	public Image imgAdorn;

	public UITextMeshPro txtDay;

	public Image imgItemIcon;

	public UITextMeshPro txtItemNum;

	public GameObject goRecived;

	public GameObject goNext;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goCanRecive = GetUIObjectByIndex<Transform>(0).gameObject;
		goNomal = GetUIObjectByIndex<Transform>(1).gameObject;
		goSpecial = GetUIObjectByIndex<Transform>(2).gameObject;
		imgSPitemIcon = GetUIObjectByIndex<Image>(3);
		goGrpNum = GetUIObjectByIndex<Transform>(4).gameObject;
		txtSPitemNum = GetUIObjectByIndex<UITextMeshPro>(5);
		goCanRecive2 = GetUIObjectByIndex<Transform>(6).gameObject;
		imgAdorn = GetUIObjectByIndex<Image>(7);
		txtDay = GetUIObjectByIndex<UITextMeshPro>(8);
		imgItemIcon = GetUIObjectByIndex<Image>(9);
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(10);
		goRecived = GetUIObjectByIndex<Transform>(11).gameObject;
		goNext = GetUIObjectByIndex<Transform>(12).gameObject;
	}
}
