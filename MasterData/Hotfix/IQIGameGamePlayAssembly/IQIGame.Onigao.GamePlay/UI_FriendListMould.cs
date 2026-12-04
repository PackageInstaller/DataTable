using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UI_FriendListMould : UIBaseNode
{
	protected class UIB_UI_FriendListModule
	{
		public ExText name { get; protected set; }

		public ExText online { get; protected set; }

		public ExButton btnBlock { get; protected set; }

		public ExButton btnChat { get; protected set; }

		public ExButton btnRemarkName { get; protected set; }

		public ExButton btnDeleteFriend { get; protected set; }

		public ExImage userImage { get; protected set; }

		public ExText level { get; protected set; }

		public GameObject commonPlayerItem { get; protected set; }

		public RectTransform playerCoatOfArms { get; protected set; }

		public ExText txtBlock { get; protected set; }

		public ExText remark { get; protected set; }

		public GameObject onlineImage { get; protected set; }

		public ExButton button_head { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("name", out var value);
			name = value;
			__binding.TryGetVariableValue<ExText>("online", out var value2);
			online = value2;
			__binding.TryGetVariableValue<ExButton>("btnBlock", out var value3);
			btnBlock = value3;
			__binding.TryGetVariableValue<ExButton>("btnChat", out var value4);
			btnChat = value4;
			__binding.TryGetVariableValue<ExButton>("btnRemarkName", out var value5);
			btnRemarkName = value5;
			__binding.TryGetVariableValue<ExButton>("btnDeleteFriend", out var value6);
			btnDeleteFriend = value6;
			__binding.TryGetVariableValue<ExImage>("userImage", out var value7);
			userImage = value7;
			__binding.TryGetVariableValue<ExText>("level", out var value8);
			level = value8;
			__binding.TryGetVariableValue<GameObject>("commonPlayerItem", out var value9);
			commonPlayerItem = value9;
			__binding.TryGetVariableValue<RectTransform>("playerCoatOfArms", out var value10);
			playerCoatOfArms = value10;
			__binding.TryGetVariableValue<ExText>("txtBlock", out var value11);
			txtBlock = value11;
			__binding.TryGetVariableValue<ExText>("remark", out var value12);
			remark = value12;
			__binding.TryGetVariableValue<GameObject>("onlineImage", out var value13);
			onlineImage = value13;
			__binding.TryGetVariableValue<ExButton>("button_head", out var value14);
			button_head = value14;
		}
	}

	private UIN_CommonPlayerHead playerItem;

	private bool isBlocked;

	protected UIB_UI_FriendListModule ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public FriendPOD friendData { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UI_FriendListModule();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		playerItem = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnChat.AddClickEvent(OnClickChat);
		ui.btnDeleteFriend.AddClickEvent(OnClickDeleteFriend);
		ui.btnRemarkName.AddClickEvent(OnClickRemarkName);
		ui.btnBlock.AddClickEvent(OnClickBlock);
		ui.button_head.AddClickEvent(OnBtnHead);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(FriendPOD data)
	{
		friendData = data;
		ui.name.text = friendData.playerName;
		playerItem.SetData(friendData.avatar, friendData.avatarFrame, friendData.level);
		playerItem.Show();
		ui.remark.text = friendData.remark;
		ui.remark.SetLayoutDirty();
		if (Singleton<FriendModule>.Instance.IsBlocked(data.pid))
		{
			ui.txtBlock.text = "取消屏蔽";
			isBlocked = true;
		}
		else
		{
			ui.txtBlock.text = "屏蔽";
			isBlocked = false;
		}
		ExImage componentInChildren = ui.playerCoatOfArms.GetComponentInChildren<ExImage>();
		componentInChildren.enabled = friendData.title != 0;
		SetImageSprite(componentInChildren, (friendData.title != 0) ? TableCenter.playerCoatOfArms.Get(friendData.title).Prefab_fullPath : null);
		FriendModuleExtensions.SetOnline(ui.online, friendData);
		ui.onlineImage.SetActive(friendData.online);
	}

	private void OnClickRemarkName()
	{
		OpenUI<UIRemarkSet>(UD_RemarkSet.Create(friendData.id));
	}

	private void OnClickDeleteFriend()
	{
		long friendId = friendData.id;
		NoticeModule.ShowNotice(APIUIFriend.Notice_Delete_Player, () =>
		{
			List<long> ids = new List<long> { friendId };
			FriendModule.NetCore.CS_removeFriends(ids);
		});
	}

	private void OnClickChat()
	{
		PlayerSimplePOD targetPlayer = FriendModule.FormatByFriendPod(friendData);
		Singleton<ChatModule>.Instance.NewPrivateChat(targetPlayer);
		OpenUI<UIChat>(UD_UIChat.Create(friendData.pid));
	}

	private void OnClickBlock()
	{
		if (!isBlocked)
		{
			NoticeModule.ShowNotice(APIUIFriend.Notice_Block_Player, () =>
			{
				Singleton<FriendModule>.Instance.BlockPlayer(friendData.pid).Forget();
			});
		}
		else
		{
			RemoveBlackList().Forget();
		}
	}

	private async UniTask RemoveBlackList()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, FriendPOD> shieldListDatum in Singleton<FriendModule>.Instance.GetShieldListData())
		{
			if (shieldListDatum.Value.pid == friendData.pid)
			{
				list.Add(shieldListDatum.Value.id);
			}
		}
		if ((await FriendModule.NetCore.CS_removeBlacklist(list)).IsSuccess)
		{
			NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_Remove_Block);
		}
	}

	private void OnBtnHead()
	{
		if (friendData != null)
		{
			Singleton<PlayerProfileModule>.Instance.ViewPlayerProfile(friendData.gameServerId, friendData.pid).Forget();
		}
	}
}
