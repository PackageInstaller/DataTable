using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UI_FriendSearchMould : UIBaseNode
{
	protected class UIB_UI_FriendSearchModule
	{
		public ExText name { get; protected set; }

		public ExText online { get; protected set; }

		public ExButton btnApplicate { get; protected set; }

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
			__binding.TryGetVariableValue<ExButton>("btnApplicate", out var value3);
			btnApplicate = value3;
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

	protected UIB_UI_FriendSearchModule ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public FriendPOD friendData { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UI_FriendSearchModule();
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
		ui.btnApplicate.AddClickEvent(() =>
		{
			if (Singleton<FriendModule>.Instance.IsBlocked(friendData.id))
			{
				NoticeModule.ShowNotice(APIUIFriend.Notice_Add_Block_Player);
			}
			else
			{
				OnClickApply().Forget();
			}
		});
		ui.button_head.AddClickEvent(OnBtnHead);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private async UniTaskVoid OnClickApply()
	{
		List<long> list = new List<long>();
		list.Add(friendData.id);
		if (await Singleton<FriendModule>.Instance.AddFriend(list))
		{
			Singleton<FriendModule>.Instance.DeleteSearchListData(friendData.id);
		}
	}

	public void Show(FriendPOD friendData)
	{
		this.friendData = friendData;
		ui.name.text = this.friendData.playerName;
		playerItem.SetData(this.friendData.avatar, this.friendData.avatarFrame, this.friendData.level);
		playerItem.Show();
		ExImage componentInChildren = ui.playerCoatOfArms.GetComponentInChildren<ExImage>();
		componentInChildren.enabled = friendData.title != 0;
		SetImageSprite(componentInChildren, (friendData.title != 0) ? TableCenter.playerCoatOfArms.Get(friendData.title).Prefab_fullPath : null);
		FriendModuleExtensions.SetOnline(ui.online, this.friendData);
		ui.onlineImage.SetActive(this.friendData.online);
	}

	private void OnBtnHead()
	{
		if (friendData != null)
		{
			Singleton<PlayerProfileModule>.Instance.ViewPlayerProfile(friendData.gameServerId, friendData.pid).Forget();
		}
	}
}
