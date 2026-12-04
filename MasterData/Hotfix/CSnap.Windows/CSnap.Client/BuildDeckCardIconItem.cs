using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BuildDeckCardIconItem : MonoBehaviour
{
	public MonoBuildDeckCardIconItem monoData;

	private Animation gradeAnim;

	private bool isInit;

	public void Init()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBuildDeckCardIconItem>();
		}
		if (gradeAnim == null)
		{
			gradeAnim = GetComponent<Animation>();
		}
	}

	public void ShowItemView(int id)
	{
		PassiveSkillGroup passiveSkillGroup = null;
		if (id != 0)
		{
			passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(id);
		}
		ShowItemView(passiveSkillGroup);
	}

	public void ShowItemView(PassiveSkillGroup passiveSkillGroup)
	{
		if (!isInit)
		{
			Init();
		}
		if (passiveSkillGroup == null)
		{
			UIUtils.SetActive(monoData.imgIcon.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.imgIcon.gameObject, flag: true);
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgIcon);
		string animation = "Ani_BuildDeckCardIconItem_" + (passiveSkillGroup.GradeLevel - 1);
		gradeAnim.Play(animation);
	}

	public void OnSpawn()
	{
		Init();
	}

	public void OnDespawn()
	{
	}
}
