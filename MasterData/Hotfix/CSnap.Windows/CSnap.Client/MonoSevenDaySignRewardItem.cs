using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSevenDaySignRewardItem : UIMonoBase
{
	public GameObject goNomal;

	public UITextMeshPro txtDay;

	public Image imgItemIcon;

	public GameObject goGrpNum;

	public UITextMeshPro txtItemNum;

	public GameObject goSP;

	public UITextMeshPro txtSPDay;

	public Image imgSPitemIcon;

	public UITextMeshPro txtSPitemNum;

	public GameObject goRecived;

	public GameObject goCanRecive;

	public GameObject goNext;

	public UIButton btnItemClick;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNomal = GetUIObjectByIndex<Transform>(0).gameObject;
		txtDay = GetUIObjectByIndex<UITextMeshPro>(1);
		imgItemIcon = GetUIObjectByIndex<Image>(2);
		goGrpNum = GetUIObjectByIndex<Transform>(3).gameObject;
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(4);
		goSP = GetUIObjectByIndex<Transform>(5).gameObject;
		txtSPDay = GetUIObjectByIndex<UITextMeshPro>(6);
		imgSPitemIcon = GetUIObjectByIndex<Image>(7);
		txtSPitemNum = GetUIObjectByIndex<UITextMeshPro>(8);
		goRecived = GetUIObjectByIndex<Transform>(9).gameObject;
		goCanRecive = GetUIObjectByIndex<Transform>(10).gameObject;
		goNext = GetUIObjectByIndex<Transform>(11).gameObject;
		btnItemClick = GetUIObjectByIndex<UIButton>(12);
	}
}
