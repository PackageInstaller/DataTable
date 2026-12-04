using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIQuickPlayerInfo : UIBaseWindow
{
	protected class UIB_UIQuickPlayerInfo
	{
		public GameObject commonPlayerHead { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_ID { get; protected set; }

		public ExButton btnFriend { get; protected set; }

		public ExButton btnInfo { get; protected set; }

		public ExButton btnBlack { get; protected set; }

		public ExButton btnReport { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExButton btnChat { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value);
			commonPlayerHead = value;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value2);
			text_Name = value2;
			__binding.TryGetVariableValue<ExText>("text_ID", out var value3);
			text_ID = value3;
			__binding.TryGetVariableValue<ExButton>("btnFriend", out var value4);
			btnFriend = value4;
			__binding.TryGetVariableValue<ExButton>("btnInfo", out var value5);
			btnInfo = value5;
			__binding.TryGetVariableValue<ExButton>("btnBlack", out var value6);
			btnBlack = value6;
			__binding.TryGetVariableValue<ExButton>("btnReport", out var value7);
			btnReport = value7;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value8);
			btnClose = value8;
			__binding.TryGetVariableValue<ExButton>("btnChat", out var value9);
			btnChat = value9;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIQuickPlayerInfo",
		parentPath = "UIChat/Chat",
		layer = EUILayer.Pop
	};

	private PlayerSimplePOD _playerSimplePOD;

	private UIN_CommonPlayerHead _commonPlayerHead;

	private SChatPOD _currentChatPod;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIQuickPlayerInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIQuickPlayerInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_commonPlayerHead = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_QuickPlayerInfo uD_QuickPlayerInfo)
		{
			_currentChatPod = uD_QuickPlayerInfo.chatPod;
			SetData(uD_QuickPlayerInfo.chatPod.sender);
		}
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
		ui.btnFriend.onClick.AddListener(OnClickFriend);
		ui.btnInfo.onClick.AddListener(OnClickInfo);
		ui.btnBlack.onClick.AddListener(OnClickBlack);
		ui.btnReport.onClick.AddListener(OnClickReport);
		ui.btnClose.onClick.AddListener(OnClickClose);
		ui.btnChat.onClick.AddListener(OnClickChat);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetData(PlayerSimplePOD playerSimplePOD)
	{
		_playerSimplePOD = playerSimplePOD;
		ui.text_Name.text = playerSimplePOD.playerName;
		ui.text_ID.text = $"编号:{playerSimplePOD.guid}";
		_commonPlayerHead.SetData(playerSimplePOD.avatar, playerSimplePOD.avatarFrame, playerSimplePOD.level);
		ui.btnFriend.SetActive(!Singleton<FriendModule>.Instance.IsFriend(playerSimplePOD.pid));
		ui.btnBlack.SetActive(!Singleton<FriendModule>.Instance.IsBlocked(playerSimplePOD.pid));
		ui.btnChat.SetActive(!Singleton<FriendModule>.Instance.IsBlocked(playerSimplePOD.pid) && Singleton<FriendModule>.Instance.IsFriend(playerSimplePOD.pid));
	}

	private async UniTaskVoid AddFriend()
	{
		List<long> pids = new List<long>(1) { _playerSimplePOD.pid };
		if (await Singleton<FriendModule>.Instance.AddFriend(pids))
		{
			Close();
		}
	}

	private async UniTaskVoid BlockPlayer()
	{
		if (await Singleton<FriendModule>.Instance.BlockPlayer(_playerSimplePOD.pid))
		{
			Close();
		}
	}

	private void OnClickFriend()
	{
		if (Singleton<FriendModule>.Instance.IsBlocked(_playerSimplePOD.pid))
		{
			NoticeModule.ShowNotice(APIUIFriend.Notice_Add_Block_Player);
		}
		else
		{
			AddFriend().Forget();
		}
	}

	private void OnClickChat()
	{
		Close();
		PlayerSimplePOD playerSimplePOD = _playerSimplePOD.Clone();
		Singleton<ChatModule>.Instance.NewPrivateChat(playerSimplePOD);
		OpenUI<UIChat>(UD_UIChat.Create(playerSimplePOD.pid));
	}

	private void OnClickInfo()
	{
	}

	private void OnClickBlack()
	{
		NoticeModule.ShowNotice(APIUIFriend.Notice_Block_Player, () =>
		{
			BlockPlayer().Forget();
		});
	}

	private void OnClickReport()
	{
		Close();
		OpenUI<UIPlayerAccusation>(UD_PlayerAccusation.Create(_currentChatPod));
	}

	private void OnClickClose()
	{
		Close();
	}
}
