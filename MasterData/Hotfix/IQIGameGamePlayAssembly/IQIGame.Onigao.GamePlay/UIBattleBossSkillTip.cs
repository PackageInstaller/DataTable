using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleBossSkillTip : UIBaseWindow
{
	protected class UIB_UIBattleBossSkillTip
	{
		public ExButtonBack button_Close { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public GameObject uIN_BossSkillPanelItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<GameObject>("uIN_BossSkillPanelItem", out var value3);
			uIN_BossSkillPanelItem = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleBossSkillTip",
		parentPath = "Battle",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_BossSkillPanelItem> _skillList;

	private List<(string, string)> _skills = new List<(string, string)>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleBossSkillTip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleBossSkillTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_skillList = InitListScroll<UIN_BossSkillPanelItem>(ui.uIN_BossSkillPanelItem, OnSkillChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_BattleBossSkillTip uD_BattleBossSkillTip && uD_BattleBossSkillTip.skills.Count != 0)
		{
			if (uD_BattleBossSkillTip.isSingleSkill)
			{
				ShowSkill(uD_BattleBossSkillTip.skills.get_Item(0));
			}
			else
			{
				ShowSkill(uD_BattleBossSkillTip.skills);
			}
		}
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ShowSkill(UD_BattleBossSkillTip.SkillData skill)
	{
		_skills.Clear();
		CfgSkill cfgSkill = TableCenter.skill.Get(skill.skillID);
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(skill.skillID, skill.lv);
		_skills.Add((cfgSkill.Name, cfg.EffectText));
		SetImageSprite(ui.image_Icon, cfgSkill.Icon_fullPath);
		_skillList.RefillCells(_skills.Count);
	}

	private void ShowSkill(List<UD_BattleBossSkillTip.SkillData> skills)
	{
		_skills.Clear();
		foreach (UD_BattleBossSkillTip.SkillData skill in skills)
		{
			CfgSkill cfgSkill = TableCenter.skill.Get(skill.skillID);
			if (!string.IsNullOrEmpty(cfgSkill.Name))
			{
				CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(skill.skillID, skill.lv);
				_skills.Add((cfgSkill.Name, cfg.EffectText));
				if (!string.IsNullOrEmpty(cfgSkill.Icon))
				{
					SetImageSprite(ui.image_Icon, cfgSkill.Icon_fullPath);
				}
			}
		}
		_skillList.RefillCells(_skills.Count);
	}

	private void OnSkillChanged(UIN_BossSkillPanelItem item, int index)
	{
		var (skillName, skillDesc) = _skills.get_Item(index);
		item.ShowSkill(skillName, skillDesc);
	}
}
