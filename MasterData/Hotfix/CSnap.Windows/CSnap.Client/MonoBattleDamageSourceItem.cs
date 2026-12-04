using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleDamageSourceItem : UIMonoBase
{
	public UIList_New listSkillData;

	public UITextMeshPro txtTotalDamage;

	public GameObject goKDA;

	public UITextMeshPro txtKill;

	public UITextMeshPro txtDeath;

	public UITextMeshPro txtAssist;

	public GameObject goAssist;

	public GameObject goDefeat;

	public UITextMeshPro txtSourceName;

	public Image imgIcon;

	public Image imgSkillDataBg;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listSkillData = GetUIObjectByIndex<UIList_New>(0);
		txtTotalDamage = GetUIObjectByIndex<UITextMeshPro>(11);
		goKDA = GetUIObjectByIndex<Transform>(12).gameObject;
		txtKill = GetUIObjectByIndex<UITextMeshPro>(13);
		txtDeath = GetUIObjectByIndex<UITextMeshPro>(14);
		txtAssist = GetUIObjectByIndex<UITextMeshPro>(15);
		goAssist = GetUIObjectByIndex<Transform>(16).gameObject;
		goDefeat = GetUIObjectByIndex<Transform>(17).gameObject;
		txtSourceName = GetUIObjectByIndex<UITextMeshPro>(18);
		imgIcon = GetUIObjectByIndex<Image>(19);
		imgSkillDataBg = GetUIObjectByIndex<Image>(20);
	}
}
