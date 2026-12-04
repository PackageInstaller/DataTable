using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallTypeTab : UIBaseNode
{
	protected class UIB_UIN_MallTypeTab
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

	protected UIB_UIN_MallTypeTab ui { get; private set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallTypeTab();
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

	public void Show(MallOriginalType originalType, int mainType)
	{
		Show();
		string mallMainTypeTabName = APIUIMall.GetMallMainTypeTabName(originalType, mainType);
		ui.title.text = mallMainTypeTabName;
		ui.titleOn.text = mallMainTypeTabName;
	}
}
