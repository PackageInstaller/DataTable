using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageMultiApprove")]
public class PageMultiEnter : Page
{
	private LGridView m_PlayerList;

	private LButton m_RejectAll;

	private LButton M_AcceptAll;

	private LButton M_CloseAll;

	private GameObject G_Object;

	private TableComponent<CellMultiPlayerInfo> m_PlayerInfo;

	private List<TeamEnterData> m_Params = new List<TeamEnterData>();

	public override void Created()
	{
		InitUI();
		m_PlayerInfo = AddComponent<TableComponent<CellMultiPlayerInfo>>();
		m_RejectAll.onClick.AddListener(OnRejectAllClick);
		M_AcceptAll.onClick.AddListener(OnAcceptAllClick);
		M_CloseAll.onClick.AddListener(() =>
		{
			UIManager.Close("pageMultiApprove");
		});
	}

	public override void OnOpen()
	{
		RefreshList();
	}

	public override void Destroy()
	{
		m_PlayerList = null;
		base.Destroy();
	}

	private void InitUI()
	{
		m_PlayerList = bind.GetComponent<LGridView>("Content");
		m_RejectAll = bind.GetComponent<LButton>("RejectAll");
		M_AcceptAll = bind.GetComponent<LButton>("AcceptAll");
		M_CloseAll = bind.GetComponent<LButton>("CloseAll");
		G_Object = bind.GetComponent<RectTransform>("txt_un_title")?.gameObject;
	}

	private void RefreshList()
	{
		m_Params.Clear();
		StoreManager.GetStore<MultiTeamStore>().TryGetEnterData(ref m_Params);
		m_PlayerList.cellOnUseDelegate = OnPlayerListAddCell;
		m_PlayerList.totalCount = m_Params.Count;
		m_PlayerList.ReloadData();
		G_Object?.SetActive(m_Params.Count == 0);
		m_RejectAll?.gameObject.SetActive(m_Params.Count != 0);
		M_AcceptAll?.gameObject.SetActive(m_Params.Count != 0);
	}

	private void OnPlayerListAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellMultiPlayerInfo cellMultiPlayerInfo = m_PlayerInfo.Spawn(go, id);
		if (id >= 0 && id < m_Params.Count)
		{
			TeamEnterData enterData = m_Params.get_Item(id);
			if ((enterData.Suffix == 0 || enterData.Suffix == 172000) && (enterData.Prefix == 0 || enterData.Prefix == 171000))
			{
				cellMultiPlayerInfo.SetSigneBg(isShow: false);
			}
			else
			{
				cellMultiPlayerInfo.SetSigneBg(isShow: true);
			}
			cellMultiPlayerInfo.Init(enterData.Icon, enterData.PlayerName, enterData.AllTitle, enterData.level, () =>
			{
				StoreManager.GetStore<MultiTeamStore>().RemoveTeamData(enterData.PlayerId);
				RefreshList();
			}, () =>
			{
				StoreManager.GetStore<MultiTeamStore>().ReqApproveTeam(enterData.PlayerId);
				StoreManager.GetStore<MultiTeamStore>().RemoveTeamData(enterData.PlayerId);
				RefreshList();
			}, enterData.sprite);
		}
	}

	private void OnRejectAllClick()
	{
		StoreManager.GetStore<MultiTeamStore>().RemoveAllTeamEnterData();
		RefreshList();
	}

	private void OnAcceptAllClick()
	{
		int num = 3 - StoreManager.GetStore<MultiTeamStore>().GetTeamCount();
		foreach (TeamEnterData item in m_Params)
		{
			if (num <= 0)
			{
				break;
			}
			StoreManager.GetStore<MultiTeamStore>().ReqApproveTeam(item.PlayerId);
			StoreManager.GetStore<MultiTeamStore>().RemoveTeamData(item.PlayerId);
			num--;
		}
		RefreshList();
	}
}
