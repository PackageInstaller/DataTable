using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BuyRawItem : UIBaseNode
{
	protected class UIB_UIN_BuyRawItem
	{
		public ExRawImage rawIcon { get; protected set; }

		public ExText name { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("rawIcon", out var value);
			rawIcon = value;
			__binding.TryGetVariableValue<ExText>("name", out var value2);
			name = value2;
		}
	}

	protected UIB_UIN_BuyRawItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BuyRawItem();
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

	public void Show(CfgMallItem cfgMallItem)
	{
		Show();
		SetRawImageTexture(ui.rawIcon, cfgMallItem.BG_fullPath);
		ui.name.text = cfgMallItem.Name;
	}
}
