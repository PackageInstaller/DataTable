using UnityEngine;

namespace CSnap.Client;

public class MonoBattleHitCountPanelController : UIMonoBase
{
	public Animation animationContent;

	public UITextMeshPro txtHitCount;

	public UILayoutGroup layoutTxt;

	public Transform grp6;

	public UITextMeshPro txtHitCount6;

	public UITextMeshPro txtHitCount62;

	public Transform grp5;

	public UITextMeshPro txtHitCount5;

	public UITextMeshPro txtHitCount52;

	public Transform grp4;

	public UITextMeshPro txtHitCount4;

	public UITextMeshPro txtHitCount42;

	public Transform grp3;

	public UITextMeshPro txtHitCount3;

	public UITextMeshPro txtHitCount32;

	public Transform grp2;

	public UITextMeshPro txtHitCount2;

	public UITextMeshPro txtHitCount22;

	public Transform grp1;

	public UITextMeshPro txtHitCount1;

	public UITextMeshPro txtHitCount12;

	public UITextMeshPro txtHitCountAdd1;

	public UITextMeshPro txtHitCountAdd2;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animationContent = GetUIObjectByIndex<Animation>(0);
		txtHitCount = GetUIObjectByIndex<UITextMeshPro>(1);
		grp6 = GetUIObjectByIndex<Transform>(3);
		txtHitCount6 = GetUIObjectByIndex<UITextMeshPro>(4);
		txtHitCount62 = GetUIObjectByIndex<UITextMeshPro>(5);
		grp5 = GetUIObjectByIndex<Transform>(6);
		txtHitCount5 = GetUIObjectByIndex<UITextMeshPro>(7);
		txtHitCount52 = GetUIObjectByIndex<UITextMeshPro>(8);
		grp4 = GetUIObjectByIndex<Transform>(9);
		txtHitCount4 = GetUIObjectByIndex<UITextMeshPro>(10);
		txtHitCount42 = GetUIObjectByIndex<UITextMeshPro>(11);
		grp3 = GetUIObjectByIndex<Transform>(12);
		txtHitCount3 = GetUIObjectByIndex<UITextMeshPro>(13);
		txtHitCount32 = GetUIObjectByIndex<UITextMeshPro>(14);
		grp2 = GetUIObjectByIndex<Transform>(15);
		txtHitCount2 = GetUIObjectByIndex<UITextMeshPro>(16);
		txtHitCount22 = GetUIObjectByIndex<UITextMeshPro>(17);
		grp1 = GetUIObjectByIndex<Transform>(18);
		txtHitCount1 = GetUIObjectByIndex<UITextMeshPro>(19);
		txtHitCount12 = GetUIObjectByIndex<UITextMeshPro>(20);
		txtHitCountAdd1 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#animation_content/DamageTextAnim/#txt_hitCount_add_1");
		txtHitCountAdd2 = GetUIObjectByIndex<UITextMeshPro>(21);
	}
}
