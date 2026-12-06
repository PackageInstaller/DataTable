using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_Skill : UIPageBase
{
	public static readonly int SKILL_ACTIVE_MAX = 5;

	public static readonly string ATTACK_TYPE_BG_PREFIX = "AttackTypeBG";

	public GameObject uiObj_skillMain;

	public GameObject uiObj_skillBranch;

	public UI2DSprite[] arrSprite_activeIcon = new UI2DSprite[SKILL_ACTIVE_MAX];

	public UI2DSprite uiSprite_AttackTypeBG;

	public UILabel[] arrLabel_activeName = new UILabel[SKILL_ACTIVE_MAX];

	public UILabel[] arrLabel_activeLevel = new UILabel[SKILL_ACTIVE_MAX];

	public UI2DSprite uiSprite_passiveIcon;

	public UILabel uiLabel_passiveName;

	public UILabel uiLabel_passiveLevel;

	public GameObject uiObj_passiveTip;

	public UI2DSprite[] arrSprite_activePoints = new UI2DSprite[SKILL_ACTIVE_MAX];

	private Ctrl_Skill _ctrl_skill;

	private List<GameData_Skill> _skills_data = new List<GameData_Skill>(SKILL_ACTIVE_MAX);

	private int _passiveId;

	public override byte UniqueID => 1;

	public override string PageLabel => Localization.Get("CS_AutoExportText122");

	public override void CutIn()
	{
		base.CutIn();
		RefreshInit();
	}

	public override void CutBack()
	{
		base.CutBack();
		RefreshInit();
	}

	public override void Init()
	{
		base.Init();
		_ctrl_skill = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Skill>();
	}

	public void Anim_FoldDetailEnd()
	{
	}

	public void CB_ClickActiveSkill1()
	{
		OpenBranchPanel(0);
	}

	public void CB_ClickActiveSkill2()
	{
		OpenBranchPanel(1);
	}

	public void CB_ClickActiveSkill3()
	{
		OpenBranchPanel(2);
	}

	public void CB_ClickActiveSkill4()
	{
		OpenBranchPanel(3);
	}

	public void CB_ClickActiveSkill5()
	{
		OpenBranchPanel(4);
	}

	public void CB_ClickPassiveSkill()
	{
		OpenBranchPanel(5);
	}

	private void OpenBranchPanel(int index)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SkillUpgrade });
		if (index == 5)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Skill_SetAwakenStage>()?.Invoke(_passiveId);
		}
	}

	private void RefreshInit()
	{
		GLMisc.SetActive(uiObj_skillMain, in_enable: true);
		GLMisc.SetActive(uiObj_skillBranch, in_enable: false);
		GLMisc.SetActive(uiObj_passiveTip, in_enable: false);
		_ctrl_skill.RP_GetSkillData();
	}

	public void RefreshBaseInfo(List<GameData_Skill> skillData, List<Skill> skill)
	{
		GLMisc.SetActive(uiObj_skillMain, in_enable: true);
		GLMisc.SetActive(uiObj_skillBranch, in_enable: false);
		_skills_data = new List<GameData_Skill>(SKILL_ACTIVE_MAX);
		HiddenAllActivePoints();
		for (int i = 0; i < SKILL_ACTIVE_MAX; i++)
		{
			_skills_data.Add(skillData.get_Item(i));
			arrSprite_activeIcon[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(skillData.get_Item(i).icon);
			arrLabel_activeName[i].text = skillData.get_Item(i).name;
			arrLabel_activeLevel[i].text = Localization.Get("UI__LV") + skill.get_Item(i).RawLevel;
		}
	}

	public void FlushInfoByCharacter(GameData_Character character)
	{
		uiSprite_AttackTypeBG.sprite2D = MonoSingleton<UIAtlasMgr>.Get().UI_Skill.GetSprite(ATTACK_TYPE_BG_PREFIX + character.attackType);
	}

	private void HiddenAllActivePoints()
	{
		for (int i = 0; i < SKILL_ACTIVE_MAX; i++)
		{
			GLMisc.SetActive(arrSprite_activePoints[i], in_enable: false);
		}
	}
}
