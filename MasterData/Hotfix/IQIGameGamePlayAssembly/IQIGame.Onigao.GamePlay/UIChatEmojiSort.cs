using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIChatEmojiSort : UIBaseWindow
{
	protected class UIB_UIChatEmojiSort
	{
		public ExButton btnClose { get; protected set; }

		public ExLoopVerticalScrollRect emojiList { get; protected set; }

		public ExButton btnLeft { get; protected set; }

		public ExButton btnRight { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("emojiList", out var value2);
			emojiList = value2;
			__binding.TryGetVariableValue<ExButton>("btnLeft", out var value3);
			btnLeft = value3;
			__binding.TryGetVariableValue<ExButton>("btnRight", out var value4);
			btnRight = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIChatEmojiSort",
		parentPath = "UIChat/Chat",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIChatEmojiSort ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIChatEmojiSort();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnEmojiItemChanged()
	{
	}

	private void OnEmojiItemSelected()
	{
	}

	private void OnClickRightBtn()
	{
	}

	private void OnClickLeftBtn()
	{
	}

	private void OnClickClose()
	{
		Close();
	}
}
