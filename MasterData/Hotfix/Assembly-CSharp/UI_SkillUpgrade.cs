using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_SkillUpgrade : UIBase
{
	private static int _MAX_SHOW_SKILLS = 7;

	[Header("技能堆信息")]
	public UIComponent_skill[] arrComp_skills = new UIComponent_skill[_MAX_SHOW_SKILLS];

	public Transform trans_arrowLeft;

	public Transform trans_arrowRight;

	private Ctrl_SkillUpgrade _ctrl_skill;

	private List<Skill> _skills = new List<Skill>();

	private Buddy _currBuddy;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SkillUpgrade_UpdateBaseInfo>(CallBack_UpdateBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Character_refreshSkillArrow>(CallBack_RefreshArrow);
		_ctrl_skill = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SkillUpgrade>();
		_ctrl_skill.RP_InitCharacterInfo();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("Prefab_AutoExportText422", PrefabName);
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SkillUpgrade_UpdateBaseInfo>(CallBack_UpdateBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Character_refreshSkillArrow>(CallBack_RefreshArrow);
	}

	private void CallBack_RefreshArrow(int index)
	{
		GLMisc.SetActive(trans_arrowLeft, index != -1);
		GLMisc.SetActive(trans_arrowRight, index != 1);
	}

	public void CB_ClickLeftBtn()
	{
		_ctrl_skill.RP_SwitchBuddy(-1);
	}

	public void CB_ClickRightBtn()
	{
		_ctrl_skill.RP_SwitchBuddy(1);
	}

	public void CB_ClickSkill1()
	{
		ShowSkillTip(ShowSkillType.Ougi);
	}

	public void CB_ClickSkill2()
	{
		ShowSkillTip(ShowSkillType.Normal);
	}

	public void CB_ClickSkill3()
	{
		ShowSkillTip(ShowSkillType.Power);
	}

	public void CB_ClickSkill4()
	{
		ShowSkillTip(ShowSkillType.Special);
	}

	public void CB_ClickSkill5()
	{
		ShowSkillTip(ShowSkillType.Friend);
	}

	public void CB_ClickSkill6()
	{
		CommonUI.ShowSkillDetailTips(GetTargetSkill(_skills, ShowSkillType.Parry));
	}

	public void CB_ClickSkill7()
	{
		CommonUI.ShowSkillDetailTips(_currBuddy?.BindChar.SkillSystem.GetCorePassiveSkill());
	}

	private void CallBack_UpdateBaseInfo(Buddy buddy, List<Skill> skills)
	{
		_currBuddy = buddy;
		_skills = skills;
		RefreshSkillsInfo(skills);
	}

	public void RefreshBuddyShow()
	{
		_ctrl_skill.RefreshBuddyShow();
	}

	private void RefreshSkillsInfo(List<Skill> skills)
	{
		for (int i = 0; i < skills.Count && i < arrComp_skills.Length; i++)
		{
			arrComp_skills[i].SetSkillData(skills.get_Item(i));
			if (skills.get_Item(i).Data != null)
			{
				bool active = Singleton<RedManager>.Get().CheckCharacterSkillCanLevelUp(skills.get_Item(i).Data.ID, _currBuddy);
				GLMisc.SetRedPoint(arrComp_skills[i].transform, active, 85, 85);
			}
		}
	}

	private void ShowSkillTip(ShowSkillType showSkill)
	{
		if (_skills == null || _skills.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _skills.Count; i++)
		{
			if (_skills.get_Item(i) != null && _skills.get_Item(i).Data != null && _skills.get_Item(i).Data.showType == (int)showSkill)
			{
				_ctrl_skill.RP_ClickRoot(_skills.get_Item(i).Data.ID);
				break;
			}
		}
	}

	private Skill GetTargetSkill(List<Skill> skillList, ShowSkillType type)
	{
		if (skillList != null)
		{
			for (int i = 0; i < skillList.Count; i++)
			{
				Skill skill = skillList.get_Item(i);
				if (skill.Data != null && skill.Data.showType == (int)type)
				{
					return skill;
				}
			}
		}
		return null;
	}

	public void CloseUI()
	{
		CB_BottomBack();
	}

	public void BackHome()
	{
		CB_BottomHome();
	}
}
