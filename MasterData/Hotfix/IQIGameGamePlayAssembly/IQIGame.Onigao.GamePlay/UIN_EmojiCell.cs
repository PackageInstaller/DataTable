using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EmojiCell : UIBaseNode
{
	protected class UIB_UIN_EmojiCell
	{
		public ExButton bteEmoji { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("bteEmoji", out var value);
			bteEmoji = value;
		}
	}

	private int _emojiId;

	private Action<int> _clickEmojiCallBack;

	private GameObject _emojiPrefab;

	private int _emojiLoadVersion;

	protected UIB_UIN_EmojiCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EmojiCell();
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
		_emojiLoadVersion++;
		_clickEmojiCallBack = null;
		ClearEmojiPrefab();
	}

	protected override void AddUGUIListener()
	{
		ui.bteEmoji.onClick.AddListener(OnClickEmoji);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_emojiLoadVersion++;
		_clickEmojiCallBack = null;
		ClearEmojiPrefab();
	}

	public void SetData(int emojiId, Action<int> onClick = null)
	{
		_clickEmojiCallBack = onClick;
		ui.bteEmoji.enabled = _clickEmojiCallBack != null;
		LoadPrefab(emojiId).Forget();
	}

	private async UniTaskVoid LoadPrefab(int emojiId)
	{
		int loadVersion = ++_emojiLoadVersion;
		if (emojiId == _emojiId && _emojiPrefab != null)
		{
			return;
		}
		CfgChatEmoji cfgChatEmoji = TableCenter.chatEmoji.Get(emojiId);
		if (cfgChatEmoji != null)
		{
			GameObject gameObject = await resLoader.LoadABAssetAwait<GameObject>(cfgChatEmoji.Url_fullPath);
			if (loadVersion == _emojiLoadVersion && !isDisposed && gameObject != null)
			{
				ClearEmojiPrefab();
				GameObject emojiPrefab = UnityEngine.Object.Instantiate(gameObject, transform);
				_emojiPrefab = emojiPrefab;
				_emojiId = emojiId;
			}
		}
	}

	private void OnClickEmoji()
	{
		_clickEmojiCallBack?.Invoke(_emojiId);
	}

	private void ClearEmojiPrefab()
	{
		if (_emojiPrefab != null)
		{
			UnityEngine.Object.Destroy(_emojiPrefab);
			_emojiPrefab = null;
		}
	}
}
