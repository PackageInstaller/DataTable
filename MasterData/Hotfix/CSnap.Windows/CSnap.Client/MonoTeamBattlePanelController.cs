using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoTeamBattlePanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UIButton btnHint;

	public UITextMeshPro txtTime;

	public UIList_New listTabTitle;

	public UIScrollView scrollTeamList;

	public UIScrollView scrollRecruitList;

	public GameObject goBtn;

	public UIButton btnGrade;

	public UITextMeshPro txtEnter;

	public UIButton btnRecruit;

	public UIButton btnDisableRecruit;

	public UITextMeshPro txtDisableRecruit;

	public UIButton btnStopRecruit;

	public UITextMeshPro txtStopRecruit;

	public GameObject goEmpty;

	public UITextMeshPro txtEmpty;

	public Slider sliderAccum;

	public GameObject goIntegral;

	public UITextMeshPro txtIntegral;

	public UIList_New listAwardList;

	public UITextMeshPro txtWeeklyRemainTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		btnHint = GetUIObjectByIndex<UIButton>(1);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(2);
		listTabTitle = GetUIObjectByIndex<UIList_New>(3);
		scrollTeamList = GetUIObjectByIndex<UIScrollView>(4);
		scrollRecruitList = GetUIObjectByIndex<UIScrollView>(5);
		goBtn = GetUIObjectByIndex<Transform>(6).gameObject;
		btnGrade = GetUIObjectByIndex<UIButton>(7);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(8);
		btnRecruit = GetUIObjectByIndex<UIButton>(9);
		btnDisableRecruit = GetUIObjectByIndex<UIButton>(10);
		txtDisableRecruit = GetUIObjectByIndex<UITextMeshPro>(11);
		btnStopRecruit = GetUIObjectByIndex<UIButton>(12);
		txtStopRecruit = GetUIObjectByIndex<UITextMeshPro>(13);
		goEmpty = GetUIObjectByIndex<Transform>(14).gameObject;
		txtEmpty = GetUIObjectByIndex<UITextMeshPro>(15);
		sliderAccum = GetUIObjectByIndex<Slider>(16);
		goIntegral = GetUIObjectByIndex<Transform>(17).gameObject;
		txtIntegral = GetUIObjectByIndex<UITextMeshPro>(18);
		listAwardList = GetUIObjectByIndex<UIList_New>(19);
		txtWeeklyRemainTime = GetUIObjectByIndex<UITextMeshPro>(44);
	}
}
