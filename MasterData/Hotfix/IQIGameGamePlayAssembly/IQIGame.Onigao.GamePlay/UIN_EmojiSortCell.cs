using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EmojiSortCell : UIBaseNode
{
	protected class UIB_UIN_EmojiSortCell
	{
		public ExImage emoji { get; protected set; }

		public ExText text_Num { get; protected set; }

		public ExText text_Name { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("emoji", out var value);
			emoji = value;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value2);
			text_Num = value2;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value3);
			text_Name = value3;
		}
	}

	protected UIB_UIN_EmojiSortCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EmojiSortCell();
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
}
