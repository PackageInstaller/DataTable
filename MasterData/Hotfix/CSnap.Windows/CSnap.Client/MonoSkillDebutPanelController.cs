using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSkillDebutPanelController : UIMonoBase
{
	public UISelectable selectableContent;

	public GameObject goSkillLight;

	public Animation animationSkilllight;

	public Image imgIcon;

	public Image imgForbiden;

	public Image imgTime;

	public Image imgRemainTime;

	public UITextMeshPro txtTime;

	public Image imgNum;

	public Image imgFillMax;

	public UITextMeshPro txtNum;

	public Animation animationFxBtnLight;

	public Animation animationFxBtnCD;

	public override void RegisterUI()
	{
		base.RegisterUI();
		selectableContent = GetUIObjectByIndex<UISelectable>(0);
		goSkillLight = GetUIObjectByIndex<Transform>(1).gameObject;
		animationSkilllight = GetUIObjectByIndex<Animation>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		imgForbiden = GetUIObjectByIndex<Image>(4);
		imgTime = GetUIObjectByIndex<Image>(5);
		imgRemainTime = GetUIObjectByIndex<Image>(6);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(7);
		imgNum = GetUIObjectByIndex<Image>(8);
		imgFillMax = GetUIObjectByIndex<Image>(9);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(10);
		animationFxBtnLight = GetUIObjectByIndex<Animation>(11);
		animationFxBtnCD = GetUIObjectByIndex<Animation>(12);
	}
}
