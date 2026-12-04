using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonMonsterTipsSkill : UIBaseNode
{
	protected class UIB_UIN_CommonMonsterTipsSkill
	{
		public ExText text_SkillName { get; protected set; }

		public ExHrefText text_EffectText { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_SkillName", out var value);
			text_SkillName = value;
			__binding.TryGetVariableValue<ExHrefText>("text_EffectText", out var value2);
			text_EffectText = value2;
		}
	}

	protected UIB_UIN_CommonMonsterTipsSkill ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonMonsterTipsSkill();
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

	public void Show(int skillID)
	{
		Show();
		CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
		if (!string.IsNullOrEmpty(cfgSkill.Name))
		{
			ui.text_SkillName.text = cfgSkill.Name;
		}
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(skillID, 1);
		if (ui.text_EffectText != null)
		{
			ui.text_EffectText.text = cfg?.EffectText;
		}
	}
}
