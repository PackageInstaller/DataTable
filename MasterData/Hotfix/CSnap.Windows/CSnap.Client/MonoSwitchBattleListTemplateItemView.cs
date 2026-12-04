using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSwitchBattleListTemplateItemView : UIMonoBase
{
	public Image imgAvatar;

	public GameObject goSwitchCD;

	public Image imgSwitchCD;

	public UITextMeshPro txtSwitchCD;

	public Image imgCircleFrm;

	public GameObject goCanUseBg;

	public Image imgSkillDebutIcon;

	public Image imgSkillDebutIconForbidden;

	public Slider sliderTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgAvatar = GetUIObjectByIndex<Image>(0);
		goSwitchCD = GetUIObjectByIndex<Transform>(1).gameObject;
		imgSwitchCD = GetUIObjectByIndex<Image>(2);
		txtSwitchCD = GetUIObjectByIndex<UITextMeshPro>(3);
		imgCircleFrm = GetUIObjectByIndex<Image>(4);
		goCanUseBg = GetUIObjectByIndex<Transform>(5).gameObject;
		imgSkillDebutIcon = GetUIObjectByIndex<Image>(6);
		imgSkillDebutIconForbidden = GetUIObjectByIndex<Image>(7);
		sliderTime = GetUIObjectByIndex<Slider>(8);
	}
}
