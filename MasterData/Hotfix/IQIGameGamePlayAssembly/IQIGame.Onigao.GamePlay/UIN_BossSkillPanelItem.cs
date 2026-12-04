using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BossSkillPanelItem : UIBaseNode
{
	protected class UIB_UIN_BossSkillPanelItem
	{
		public ExText text_Title { get; protected set; }

		public ExHrefText text_Des { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Title", out var value);
			text_Title = value;
			__binding.TryGetVariableValue<ExHrefText>("text_Des", out var value2);
			text_Des = value2;
		}
	}

	protected UIB_UIN_BossSkillPanelItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BossSkillPanelItem();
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

	public void ShowSkill(string skillName, string skillDesc)
	{
		ui.text_Title.text = skillName;
		ui.text_Des.text = skillDesc;
	}
}
