using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatBubbleCell : UIBaseNode
{
	protected class UIB_UIN_ChatBubbleCell
	{
		public GameObject lockObj { get; protected set; }

		public GameObject use { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("lockObj", out var value);
			lockObj = value;
			__binding.TryGetVariableValue<GameObject>("use", out var value2);
			use = value2;
		}
	}

	private Dictionary<string, GameObject> _chatFrameDict = new Dictionary<string, GameObject>();

	private int _frameLoadVersion;

	protected UIB_UIN_ChatBubbleCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatBubbleCell();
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
		_frameLoadVersion++;
		if (_chatFrameDict == null)
		{
			return;
		}
		foreach (KeyValuePair<string, GameObject> item in _chatFrameDict)
		{
			Object.Destroy(item.Value);
		}
		_chatFrameDict.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_frameLoadVersion++;
	}

	private async UniTaskVoid LoadFrame(CfgChatFrame cfg)
	{
		int loadVersion = ++_frameLoadVersion;
		foreach (GameObject value in _chatFrameDict.Values)
		{
			value.SetActive(value: false);
		}
		string chatFramePath = cfg.LeftPrefabName_fullPath;
		if (_chatFrameDict.ContainsKey(chatFramePath))
		{
			_chatFrameDict.get_Item(chatFramePath).transform.Find("Text").GetComponent<Text>().text = cfg.Name;
			_chatFrameDict.get_Item(chatFramePath).SetActive(value: true);
			return;
		}
		GameObject gameObject = await Singleton<ChatModule>.Instance.GetChatFrame(chatFramePath);
		if (loadVersion == _frameLoadVersion && isActive && !isDisposed && !(transform == null) && !(gameObject == null))
		{
			GameObject gameObject2 = Object.Instantiate(gameObject, transform);
			gameObject2.transform.Find("Text").GetComponent<Text>().text = cfg.Name;
			_chatFrameDict.set_Item(chatFramePath, gameObject2);
		}
	}

	public void SetData(CfgChatFrame cfg)
	{
		Show();
		LoadFrame(cfg).Forget();
		ui.lockObj.SetActive(!Singleton<ChatModule>.Instance.IsUnlockChatFrame(cfg.Id));
		if (GameDataCenter.PlayerData.chatFrame > 0)
		{
			ui.use.SetActive(cfg.Id == GameDataCenter.PlayerData.chatFrame);
		}
		else
		{
			ui.use.SetActive(cfg.Id == APIUIChat.DEFAULT_CHAT_FRAME);
		}
	}
}
