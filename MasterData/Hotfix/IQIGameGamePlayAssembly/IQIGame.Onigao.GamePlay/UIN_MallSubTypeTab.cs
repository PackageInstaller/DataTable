using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallSubTypeTab : UIBaseNode
{
	protected class UIB_UIN_MallSubTypeTab
	{
		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("title", out var value);
			title = value;
			__binding.TryGetVariableValue<ExText>("titleOn", out var value2);
			titleOn = value2;
		}
	}

	protected UIB_UIN_MallSubTypeTab ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallSubTypeTab();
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

	public void Show(int mallTypeCid)
	{
		Show();
		CfgMallType cfgMallType = TableCenter.mallType.Get(mallTypeCid);
		ui.title.text = cfgMallType.TabName;
		ui.titleOn.text = cfgMallType.TabName;
	}
}
