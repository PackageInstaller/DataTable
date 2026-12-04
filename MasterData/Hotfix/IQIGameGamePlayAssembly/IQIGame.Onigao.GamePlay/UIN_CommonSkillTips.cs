using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonSkillTips : UIBaseNode
{
	protected class UIB_UIN_CommonSkillTips
	{
		public ExImage imgType { get; protected set; }

		public ExText textType { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textCost { get; protected set; }

		public ExText textCooldown { get; protected set; }

		public ExHrefText textDes { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imgType", out var value);
			imgType = value;
			__binding.TryGetVariableValue<ExText>("textType", out var value2);
			textType = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textCost", out var value4);
			textCost = value4;
			__binding.TryGetVariableValue<ExText>("textCooldown", out var value5);
			textCooldown = value5;
			__binding.TryGetVariableValue<ExHrefText>("textDes", out var value6);
			textDes = value6;
		}
	}

	protected UIB_UIN_CommonSkillTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonSkillTips();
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

	public void Show(SkillBaseData skillData)
	{
		Show();
		ui.textType.text = APIUIHeroInfo.GetStrSkillType(skillData.cfgData.SkillType);
		ui.textName.text = skillData.cfgData.Name;
		ui.textCost.text = APIUIHeroInfo.GetStrUseSkillCost(skillData.cfgData.SPCost);
		ui.textCooldown.text = APIUIHeroInfo.GetStrUseSkillCooldown(skillData.cfgData.GetSkillCd(skillData.lv));
		ui.textDes.text = skillData.cfgLv.EffectText;
	}
}
