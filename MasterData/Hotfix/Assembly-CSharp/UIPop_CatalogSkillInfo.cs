using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CatalogSkillInfo : UIBase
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

	public DEffect_Toggle toggle_level;

	private Skill _skill;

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
		_skill = skill;
		Refresh();
	}

	private void Refresh()
	{
		if (_skill == null)
		{
			return;
		}
		GameData_Skill data = _skill.Data;
		GLMisc.SetUI2DSprite(uiSprite_bottomIcon, MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(data.icon));
		GLMisc.SetText(uiLabel_bottomName, data.name);
		List<GameData_SkillLevel> skillLevels = DataMisc.GetSkillLevels(data.ID);
		int num = ((toggle_level.Index == 0) ? 1 : skillLevels.Count);
		int num2 = 0;
		if (data.showType == 6 || data.showType == 7)
		{
			GLMisc.SetActive(trans_skillLevel, in_enable: false);
			GLMisc.SetActive(toggle_level.transform, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_skillLevel, in_enable: true);
			GLMisc.SetActive(toggle_level.transform, in_enable: true);
			string text = num + ((num2 > 0) ? CommonColor.WColor("+" + num2, "d0ff95") : string.Empty);
			uiLabel_bottomLevel.text = text;
		}
		uiLabel_branchTipRootDetail.text = CommonColor.WColor(GLMisc.ParseSkillEffectText(num + num2, data.descEffect), "ffffff");
		GLMisc.SetText(uiLabel_bottomType, GLMisc.GetSkillTypeText(data.showType));
		GLMisc.SetActive(arrObj_skillTags, in_enable: false);
		if (skillLevels == null || skillLevels.Count < num)
		{
			return;
		}
		string[] array = skillLevels.get_Item(num - 1).tag.Split('|');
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

	public void CallBack_OnClickToggleStartLevel()
	{
		if (toggle_level.Index != 0)
		{
			toggle_level.SwitchTo(0, Refresh);
		}
	}

	public void CallBack_OnClickToggleFullLevel()
	{
		if (toggle_level.Index != 1)
		{
			toggle_level.SwitchTo(1, Refresh);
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
