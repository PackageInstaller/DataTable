using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleBuffTipItem : UIBaseNode
{
	protected class UIB_UIN_BattleBuffTipItem
	{
		public ExImage image_Icon { get; protected set; }

		public ExText text_Desc { get; protected set; }

		public ExText text { get; protected set; }

		public ExText text_Stack { get; protected set; }

		public ExImage special_Icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
			__binding.TryGetVariableValue<ExText>("text_Desc", out var value2);
			text_Desc = value2;
			__binding.TryGetVariableValue<ExText>("text", out var value3);
			text = value3;
			__binding.TryGetVariableValue<ExText>("text_Stack", out var value4);
			text_Stack = value4;
			__binding.TryGetVariableValue<ExImage>("special_Icon", out var value5);
			special_Icon = value5;
		}
	}

	protected UIB_UIN_BattleBuffTipItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleBuffTipItem();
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

	public void ShowBuff(BuffView buff)
	{
		CfgBuff cfgBuff = TableCenter.buff.Get(buff.buffID);
		if (cfgBuff.SpBuff == 1)
		{
			ui.special_Icon.gameObject.SetActive(value: true);
			ui.image_Icon.gameObject.SetActive(value: false);
			SetImageSprite(ui.special_Icon, cfgBuff.Icon_fullPath);
		}
		else
		{
			ui.special_Icon.gameObject.SetActive(value: false);
			ui.image_Icon.gameObject.SetActive(value: true);
			SetImageSprite(ui.image_Icon, cfgBuff.Icon_fullPath);
		}
		ui.text_Desc.text = APIUIBattle.GetBuffTipDesc(cfgBuff.Name, cfgBuff.Describe);
		ui.text.text = APIUIBattle.GetBuffLastRoundText(buff.timeLast);
		ui.text_Stack.text = buff.stack.ToString();
	}
}
