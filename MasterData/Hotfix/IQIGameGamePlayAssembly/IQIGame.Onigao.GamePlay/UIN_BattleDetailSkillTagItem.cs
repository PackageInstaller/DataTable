using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleDetailSkillTagItem : UIBaseNode
{
	protected class UIB_UIN_BattleDetailSkillTagItem
	{
		public ExText text_SkillTag { get; protected set; }

		public ExImage image { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_SkillTag", out var value);
			text_SkillTag = value;
			__binding.TryGetVariableValue<ExImage>("image", out var value2);
			image = value2;
		}
	}

	protected UIB_UIN_BattleDetailSkillTagItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleDetailSkillTagItem();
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

	public void SetTag(string tag)
	{
		ui.text_SkillTag.text = tag;
	}
}
