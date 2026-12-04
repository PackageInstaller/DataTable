using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatBar : UIBaseNode
{
	protected class UIB_UIN_ChatBar
	{
		public ExText msg { get; protected set; }

		public ExButton button { get; protected set; }

		public GameObject privateChannel { get; protected set; }

		public GameObject worldChannel { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("msg", out var value);
			msg = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
			__binding.TryGetVariableValue<GameObject>("privateChannel", out var value3);
			privateChannel = value3;
			__binding.TryGetVariableValue<GameObject>("worldChannel", out var value4);
			worldChannel = value4;
		}
	}

	protected UIB_UIN_ChatBar ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatBar();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		InitShow();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnClickChatBtn);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.ChatNewestMsgRefresh, InitShow);
	}

	protected override void OnDispose()
	{
	}

	private void InitShow()
	{
		SChatPOD newestChat = Singleton<ChatModule>.Instance.GetNewestChat();
		if (newestChat != null)
		{
			ui.privateChannel.SetActive(newestChat.targetId > 0);
			ui.worldChannel.SetActive(newestChat.targetId <= 0);
			ui.msg.text = ((newestChat.type == ChatType.TEXT) ? (newestChat.sender.playerName + ":" + newestChat.content) : (newestChat.sender.playerName + ":" + APIUIChat.GetEmojiShowText()));
		}
		else
		{
			ui.privateChannel.SetActive(value: false);
			ui.worldChannel.SetActive(value: false);
			ui.msg.text = string.Empty;
		}
	}

	private void OnClickChatBtn()
	{
		SChatPOD newestChat = Singleton<ChatModule>.Instance.GetNewestChat();
		if (newestChat == null)
		{
			OpenUI<UIChat>();
			return;
		}
		long pid = newestChat.targetId;
		if (newestChat.targetId == GameDataCenter.PlayerData.pid)
		{
			pid = newestChat.sender.pid;
		}
		OpenUI<UIChat>(UD_UIChat.Create(pid));
		Singleton<ChatModule>.Instance.ResetNewestChat();
	}
}
