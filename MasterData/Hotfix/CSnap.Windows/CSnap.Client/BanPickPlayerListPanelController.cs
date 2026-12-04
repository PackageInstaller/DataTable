using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class BanPickPlayerListPanelController : AUIItemView
{
	private MonoBanPickPlayerListPanelController monoData;

	private int _currentWeaponType = -1;

	private ModelBanPick _modelBanPick;

	private List<bool> _allyRolesData;

	private List<bool> _opponentRolesData;

	private Dictionary<uint, TeamChatBubbleItem> _chatBubbleUiDict = new Dictionary<uint, TeamChatBubbleItem>();

	protected override void OnOpen()
	{
		_modelBanPick = ModelFacade4Lobby.GetModel<ModelBanPick>();
		_allyRolesData = CollectionPool<List<bool>, bool>.Get();
		for (int i = 0; i < _modelBanPick.GetAllyPlayerAmount(); i++)
		{
			_allyRolesData.Add(item: true);
		}
		monoData.scrollAllyRoles.InitScrollView();
		monoData.scrollAllyRoles.UpdateScrollView(_allyRolesData);
		_opponentRolesData = CollectionPool<List<bool>, bool>.Get();
		for (int j = 0; j < _modelBanPick.GetOpponentPlayerAmount(); j++)
		{
			_opponentRolesData.Add(item: false);
		}
		monoData.scrollOpponentRoles.InitScrollView();
		monoData.scrollOpponentRoles.UpdateScrollView(_opponentRolesData);
	}

	protected override void OnClose()
	{
		_allyRolesData.Clear();
		CollectionPool<List<bool>, bool>.Release(_allyRolesData);
		_allyRolesData = null;
		_opponentRolesData.Clear();
		CollectionPool<List<bool>, bool>.Release(_opponentRolesData);
		_opponentRolesData = null;
		_currentWeaponType = -1;
		_modelBanPick = null;
		_chatBubbleUiDict.Clear();
	}

	protected override void OnShow()
	{
		Signals.Get<BanPickOnAllyRoleSelectionChangedSignal>().AddListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().AddListener(OnAllyPickRoleConfirmed);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().AddListener(OnAllyPickRoleCanceled);
		Signals.Get<NotifyTeamChatMsg>().AddListener(OnNotifyTeamChatMsg);
	}

	protected override void OnHide()
	{
		Signals.Get<BanPickOnAllyRoleSelectionChangedSignal>().RemoveListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().RemoveListener(OnAllyPickRoleConfirmed);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().RemoveListener(OnAllyPickRoleCanceled);
		Signals.Get<NotifyTeamChatMsg>().RemoveListener(OnNotifyTeamChatMsg);
	}

	private void OnAllyRoleSelectionChanged(uint playerUid)
	{
		monoData.scrollAllyRoles.UpdateData();
	}

	private void OnAllyPickRoleConfirmed(uint playerUid)
	{
		monoData.scrollAllyRoles.UpdateData();
	}

	private void OnAllyPickRoleCanceled(uint playerUid)
	{
		monoData.scrollAllyRoles.UpdateData();
	}

	private void OnNotifyTeamChatMsg(uint playerUid, short msgType, int cfgId, string content)
	{
		if (!_chatBubbleUiDict.TryGetValue(playerUid, out var value))
		{
			value = monoData.listChatBubbles.AddListItem().GetComponent<TeamChatBubbleItem>();
			value.OnTimerOver = OnChatBubbleDisappear;
			int num = _modelBanPick.FindPlayerIndex(playerUid);
			if (num > 0)
			{
				Vector3 position = monoData.scrollAllyRoles.GetItem(num).GetComponent<RectTransform>().position;
				value.GetComponent<RectTransform>().position = position;
			}
			_chatBubbleUiDict.set_Item(playerUid, value);
		}
		value.SetData(playerUid, msgType, cfgId, content);
	}

	private void OnChatBubbleDisappear(uint playerUid)
	{
		TeamChatBubbleItem teamChatBubbleItem = _chatBubbleUiDict.get_Item(playerUid);
		_chatBubbleUiDict.Remove(playerUid);
		monoData.listChatBubbles.IdleItem(teamChatBubbleItem.gameObject);
	}
}
