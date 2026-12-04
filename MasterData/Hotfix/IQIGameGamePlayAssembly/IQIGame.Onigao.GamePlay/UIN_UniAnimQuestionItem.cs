using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_UniAnimQuestionItem : UIBaseNode
{
	protected class UIB_UIN_UniAnimQuestionItem
	{
		public ExText text { get; protected set; }

		public ExButton button { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
		}
	}

	private Action<int> _onClick;

	private int _index;

	protected UIB_UIN_UniAnimQuestionItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_UniAnimQuestionItem();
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
		ui.button.onClick.AddListener(OnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetQuestion(string question, int index, Action<int> onClick)
	{
		ui.text.text = question;
		_index = index;
		_onClick = onClick;
	}

	private void OnClick()
	{
		_onClick?.Invoke(_index);
	}
}
