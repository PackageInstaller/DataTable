using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattlePlayerHudPanelController : UIMonoBase
{
	public Image imgBgL;

	public Image imgBgR;

	public Image imgLineL;

	public Image imgLineR;

	public GameObject goRedBg;

	public Transform transRedAni;

	public Image imgAdorn01;

	public Image imgAdorn02;

	public Transform transHeal;

	public Transform transShieldBg;

	public GameObject goShieldBgM;

	public Transform transShield;

	public Image imgShieldM;

	public Transform transHpBg;

	public GameObject goBgM;

	public Transform transHpShadow;

	public Image imgHpLS;

	public Image imgHpMS;

	public Image imgHpRS;

	public Transform transHp;

	public Image imgHpL;

	public Image imgHpM;

	public Image imgHpR;

	public Transform transGlow;

	public Image imgGlowM;

	public Transform transFxLight;

	public Transform transArmorLight;

	public UITextMeshPro txtHp;

	public UITextMeshPro txtPercent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBgL = GetUIObjectByIndex<Image>(0);
		imgBgR = GetUIObjectByIndex<Image>(1);
		imgLineL = GetUIObjectByIndex<Image>(2);
		imgLineR = GetUIObjectByIndex<Image>(3);
		goRedBg = GetUIObjectByIndex<Transform>(4).gameObject;
		transRedAni = GetUIObjectByIndex<Transform>(5);
		imgAdorn01 = GetUIObjectByIndex<Image>(6);
		imgAdorn02 = GetUIObjectByIndex<Image>(7);
		transHeal = GetUIObjectByIndex<Transform>(8);
		transShieldBg = GetUIObjectByIndex<Transform>(9);
		goShieldBgM = GetUIObjectByIndex<Transform>(10).gameObject;
		transShield = GetUIObjectByIndex<Transform>(11);
		imgShieldM = GetUIObjectByIndex<Image>(12);
		transHpBg = GetUIObjectByIndex<Transform>(13);
		goBgM = GetUIObjectByIndex<Transform>(14).gameObject;
		transHpShadow = GetUIObjectByIndex<Transform>(15);
		imgHpLS = GetUIObjectByIndex<Image>(16);
		imgHpMS = GetUIObjectByIndex<Image>(17);
		imgHpRS = GetUIObjectByIndex<Image>(18);
		transHp = GetUIObjectByIndex<Transform>(19);
		imgHpL = GetUIObjectByIndex<Image>(20);
		imgHpM = GetUIObjectByIndex<Image>(21);
		imgHpR = GetUIObjectByIndex<Image>(22);
		transGlow = GetUIObjectByIndex<Transform>(23);
		imgGlowM = GetUIObjectByIndex<Image>(24);
		transFxLight = GetUIObjectByIndex<Transform>(25);
		transArmorLight = GetUIObjectByIndex<Transform>(26);
		txtHp = GetUIObjectByIndex<UITextMeshPro>(27);
		txtPercent = GetUIObjectByIndex<UITextMeshPro>(28);
	}
}
