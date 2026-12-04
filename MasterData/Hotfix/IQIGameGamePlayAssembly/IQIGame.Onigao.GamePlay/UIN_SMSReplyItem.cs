using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSReplyItem : UIBaseNode
{
	protected class UIB_UIN_SMSReplyItem
	{
		public ExButton mould { get; protected set; }

		public ExText text_World { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("mould", out var value);
			mould = value;
			__binding.TryGetVariableValue<ExText>("text_World", out var value2);
			text_World = value2;
		}
	}

	private int _index;

	private Action<int> _onClick;

	protected UIB_UIN_SMSReplyItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSReplyItem();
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
		ui.mould.onClick.AddListener(OnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(string content, int index, Action<int> onClick)
	{
		if (GameDataCenter.PlayerData != null)
		{
			content = content.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
		}
		ui.text_World.text = content;
		_index = index;
		_onClick = onClick;
	}

	private void OnClick()
	{
		_onClick?.Invoke(_index);
	}
}
