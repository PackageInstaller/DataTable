using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleDetailMonsterSkill : UIBaseNode
{
	protected class UIB_UIN_MonsterSkill
	{
		public ExText text_SkillName { get; protected set; }

		public ExHrefText text_SkillDetail { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public GameObject icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_SkillName", out var value);
			text_SkillName = value;
			__binding.TryGetVariableValue<ExHrefText>("text_SkillDetail", out var value2);
			text_SkillDetail = value2;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value3);
			image_Icon = value3;
			__binding.TryGetVariableValue<GameObject>("icon", out var value4);
			icon = value4;
		}
	}

	protected UIB_UIN_MonsterSkill ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MonsterSkill();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public bool Refresh(int skillID, int skillLevel)
	{
		CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
		if (cfgSkill == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(cfgSkill.Name))
		{
			return false;
		}
		ui.text_SkillName.text = cfgSkill.Name;
		if (string.IsNullOrEmpty(cfgSkill.Icon))
		{
			ui.icon.SetActive(value: false);
		}
		else
		{
			SetImageSprite(ui.image_Icon, cfgSkill.Icon_fullPath);
			ui.icon.SetActive(value: true);
		}
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(skillID, skillLevel, getLv1IfNotFound: true);
		ui.text_SkillDetail.text = cfg?.EffectText;
		return true;
	}
}
