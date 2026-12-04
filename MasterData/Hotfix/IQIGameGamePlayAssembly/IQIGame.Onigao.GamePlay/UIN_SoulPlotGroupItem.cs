using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SoulPlotGroupItem : UIBaseNode
{
	protected class UIB_UIN_SoulPlotGroupItem
	{
		public ExText text { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value2);
			dynamicRedDot = value2;
		}
	}

	private int _groupId;

	protected UIB_UIN_SoulPlotGroupItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SoulPlotGroupItem();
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

	public void SetData(CfgSoulPlotGroup config)
	{
		ui.text.text = config.Name;
		_groupId = config.Id;
	}

	public void CheckRedPoint()
	{
		ui.dynamicRedDot.Refresh(RedDotId.GirlNewMemoryGroup, _groupId);
	}
}
