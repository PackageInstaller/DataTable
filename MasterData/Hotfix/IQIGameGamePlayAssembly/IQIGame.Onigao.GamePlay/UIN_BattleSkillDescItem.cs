using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleSkillDescItem : UIBaseNode
{
	protected class UIB_UIN_BattleSkillDescItem
	{
		public ExText txt_Desc { get; protected set; }

		public ExText txt_Value { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("txt_Desc", out var value);
			txt_Desc = value;
			__binding.TryGetVariableValue<ExText>("txt_Value", out var value2);
			txt_Value = value2;
		}
	}

	protected UIB_UIN_BattleSkillDescItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleSkillDescItem();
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

	public void SetData((string, string) data)
	{
		var (text, text2) = data;
		ui.txt_Desc.text = text;
		ui.txt_Value.text = text2;
	}
}
