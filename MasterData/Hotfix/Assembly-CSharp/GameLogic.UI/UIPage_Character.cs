using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_Character : UIPageBase
{
	private static readonly string ANIM_DETAIL_SWITCH = "DetailSwitch";

	private static readonly string ANIMLAYER_DETAIL_VIEW = "LayerDetailView";

	private static readonly int NO_CHARACTER_SKILL_POS_Y = 756;

	private static readonly int HAVE_CHARACTER_SKILL_POS_Y = 396;

	public Transform trans_Info;

	public Transform trans_attrValue;

	public Transform trans_attrValueAnim;

	public Transform trans_Skill;

	public UI2DSprite[] sprites_skillIcon = new UI2DSprite[7];

	public UILabel[] labels_skillLevel = new UILabel[7];

	public UILabel[] labels_skillLevelText = new UILabel[7];

	public Transform[] skillItemlist = new Transform[7];

	public Transform trans_Unjoin;

	private Buddy _currBuddy;

	private Ctrl_SkillUpgrade _ctrl_skill;

	private Ctrl_Character _ctrl_character;

	private Ctrl_Growup _ctrl_growup;

	public override string PageLabel => Localization.Get("CS_AutoExportText114");

	public override byte UniqueID => 0;

	public override void Init()
	{
		base.Init();
		_ctrl_character = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Character>();
		_ctrl_skill = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SkillUpgrade>();
		_ctrl_growup = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Growup>();
	}

	public override void CutIn()
	{
		base.CutIn();
		_ctrl_character.RP_RequestBuddyData();
	}

	public override void PageAnimCutInStart()
	{
		base.PageAnimCutInStart();
	}

	public override void PageAnimCutOutStart()
	{
		base.PageAnimCutOutStart();
	}

	public void RefreshPreviewUI(Buddy buddy)
	{
		_currBuddy = buddy;
		if (_currBuddy != null)
		{
			GLMisc.SetActive(trans_Unjoin, in_enable: false);
			SetSkillPanelPos(isHave: true);
			RefreshAttrPanel();
			RefreshSkillPanel();
		}
	}

	public void RefreshUI(int buddyId, AnimDir dir)
	{
		_currBuddy = _ctrl_growup.GetCurrentBuddy().Item2;
		if (_currBuddy != null)
		{
			GLMisc.SetActive(trans_Unjoin, in_enable: false);
			SetSkillPanelPos(isHave: true);
			RefreshAttrPanel();
			RefreshSkillPanel();
		}
		else
		{
			_currBuddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(buddyId);
			RefreshNotOwnPanel();
			RefreshSkillPanel();
		}
		PlayAnim(ANIM_DETAIL_SWITCH + dir, ANIMLAYER_DETAIL_VIEW);
	}

	public void RefreshAttrPanel()
	{
		Buddy currBuddy = _currBuddy;
		if (currBuddy != null)
		{
			GLMisc.SetActive(trans_Info, in_enable: true);
			SetAttrValueText(trans_attrValue, currBuddy);
			SetAttrValueText(trans_attrValueAnim, currBuddy);
		}
	}

	private void SetAttrValueText(Transform trans, Buddy buddy)
	{
		CharacterAttribute attributes = buddy.BindChar.GetAttributes();
		buddy.BindChar.GetBonusAttributes();
		GLMisc.SetText(trans, "Attr_hp/label_total", GetAttrValueText(attributes, CharacterAttribKey.HP));
		GLMisc.SetText(trans, "Attr_attack/label_total", GetAttrValueText(attributes, CharacterAttribKey.Attack));
		GLMisc.SetText(trans, "Attr_defence/label_total", GetAttrValueText(attributes, CharacterAttribKey.Defence));
		GLMisc.SetText(trans, "Attr_slp/label_total", GetAttrValueText(attributes, CharacterAttribKey.SlpMax));
	}

	public void RefreshSkillPanel()
	{
		Buddy currBuddy = _currBuddy;
		if (currBuddy != null)
		{
			GLMisc.SetActive(trans_Skill, in_enable: true);
			List<Skill> skillList = DataMisc.GetSkillList(currBuddy);
			Skill ougiSkill = GetTargetSkill(skillList, ShowSkillType.Ougi);
			SetSkillItem(ougiSkill.Data, ougiSkill.RawLevel, ougiSkill.RawLevelWithAwake, 0);
			GLMisc.AddButtonListener(skillItemlist[0], () =>
			{
				CommonUI.ShowSkillDetailTips(ougiSkill);
			});
			Skill normalSkill = GetTargetSkill(skillList, ShowSkillType.Normal);
			SetSkillItem(normalSkill.Data, normalSkill.RawLevel, normalSkill.RawLevelWithAwake, 1);
			GLMisc.AddButtonListener(skillItemlist[1], () =>
			{
				CommonUI.ShowSkillDetailTips(normalSkill);
			});
			Skill powerSkill = GetTargetSkill(skillList, ShowSkillType.Power);
			SetSkillItem(powerSkill.Data, powerSkill.RawLevel, powerSkill.RawLevelWithAwake, 2);
			GLMisc.AddButtonListener(skillItemlist[2], () =>
			{
				CommonUI.ShowSkillDetailTips(powerSkill);
			});
			Skill specialSkill = GetTargetSkill(skillList, ShowSkillType.Special);
			SetSkillItem(specialSkill.Data, specialSkill.RawLevel, specialSkill.RawLevelWithAwake, 3);
			GLMisc.AddButtonListener(skillItemlist[3], () =>
			{
				CommonUI.ShowSkillDetailTips(specialSkill);
			});
			Skill friendSkill = GetTargetSkill(skillList, ShowSkillType.Friend);
			SetSkillItem(friendSkill.Data, friendSkill.RawLevel, friendSkill.RawLevelWithAwake, 4);
			GLMisc.AddButtonListener(skillItemlist[4], () =>
			{
				CommonUI.ShowSkillDetailTips(friendSkill);
			});
			Skill missSkill = GetTargetSkill(skillList, ShowSkillType.Parry);
			SetSkillItem(missSkill.Data, missSkill.RawLevel, missSkill.RawLevelWithAwake, 5);
			GLMisc.AddButtonListener(skillItemlist[5], () =>
			{
				CommonUI.ShowSkillDetailTips(missSkill);
			});
			Skill corePassiveSkill = currBuddy.BindChar.SkillSystem.GetCorePassiveSkill();
			SetSkillItem(corePassiveSkill.Data, 1, 1, 6);
			GLMisc.AddButtonListener(skillItemlist[6], () =>
			{
				CommonUI.ShowSkillDetailTips(corePassiveSkill);
			});
		}
	}

	private void SetSkillItem(GameData_Skill skillData, int Level, int levelWithAwake, int index)
	{
		if (skillData == null)
		{
			return;
		}
		GLMisc.SetUI2DSprite(sprites_skillIcon[index], MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(skillData.icon));
		DataMisc.GetSkillLevels(skillData.ID);
		if (index < labels_skillLevel.Length)
		{
			if (Level != levelWithAwake)
			{
				GLMisc.SetColor(labels_skillLevel[index], CommonColor.C_D0FF95);
				GLMisc.SetColor(labels_skillLevelText[index], CommonColor.C_D0FF95);
			}
			else
			{
				GLMisc.SetColor(labels_skillLevel[index], Color.white);
				GLMisc.SetColor(labels_skillLevelText[index], Color.white);
			}
			GLMisc.SetText(labels_skillLevel[index], levelWithAwake.ToString());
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

	public void RefreshNotOwnPanel()
	{
		GLMisc.SetActive(trans_Unjoin, in_enable: true);
		GLMisc.SetActive(trans_Skill, in_enable: true);
		SetSkillPanelPos(isHave: false);
		GLMisc.SetActive(trans_Info, in_enable: false);
	}

	private void SetSkillPanelPos(bool isHave)
	{
		Vector3 localPosition = trans_Skill.localPosition;
		if (isHave)
		{
			localPosition.y = HAVE_CHARACTER_SKILL_POS_Y;
		}
		else
		{
			localPosition.y = NO_CHARACTER_SKILL_POS_Y;
		}
		trans_Skill.localPosition = localPosition;
	}

	public void CB_GotoAttrOverive()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CharacterAttribute });
		Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAttribute_InitPanel>()?.Invoke(_currBuddy);
	}

	public void CB_GotoSkillOverview()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SkillUpgrade });
	}

	public void CB_GotoActiveBuddy()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Gacha });
	}

	public void CB_GotoUpgrade()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CharacterUpgrade });
	}

	public void CB_GotoTalent()
	{
	}

	public void CB_GotoFriendly()
	{
		CommonUI.ShowFloatText(Localization.Get(Name_FloatText.SystemNotOpen));
	}

	private string GetAttrValueText(CharacterAttribute attrList, CharacterAttribKey key, bool _isAdd = false)
	{
		string text = GLMisc.GetAttributeValueText((int)key, attrList.Get(key));
		if (_isAdd)
		{
			text = "(" + text + ")";
		}
		return text;
	}
}
