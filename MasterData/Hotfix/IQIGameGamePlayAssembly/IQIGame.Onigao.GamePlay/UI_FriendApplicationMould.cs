using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UI_FriendApplicationMould : UIBaseNode
{
	protected class UIB_UI_FriendApplicationModule
	{
		public ExText name { get; protected set; }

		public ExText online { get; protected set; }

		public ExButton btnAccept { get; protected set; }

		public ExButton btnRefuse { get; protected set; }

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
			__binding.TryGetVariableValue<ExButton>("btnAccept", out var value3);
			btnAccept = value3;
			__binding.TryGetVariableValue<ExButton>("btnRefuse", out var value4);
			btnRefuse = value4;
			__binding.TryGetVariableValue<GameObject>("commonPlayerItem", out var value5);
			commonPlayerItem = value5;
			__binding.TryGetVariableValue<RectTransform>("playerCoatOfArms", out var value6);
			playerCoatOfArms = value6;
			__binding.TryGetVariableValue<GameObject>("onlineImage", out var value7);
			onlineImage = value7;
			__binding.TryGetVariableValue<ExButton>("button_head", out var value8);
			button_head = value8;
		}
	}

	private UIN_CommonPlayerHead playerItem;

	protected UIB_UI_FriendApplicationModule ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public FriendPOD friendData { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UI_FriendApplicationModule();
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
		ui.btnAccept.AddClickEvent(OnClickAccept);
		ui.btnRefuse.AddClickEvent(OnClickRefuse);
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

	private void OnClickRefuse()
	{
		List<long> list = new List<long>();
		list.Add(friendData.id);
		FriendModule.NetCore.CS_dealWithApply(list, allow: false);
	}

	private void OnClickAccept()
	{
		Accept().Forget();
	}

	private async UniTask Accept()
	{
		if (Singleton<FriendModule>.Instance.GetFriendListData().Count >= TableCenter.global.FriendParam.get_Item(0))
		{
			NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_Friend_Count_Full);
			return;
		}
		List<long> list = new List<long>();
		list.Add(friendData.id);
		CNetCentralFriend.DealWithApplyResultData dealWithApplyResultData = await FriendModule.NetCore.CS_dealWithApply(list, allow: true);
		if (dealWithApplyResultData.IsFail && dealWithApplyResultData.code == 18005)
		{
			NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_OtherFriend_Full);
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
