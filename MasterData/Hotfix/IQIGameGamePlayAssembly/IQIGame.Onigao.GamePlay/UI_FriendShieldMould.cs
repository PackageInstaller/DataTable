using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UI_FriendShieldMould : UIBaseNode
{
	protected class UIB_UI_FriendShieldModule
	{
		public ExText name { get; protected set; }

		public ExText online { get; protected set; }

		public ExButton btnMoveAway { get; protected set; }

		public GameObject commonPlayerItem { get; protected set; }

		public RectTransform playerCoatOfArms { get; protected set; }

		public GameObject onlineImage { get; protected set; }

		public ExButton button_head { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("name", out var value);
			name = value;
			__binding.TryGetVariableValue<ExText>("online", out var value2);
			online = value2;
			__binding.TryGetVariableValue<ExButton>("btnMoveAway", out var value3);
			btnMoveAway = value3;
			__binding.TryGetVariableValue<GameObject>("commonPlayerItem", out var value4);
			commonPlayerItem = value4;
			__binding.TryGetVariableValue<RectTransform>("playerCoatOfArms", out var value5);
			playerCoatOfArms = value5;
			__binding.TryGetVariableValue<GameObject>("onlineImage", out var value6);
			onlineImage = value6;
			__binding.TryGetVariableValue<ExButton>("button_head", out var value7);
			button_head = value7;
		}
	}

	private UIN_CommonPlayerHead playerItem;

	protected UIB_UI_FriendShieldModule ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public FriendPOD friendData { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UI_FriendShieldModule();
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
		ui.btnMoveAway.AddClickEvent(OnClickMoveAway);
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
		ExImage componentInChildren = ui.playerCoatOfArms.GetComponentInChildren<ExImage>();
		componentInChildren.enabled = friendData.title != 0;
		SetImageSprite(componentInChildren, (friendData.title != 0) ? TableCenter.playerCoatOfArms.Get(friendData.title).Prefab_fullPath : null);
		FriendModuleExtensions.SetOnline(ui.online, friendData);
		ui.onlineImage.SetActive(friendData.online);
	}

	private void OnClickMoveAway()
	{
		RemoveBlackList().Forget();
	}

	private async UniTask RemoveBlackList()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, FriendPOD> shieldListDatum in Singleton<FriendModule>.Instance.GetShieldListData())
		{
			if (shieldListDatum.Value.pid == friendData.pid && shieldListDatum.Value.gameServerId == friendData.gameServerId)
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
