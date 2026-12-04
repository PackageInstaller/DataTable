using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class BanPickPlayerListItemView : AUIItemView
{
	[SerializeField]
	private UIList_New scrollAllyRoles;

	[SerializeField]
	private UIList_New scrollOpponentRoles;

	private ModelBanPick _modelBanPick;

	private List<bool> _allyRolesData;

	private List<bool> _opponentRolesData;

	protected override void OnInit()
	{
		_modelBanPick = ModelFacade4Lobby.GetModel<ModelBanPick>();
		_allyRolesData = CollectionPool<List<bool>, bool>.Get();
		for (int i = 0; i < _modelBanPick.GetAllyPlayerAmount(); i++)
		{
			_allyRolesData.Add(item: true);
		}
		scrollAllyRoles.Init();
		for (int j = 0; j < _modelBanPick.GetAllyPlayerAmount(); j++)
		{
			scrollAllyRoles.AddListItem();
		}
		_opponentRolesData = CollectionPool<List<bool>, bool>.Get();
		for (int k = 0; k < _modelBanPick.GetOpponentPlayerAmount(); k++)
		{
			_opponentRolesData.Add(item: false);
		}
		scrollOpponentRoles.Init();
		if (!_modelBanPick.GetIsPVE())
		{
			for (int l = 0; l < _modelBanPick.GetOpponentPlayerAmount(); l++)
			{
				scrollOpponentRoles.AddListItem();
			}
		}
		Signals.Get<BanPickOnAllyRoleSelectionChangedSignal>().AddListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().AddListener(OnAllyPickRoleConfirmed);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().AddListener(OnAllyPickRoleCanceled);
		Signals.Get<NotifyTeamChatMsg>().AddListener(OnNotifyTeamChatMsg);
	}

	protected override void OnClear()
	{
		if (_allyRolesData != null)
		{
			_allyRolesData.Clear();
			CollectionPool<List<bool>, bool>.Release(_allyRolesData);
			_allyRolesData = null;
		}
		if (_opponentRolesData != null)
		{
			_opponentRolesData.Clear();
			CollectionPool<List<bool>, bool>.Release(_opponentRolesData);
			_opponentRolesData = null;
		}
		scrollAllyRoles.Clear();
		scrollOpponentRoles.Clear();
		_modelBanPick = null;
		Signals.Get<BanPickOnAllyRoleSelectionChangedSignal>().RemoveListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().RemoveListener(OnAllyPickRoleConfirmed);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().RemoveListener(OnAllyPickRoleCanceled);
		Signals.Get<NotifyTeamChatMsg>().RemoveListener(OnNotifyTeamChatMsg);
	}

	public void Show()
	{
		UIUtils.SetActive(gameObject, flag: true);
		UpdateCells();
		PlayFadeInAnim();
		StartCoroutine(PlayCellsInitAnim());
	}

	public void Hide()
	{
		UIUtils.SetActive(gameObject, flag: false);
	}

	private IEnumerator PlayCellsInitAnim()
	{
		yield return new WaitForSeconds(0.1f);
		List<GameObject> allyChildList = scrollAllyRoles.GetChildList();
		List<GameObject> opponentChildList = scrollOpponentRoles.GetChildList();
		int maxCount = Mathf.Max(allyChildList.Count, opponentChildList.Count);
		for (int i = 0; i < maxCount; i++)
		{
			if (allyChildList.Count > i)
			{
				allyChildList.get_Item(i).GetComponent<BanPickPlayerListItem>().PlayInitAnim(isAlly: true);
			}
			if (opponentChildList.Count > i)
			{
				opponentChildList.get_Item(i).GetComponent<BanPickPlayerListItem>().PlayInitAnim(isAlly: false);
			}
			yield return new WaitForSeconds(0.05f);
		}
	}

	private void UpdateCells()
	{
		List<GameObject> childList = scrollAllyRoles.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			BanPickPlayerListItem component = childList.get_Item(i).GetComponent<BanPickPlayerListItem>();
			component.UpdateCell(isAlly: true, i);
			component.PrepareInitAnim(isAlly: true);
		}
		List<GameObject> childList2 = scrollOpponentRoles.GetChildList();
		for (int j = 0; j < childList2.Count; j++)
		{
			BanPickPlayerListItem component2 = childList2.get_Item(j).GetComponent<BanPickPlayerListItem>();
			component2.UpdateCell(isAlly: false, j);
			component2.PrepareInitAnim(isAlly: false);
		}
	}

	private void UpdateAllyCellByUid(uint playerUid, bool playSelectingAnim, bool playSelectedAnim)
	{
		int num = -1;
		for (int i = 0; i < _modelBanPick.GetAllyPlayerAmount(); i++)
		{
			if (_modelBanPick.GetAllyPlayerData(i).PlayerInfo.UserId == playerUid)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			BanPickPlayerListItem component = scrollAllyRoles.GetItemByIndex(num).GetComponent<BanPickPlayerListItem>();
			component.UpdateCell(isAlly: true, num);
			if (playSelectedAnim)
			{
				component.PlaySelectedAnim();
			}
			else if (playSelectingAnim)
			{
				component.PlaySelectingAnim();
			}
		}
	}

	private void OnAllyRoleSelectionChanged(uint playerUid)
	{
		UpdateAllyCellByUid(playerUid, playSelectingAnim: false, playSelectedAnim: false);
	}

	private void OnAllyPickRoleConfirmed(uint playerUid)
	{
		UpdateAllyCellByUid(playerUid, playSelectingAnim: false, playSelectedAnim: true);
	}

	private void OnAllyPickRoleCanceled(uint playerUid)
	{
		UpdateAllyCellByUid(playerUid, playSelectingAnim: true, playSelectedAnim: false);
	}

	private void OnNotifyTeamChatMsg(uint playerUid, short msgType, int cfgId, string content)
	{
		int num = -1;
		for (int i = 0; i < _modelBanPick.GetAllyPlayerAmount(); i++)
		{
			if (_modelBanPick.GetAllyPlayerData(i).PlayerInfo.UserId == playerUid)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			scrollAllyRoles.GetItemByIndex(num).GetComponent<BanPickPlayerListItem>().PlayChatAnim(msgType, cfgId, content);
		}
	}
}
