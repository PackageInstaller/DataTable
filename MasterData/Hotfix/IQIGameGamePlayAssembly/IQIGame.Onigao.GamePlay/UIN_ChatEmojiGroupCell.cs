using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatEmojiGroupCell : UIBaseNode
{
	protected class UIB_UIN_ChatEmojiGroupCell
	{
		public ExToggle toggle { get; protected set; }

		public ExText title { get; protected set; }

		public ExImage image { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value);
			toggle = value;
			__binding.TryGetVariableValue<ExText>("title", out var value2);
			title = value2;
			__binding.TryGetVariableValue<ExImage>("image", out var value3);
			image = value3;
		}
	}

	protected UIB_UIN_ChatEmojiGroupCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatEmojiGroupCell();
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

	public void SetData(int chatEmojiGroupId)
	{
		CfgChatEmojiLabel cfgChatEmojiLabel = TableCenter.chatEmojiLabel.Get(chatEmojiGroupId);
		if (cfgChatEmojiLabel != null)
		{
			Show();
			SetImageSprite(ui.image, cfgChatEmojiLabel.Icon_fullPath);
		}
	}
}
