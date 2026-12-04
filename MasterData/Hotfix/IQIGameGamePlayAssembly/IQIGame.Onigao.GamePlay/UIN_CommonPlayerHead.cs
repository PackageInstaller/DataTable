using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonPlayerHead : UIBaseNode
{
	protected class UIB_UIN_CommonPlayerItem
	{
		public ExImage playerIMG { get; protected set; }

		public ExText txtLevel { get; protected set; }

		public GameObject level { get; protected set; }

		public Transform playerAvatarFrame { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("playerIMG", out var value);
			playerIMG = value;
			__binding.TryGetVariableValue<ExText>("txtLevel", out var value2);
			txtLevel = value2;
			__binding.TryGetVariableValue<GameObject>("level", out var value3);
			level = value3;
			__binding.TryGetVariableValue<Transform>("playerAvatarFrame", out var value4);
			playerAvatarFrame = value4;
		}
	}

	private int lastShowAvatarFrame;

	private GameObject frameObj;

	private int _avatarFrameVersion;

	private bool _isLoadingAvatarFrame;

	protected UIB_UIN_CommonPlayerItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonPlayerItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		RefreshAvatarFrame(lastShowAvatarFrame).Forget();
	}

	protected override void OnHide()
	{
		_avatarFrameVersion++;
		_isLoadingAvatarFrame = false;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_avatarFrameVersion++;
		_isLoadingAvatarFrame = false;
		ClearAvatarFrame();
		lastShowAvatarFrame = 0;
	}

	public void RefreshCurPlayer()
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		SetData(playerData.avatar, playerData.avatarFrame, playerData.level);
	}

	public void SetData(int avatar, int avatarFrame, int level)
	{
		SetImageSprite(ui.playerIMG, TableCenter.playerAvatar.Get(avatar).Url_fullPath);
		ui.txtLevel.text = level.ToString();
		RefreshAvatarFrame(avatarFrame).Forget();
	}

	private async UniTask RefreshAvatarFrame(int avatarFrame)
	{
		if (isDisposed || (avatarFrame == lastShowAvatarFrame && (_isLoadingAvatarFrame || frameObj != null || avatarFrame <= 0)))
		{
			return;
		}
		int version = ++_avatarFrameVersion;
		lastShowAvatarFrame = avatarFrame;
		ClearAvatarFrame();
		_isLoadingAvatarFrame = avatarFrame > 0;
		if (avatarFrame <= 0)
		{
			return;
		}
		try
		{
			string prefab_fullPath = TableCenter.playerAvatarFrame.Get(avatarFrame).Prefab_fullPath;
			GameObject gameObject = await resLoader.LoadABAssetAwait<GameObject>(prefab_fullPath);
			if (version == _avatarFrameVersion && !isDisposed && !(gameObject == null))
			{
				frameObj = UnityEngine.Object.Instantiate(gameObject, ui.playerAvatarFrame, worldPositionStays: false);
			}
		}
		catch (Exception e)
		{
			if (version == _avatarFrameVersion)
			{
				LogGame.LogException(e);
			}
		}
		finally
		{
			if (version == _avatarFrameVersion)
			{
				_isLoadingAvatarFrame = false;
			}
		}
	}

	private void ClearAvatarFrame()
	{
		if (frameObj != null)
		{
			UnityEngine.Object.Destroy(frameObj);
			frameObj = null;
		}
	}

	public void ShowLevel(bool show)
	{
		ui.level.SetActive(show);
	}
}
