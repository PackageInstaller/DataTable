using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Terminology : UIBaseNode
{
	protected class UIB_UIN_Terminology
	{
		public ExText text_Off { get; protected set; }

		public ExText text_On { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Off", out var value);
			text_Off = value;
			__binding.TryGetVariableValue<ExText>("text_On", out var value2);
			text_On = value2;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value3);
			dynamicRedDot = value3;
		}
	}

	private CfgTerminology _cfgTerminology;

	protected UIB_UIN_Terminology ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Terminology();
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
		ui.dynamicRedDot?.RemoveSelf();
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

	public void SetData(CfgTerminology cfg)
	{
		_cfgTerminology = cfg;
		string text = ((cfg == null) ? string.Empty : cfg.Name);
		ui.text_Off.text = text;
		ui.text_On.text = text;
		if (cfg == null)
		{
			ui.dynamicRedDot?.RemoveSelf();
		}
		else
		{
			ui.dynamicRedDot?.Refresh(RedDotId.TerminologyArchiveItem, cfg.Id);
		}
	}
}
