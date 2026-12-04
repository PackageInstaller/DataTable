using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNewBackpackHudPanelController : UIMonoBase
{
	public UIButton btnBackpack;

	public Transform Root;

	public UITextMeshPro txtNum;

	public Transform contentEmpty;

	public Transform content;

	public GameObject goSkillMask;

	public Image imgSkillIcon;

	public UIList_New listBdProgress;

	public Slider sliderExp;

	public UIList_New listBdIcon;

	public UIButton btnSpTrigger;

	public UITextMeshPro txtSpNum;

	public GameObject goBdCdTip;

	public UITextMeshPro txtSelectBdName;

	public UITextMeshPro txtCd;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBackpack = GetUIObjectByIndex<UIButton>(0);
		Root = GetUIObjectByIndex<Transform>(1);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(2);
		contentEmpty = GetUIObjectByIndex<Transform>(3);
		content = GetUIObjectByIndex<Transform>(4);
		goSkillMask = GetUIObjectByIndex<Transform>(5).gameObject;
		imgSkillIcon = GetUIObjectByIndex<Image>(6);
		listBdProgress = GetUIObjectByIndex<UIList_New>(7);
		sliderExp = GetUIObjectByIndex<Slider>(10);
		listBdIcon = GetUIObjectByIndex<UIList_New>(11);
		btnSpTrigger = GetUIObjectByIndex<UIButton>(14);
		txtSpNum = GetUIObjectByIndex<UITextMeshPro>(15);
		goBdCdTip = GetUIObjectByIndex<Transform>(16).gameObject;
		txtSelectBdName = GetUIObjectByIndex<UITextMeshPro>(17);
		txtCd = GetUIObjectByIndex<UITextMeshPro>(18);
	}
}
