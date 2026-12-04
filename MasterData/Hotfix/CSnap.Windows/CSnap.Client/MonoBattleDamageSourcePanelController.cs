using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleDamageSourcePanelController : UIMonoBase
{
	public Transform transDamageSource;

	public GameObject goBattleDamageSourceItem;

	public Transform transAssistDamageSource;

	public GameObject goBattleDamageSourceItem1;

	public GameObject goLastAttack;

	public Image imgSkillIcon;

	public Image imgBDQuality;

	public UITextMeshPro txtLastAttackNum;

	public UIButton btnUnfold;

	public UIButton btnFold;

	public UIButton btnChange;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transDamageSource = GetUIObjectByIndex<Transform>(0);
		goBattleDamageSourceItem = GetUIObjectByIndex<Transform>(1).gameObject;
		transAssistDamageSource = GetUIObjectByIndex<Transform>(25);
		goBattleDamageSourceItem1 = GetUIObjectByIndex<Transform>(26).gameObject;
		goLastAttack = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/#go_LastAttack").gameObject;
		imgSkillIcon = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/#go_LastAttack/grp_Skill/#img_SkillIcon");
		imgBDQuality = GetUIObjectByIndex<Image>(27);
		txtLastAttackNum = GetUIObjectByIndex<UITextMeshPro>(28);
		btnUnfold = GetUIObjectByIndex<UIButton>(29);
		btnFold = GetUIObjectByIndex<UIButton>(30);
		btnChange = UIMonoBase.FindUIObjectPath<UIButton>(transform, "Root/#btn_Change");
	}
}
