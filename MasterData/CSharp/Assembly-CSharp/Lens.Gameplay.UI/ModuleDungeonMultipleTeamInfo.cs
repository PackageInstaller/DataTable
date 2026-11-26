using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleDungeonMultipleTeamInfo : UIModule
{
	private const string TRAN_SELF_INFO = "tran_selfInfo";

	private const string LIST_TEAMMATE = "list_teammate";

	private RectTransform m_tranSelfInfo;

	private LList m_listTeammate;

	private const int FIRST_CELL_INTERVAL = 1265;

	private const int SECOND_CELL_INTERVAL = 400;

	private CellDungeonMultipleSettlementHead m_selfHead;

	private TableComponent<CellDungeonMultipleSettlementHead> m_teammateTable;

	private List<SettlementTeamMember> m_members;

	private TeamMatchStore m_store;

	private CancellationTokenSource m_cellAnimCts;

	private static readonly EInputKeyType[] s_ToggleLikeKeyTypes = new EInputKeyType[4]
	{
		EInputKeyType.EGamepadUI_DpadUp,
		EInputKeyType.EGamepadUI_DpadLeft,
		EInputKeyType.EGamepadUI_DpadRight,
		EInputKeyType.EGamepadUI_DpadDown
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranSelfInfo = bind.GetComponent<RectTransform>("tran_selfInfo");
		m_listTeammate = bind.GetComponent<LList>("list_teammate");
	}

	public override void Created()
	{
		m_selfHead = AddModule<CellDungeonMultipleSettlementHead, GameObject>(this, m_tranSelfInfo.gameObject);
		m_teammateTable = AddComponent<TableComponent<CellDungeonMultipleSettlementHead>>();
		m_store = StoreManager.GetStore<TeamMatchStore>();
		LList listTeammate = m_listTeammate;
		listTeammate.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTeammate.onAddHandler, new Action<GameObject, int, bool>(_OnHeadListAddCell));
		EventAdapter<TeamMatchEvents>.instance.RegisterEvent(TeamMatchEvents.MemberStayStateUpdate, _OnTeamMemberStateChange);
		_RefreshTeam();
	}

	public override void OnClose()
	{
		LList listTeammate = m_listTeammate;
		listTeammate.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTeammate.onAddHandler, new Action<GameObject, int, bool>(_OnHeadListAddCell));
		EventAdapter<TeamMatchEvents>.instance.UnregisterEvent(TeamMatchEvents.MemberStayStateUpdate, _OnTeamMemberStateChange);
		StoreManager.GetStore<TeamMatchStore>().ClearTeamMemberList();
		m_cellAnimCts?.Cancel();
		m_cellAnimCts?.Dispose();
		m_cellAnimCts = null;
		base.OnClose();
	}

	private void _RefreshTeam()
	{
		List<SettlementTeamMember> cachedMemberLists = m_store.GetCachedMemberLists();
		if (cachedMemberLists == null || cachedMemberLists.Count <= 0)
		{
			return;
		}
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (m_members == null)
		{
			m_members = new List<SettlementTeamMember>(2);
		}
		for (int i = 0; i < cachedMemberLists.Count; i++)
		{
			if (cachedMemberLists.get_Item(i).teamMember.pid == myPlayerId)
			{
				m_selfHead.SetData(cachedMemberLists.get_Item(i));
				m_selfHead.RegisterToggleLikeGamepadKey(s_ToggleLikeKeyTypes[0]);
			}
			else
			{
				m_members.Add(cachedMemberLists.get_Item(i));
			}
		}
		m_listTeammate.totalCount = m_members.Count;
		m_listTeammate.ReloadData();
	}

	private void _OnHeadListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_members.Count)
		{
			CellDungeonMultipleSettlementHead cellDungeonMultipleSettlementHead = m_teammateTable.Spawn(go, index);
			cellDungeonMultipleSettlementHead.SetData(m_members.get_Item(index));
			if (index < s_ToggleLikeKeyTypes.Length - 1)
			{
				cellDungeonMultipleSettlementHead.RegisterToggleLikeGamepadKey(s_ToggleLikeKeyTypes[index + 1]);
			}
			go.gameObject.SetActive(value: false);
		}
	}

	private void _OnTeamMemberStateChange(TeamMatchEvents events, VarList args)
	{
		uint num = args.GetUint(0);
		if (num == AzurWorld.playerMgr.myPlayerId)
		{
			return;
		}
		for (int i = 0; i < m_members.Count; i++)
		{
			if (m_members.get_Item(i).teamMember.pid == num)
			{
				m_teammateTable.GetCellByIndex(i).RefreshState();
				break;
			}
		}
	}

	public async UniTask _PlayCellAnim()
	{
		if (m_teammateTable.Count() > 0)
		{
			m_cellAnimCts?.Cancel();
			m_cellAnimCts?.Dispose();
			m_cellAnimCts = new CancellationTokenSource();
			await UniTask.Delay(1265, ignoreTimeScale: false, PlayerLoopTiming.Update, m_cellAnimCts.Token);
			m_teammateTable.GetCellByIndex(0).gameObject.SetActive(value: true);
			if (m_teammateTable.Count() > 1)
			{
				await UniTask.Delay(400, ignoreTimeScale: false, PlayerLoopTiming.Update, m_cellAnimCts.Token);
				m_teammateTable.GetCellByIndex(1).gameObject.SetActive(value: true);
			}
		}
	}
}
