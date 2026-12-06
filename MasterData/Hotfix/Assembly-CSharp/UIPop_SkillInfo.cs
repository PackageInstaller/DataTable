using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_SkillInfo : UIBase
{
	[Header("顶部技能详情")]
	public UILabel uiLabel_branchTipRootDetail;

	public UI2DSprite uiSprite_bottomIcon;

	public Transform trans_skillLevel;

	public UILabel uiLabel_bottomLevel;

	public UILabel uiLabel_bottomName;

	public UILabel uiLabel_bottomType;

	public GameObject[] arrObj_skillTags = new GameObject[2];

	public UILabel[] arrLabel_skillTags = new UILabel[2];

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SkillInfo_UpdatePanel>(CallBack_UpdateSkillTip);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SkillInfo_UpdatePanel>(CallBack_UpdateSkillTip);
	}

	private void CallBack_UpdateSkillTip(GameData_Skill skillData, Skill skill)
	{
		if (skillData == null || skill == null)
		{
			return;
		}
		GLMisc.SetUI2DSprite(uiSprite_bottomIcon, MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(skillData.icon));
		GLMisc.SetText(uiLabel_bottomName, skillData.name);
		List<GameData_SkillLevel> skillLevels = DataMisc.GetSkillLevels(skillData.ID);
		if (skillData.showType == 6 || skillData.showType == 7)
		{
			GLMisc.SetActive(trans_skillLevel, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_skillLevel, in_enable: true);
			string text = skill.RawLevel + ((skill.AwakenLevelUp > 0) ? CommonColor.WColor("+" + skill.AwakenLevelUp, "d0ff95") : string.Empty);
			uiLabel_bottomLevel.text = text;
		}
		uiLabel_branchTipRootDetail.text = CommonColor.WColor(GLMisc.ParseSkillEffectText(skill.RawLevelWithAwake, skillData.descEffect), "ffffff");
		GLMisc.SetText(uiLabel_bottomType, GLMisc.GetSkillTypeText(skillData.showType));
		GLMisc.SetActive(arrObj_skillTags, in_enable: false);
		if (skillLevels.Count == 0)
		{
			return;
		}
		string[] array = skillLevels.get_Item(0).tag.Split('|');
		if (array == null || array.Length == 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i] != "")
			{
				GLMisc.SetActive(arrObj_skillTags[i], in_enable: true);
				arrLabel_skillTags[i].text = array[i];
			}
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
