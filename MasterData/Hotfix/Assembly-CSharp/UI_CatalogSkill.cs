using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogSkill : UIBase
{
	private static int _MAX_SHOW_SKILLS = 7;

	[Header("技能信息组件")]
	public UIComponent_skill[] arrComp_skills = new UIComponent_skill[_MAX_SHOW_SKILLS];

	private List<Skill> _skills = new List<Skill>();

	private Buddy _currBuddy;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogSkill_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogSkillTitle", PrefabName);
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogSkill_RefreshData>(CallBack_RefreshData);
		if (MonoSingleton<UI_CatalogCharacter>.Valid())
		{
			MonoSingleton<UI_CatalogCharacter>.Get().BackRefreshUI();
		}
	}

	private void CallBack_RefreshData(Buddy buddy)
	{
		if (buddy != null)
		{
			_currBuddy = buddy;
			RefreshSkillsInfo();
		}
	}

	private void RefreshSkillsInfo()
	{
		Character bindChar = _currBuddy.BindChar;
		Dictionary<int, Skill> skillDict = bindChar.SkillSystem.SkillDict;
		List<GameData_Skill> buddySkillIDs = bindChar.SkillSystem.GetBuddySkillIDs();
		_skills.Clear();
		for (int i = 0; i < buddySkillIDs.Count; i++)
		{
			skillDict.TryGetValue(buddySkillIDs.get_Item(i).ID, out var value);
			_skills.Add(value);
		}
		for (int j = 0; j < _skills.Count && j < arrComp_skills.Length; j++)
		{
			arrComp_skills[j].SetSkillData(_skills.get_Item(j));
		}
	}

	private Skill GetTargetSkill(ShowSkillType type)
	{
		if (_skills != null)
		{
			for (int i = 0; i < _skills.Count; i++)
			{
				Skill skill = _skills.get_Item(i);
				if (skill.Data != null && skill.Data.showType == (int)type)
				{
					return skill;
				}
			}
		}
		return null;
	}

	public void CB_ClickSkill1()
	{
		Skill targetSkill = GetTargetSkill(ShowSkillType.Ougi);
		ShowSkillDetailTips(targetSkill);
	}

	public void CB_ClickSkill2()
	{
		Skill targetSkill = GetTargetSkill(ShowSkillType.Normal);
		ShowSkillDetailTips(targetSkill);
	}

	public void CB_ClickSkill3()
	{
		Skill targetSkill = GetTargetSkill(ShowSkillType.Power);
		ShowSkillDetailTips(targetSkill);
	}

	public void CB_ClickSkill4()
	{
		Skill targetSkill = GetTargetSkill(ShowSkillType.Special);
		ShowSkillDetailTips(targetSkill);
	}

	public void CB_ClickSkill5()
	{
		Skill targetSkill = GetTargetSkill(ShowSkillType.Friend);
		ShowSkillDetailTips(targetSkill);
	}

	public void CB_ClickSkill6()
	{
		Skill targetSkill = GetTargetSkill(ShowSkillType.Parry);
		ShowSkillDetailTips(targetSkill);
	}

	public void CB_ClickSkill7()
	{
		Skill skill = _currBuddy?.BindChar.SkillSystem.GetCorePassiveSkill();
		ShowSkillDetailTips(skill);
	}

	private void ShowSkillDetailTips(Skill skill)
	{
		if (skill != null && skill.Data != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CatalogSkillInfo });
			Singleton<SignalManager>.Get().Find<Signal_Flush_SkillInfo_UpdatePanel>()?.Invoke(skill.Data, skill);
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
