using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSignInRewardModelItem : UIMonoBase
{
	public GameObject goNomal;

	public Transform rawimageNormalBg;

	public UITextMeshPro txtDay;

	public Image imgItemIcon;

	public GameObject goGrpNum;

	public UITextMeshPro txtItemNum;

	public GameObject goSP;

	public RawImage rawimgSPBg;

	public UITextMeshPro txtSPDay;

	public Image imgSPitemIcon;

	public UITextMeshPro txtSPitemNum;

	public GameObject goRecived;

	public GameObject goCanRecive;

	public GameObject goNext;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNomal = GetUIObjectByIndex<Transform>(0).gameObject;
		rawimageNormalBg = GetUIObjectByIndex<Transform>(1);
		txtDay = GetUIObjectByIndex<UITextMeshPro>(2);
		imgItemIcon = GetUIObjectByIndex<Image>(3);
		goGrpNum = GetUIObjectByIndex<Transform>(4).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(5);
		goSP = GetUIObjectByIndex<Transform>(6).gameObject;
		rawimgSPBg = GetUIObjectByIndex<RawImage>(7);
		txtSPDay = GetUIObjectByIndex<UITextMeshPro>(8);
		imgSPitemIcon = GetUIObjectByIndex<Image>(9);
		txtSPitemNum = GetUIObjectByIndex<UITextMeshPro>(10);
		goRecived = GetUIObjectByIndex<Transform>(11).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(12).gameObject;
		goNext = GetUIObjectByIndex<Transform>(13).gameObject;
	}
}
