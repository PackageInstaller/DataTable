using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MemoryChapterItem : UIBaseNode
{
	protected class UIB_UIN_MomeryChapterItem
	{
		public ExText text { get; protected set; }

		public ExButton button { get; protected set; }

		public DynamicRedDotComponent redDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("redDot", out var value3);
			redDot = value3;
		}
	}

	private int _index;

	private Action<int> _onSelected;

	protected UIB_UIN_MomeryChapterItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MomeryChapterItem();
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
		ui.button.onClick.AddListener(OnClickItem);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void ShowChapterItem(UIGirlMemory.ChapterData chapter, int index, Action<int> onSelected)
	{
		ui.text.text = chapter.cfg.Order;
		_onSelected = onSelected;
		_index = index;
		ui.redDot.Refresh(RedDotId.GirlMemoryChapter, chapter.cid);
	}

	private void OnClickItem()
	{
		_onSelected?.Invoke(_index);
	}
}
