using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonIconTitleValue : UIBaseNode
{
	protected class UIB_UIN_CommonIconTitleValue
	{
		public ExImage icon { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText textValue { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value2);
			textTitle = value2;
			__binding.TryGetVariableValue<ExText>("textValue", out var value3);
			textValue = value3;
		}
	}

	protected UIB_UIN_CommonIconTitleValue ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonIconTitleValue();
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

	public void Show(string strIcon, string strTitle, string strValue)
	{
		Show();
		SetImageSprite(ui.icon, strIcon);
		ui.textTitle.text = strTitle;
		ui.textValue.text = strValue;
	}
}
