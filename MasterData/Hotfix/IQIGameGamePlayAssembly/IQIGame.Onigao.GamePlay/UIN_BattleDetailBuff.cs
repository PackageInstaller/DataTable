using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleDetailBuff : UIBaseNode
{
	protected class UIB_UIN_BattleDetailBuff
	{
		public ExImage image_Icon { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Desc { get; protected set; }

		public ExText text { get; protected set; }

		public ExText text_Stack { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value2);
			text_Name = value2;
			__binding.TryGetVariableValue<ExText>("text_Desc", out var value3);
			text_Desc = value3;
			__binding.TryGetVariableValue<ExText>("text", out var value4);
			text = value4;
			__binding.TryGetVariableValue<ExText>("text_Stack", out var value5);
			text_Stack = value5;
		}
	}

	protected UIB_UIN_BattleDetailBuff ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleDetailBuff();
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

	public bool Refresh(BuffView buff)
	{
		int buffID = buff.buffID;
		CfgBuff cfgBuff = TableCenter.buff.Get(buffID);
		if (cfgBuff != null && !string.IsNullOrEmpty(cfgBuff.Icon))
		{
			SetImageSprite(ui.image_Icon, cfgBuff.Icon_fullPath);
			ui.text_Name.text = cfgBuff.Name;
			ui.text_Desc.text = cfgBuff.Describe;
			ui.text.text = APIUIBattle.GetBuffLastRoundText(buff.timeLast);
			ui.text_Stack.text = buff.stack.ToString();
			return true;
		}
		return false;
	}
}
