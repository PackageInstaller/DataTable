using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeadSettingFrameCell : UIBaseNode
{
	protected class UIB_UIN_HeadSettingFrameCell
	{
		public RectTransform frameNode { get; protected set; }

		public GameObject lockView { get; protected set; }

		public GameObject viewUsing { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("frameNode", out var value);
			frameNode = value;
			__binding.TryGetVariableValue<GameObject>("lockView", out var value2);
			lockView = value2;
			__binding.TryGetVariableValue<GameObject>("viewUsing", out var value3);
			viewUsing = value3;
		}
	}

	private GameObject _frameObj;

	private int _cid;

	protected UIB_UIN_HeadSettingFrameCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public GameObject frameObj => _frameObj;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeadSettingFrameCell();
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
		uiMsgDispatcher.AddListener<PlayerInfoKey>(MsgEventType.PlayerInfoChanged, OnPlayerInfoChanged);
	}

	protected override void OnDispose()
	{
		if (_frameObj != null)
		{
			Object.Destroy(_frameObj);
			_frameObj = null;
		}
	}

	public void Show(CfgPlayerAvatarFrame cfgPlayerAvatarFrame)
	{
		ui.lockView.SetActive(!GameDataCenter.PlayerData.unlockAvatarFrames.Contains(cfgPlayerAvatarFrame.Id));
		if (_cid != cfgPlayerAvatarFrame.Id)
		{
			_cid = cfgPlayerAvatarFrame.Id;
			if (_frameObj != null)
			{
				Object.Destroy(_frameObj);
				_frameObj = null;
			}
			ui.viewUsing.SetActive(cfgPlayerAvatarFrame.Id == GameDataCenter.PlayerData.avatarFrame);
			string prefab_fullPath = cfgPlayerAvatarFrame.Prefab_fullPath;
			GameObject original = resLoader.LoadABAsset<GameObject>(prefab_fullPath);
			_frameObj = Object.Instantiate(original);
			_frameObj.transform.SetParent(ui.frameNode, worldPositionStays: false);
		}
	}

	private void OnPlayerInfoChanged(PlayerInfoKey key)
	{
		if (key == PlayerInfoKey.AvatarFrame)
		{
			CfgPlayerAvatarFrame cfgPlayerAvatarFrame = TableCenter.playerAvatarFrame.Get(_cid);
			ui.viewUsing.SetActive(cfgPlayerAvatarFrame.Id == GameDataCenter.PlayerData.avatarFrame);
		}
	}
}
