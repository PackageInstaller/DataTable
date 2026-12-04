using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeadSettingHeadCell : UIBaseNode
{
	protected class UIB_UIN_HeadSettingHeadCell
	{
		public ExImage icon { get; protected set; }

		public GameObject lockView { get; protected set; }

		public GameObject viewUsing { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<GameObject>("lockView", out var value2);
			lockView = value2;
			__binding.TryGetVariableValue<GameObject>("viewUsing", out var value3);
			viewUsing = value3;
		}
	}

	private CfgPlayerAvatar _cfgPlayerAvatar;

	protected UIB_UIN_HeadSettingHeadCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeadSettingHeadCell();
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
		_cfgPlayerAvatar = null;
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
	}

	public void Show(CfgPlayerAvatar cfgPlayerAvatar)
	{
		_cfgPlayerAvatar = cfgPlayerAvatar;
		SetImageSprite(ui.icon, cfgPlayerAvatar.Url_fullPath);
		ui.lockView.SetActive(!Singleton<PlayerModule>.Instance.PlayerAvatarIsUnlock(cfgPlayerAvatar.Id));
		ui.viewUsing.SetActive(cfgPlayerAvatar.Id == GameDataCenter.PlayerData.avatar);
	}

	private void OnPlayerInfoChanged(PlayerInfoKey key)
	{
		if (key == PlayerInfoKey.Avatar && _cfgPlayerAvatar != null)
		{
			ui.viewUsing.SetActive(_cfgPlayerAvatar.Id == GameDataCenter.PlayerData.avatar);
		}
	}
}
