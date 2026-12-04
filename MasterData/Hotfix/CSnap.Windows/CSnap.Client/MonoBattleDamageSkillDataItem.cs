using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleDamageSkillDataItem : UIMonoBase
{
	public UIList_New listSkillData;

	public Transform BattleDamageSourceSkillItem;

	public Image imgSkillIcon;

	public GameObject goBDQuality;

	public GameObject goLastAttack;

	public UITextMeshPro txtSkillNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listSkillData = GetUIObjectByIndex<UIList_New>(0);
		BattleDamageSourceSkillItem = GetUIObjectByIndex<Transform>(1);
		imgSkillIcon = GetUIObjectByIndex<Image>(2);
		goBDQuality = GetUIObjectByIndex<Transform>(3).gameObject;
		goLastAttack = GetUIObjectByIndex<Transform>(4).gameObject;
		txtSkillNum = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
