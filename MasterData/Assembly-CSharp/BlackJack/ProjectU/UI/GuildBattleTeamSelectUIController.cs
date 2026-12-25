using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleTeamSelectUIController : UIControllerBase
{
	private int m_maxTeamCount;

	private int m_selectIndex;

	private List<GuildExpeditionTeamInfo> m_teamInfoList = new List<GuildExpeditionTeamInfo>();

	private GuildBattleTeamSelectEditItemUIController m_editItemCtrl;

	private List<GuildBattleTeamSelectItemUIController> m_selectItemCtrlList = new List<GuildBattleTeamSelectItemUIController>();

	[AutoBind("./PresetTeamButton1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_editItem;

	[AutoBind("./PresetTeamButton2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamItem1;

	[AutoBind("./PresetTeamButton3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamItem2;

	[AutoBind("./PresetTeamButton4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamItem3;

	private IGuild Guild => PlayerContext.GamePlayer._0024oyd();

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int SelectedIndex => m_selectIndex;

	public event Action EventOnEditButtonClick;

	public event Action<int> EventOnSelectItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selectItemCtrlList.Clear();
		m_editItemCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleTeamSelectEditItemUIController>(m_editItem);
		m_editItemCtrl.SetButtonClickListener("m_editButton", OnEditButtonClick);
		m_selectItemCtrlList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleTeamSelectItemUIController>(m_teamItem1));
		m_selectItemCtrlList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleTeamSelectItemUIController>(m_teamItem2));
		m_selectItemCtrlList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleTeamSelectItemUIController>(m_teamItem3));
		foreach (GuildBattleTeamSelectItemUIController selectItemCtrl in m_selectItemCtrlList)
		{
			selectItemCtrl.EventOnClick += OnSelectItemClick;
		}
	}

	public void UpdatePanel(int p1 = -1)
	{
		m_teamInfoList = GetTeamList();
		if (p1 < 0 || p1 >= m_teamInfoList.Count)
		{
			int num = -1;
			int num2 = -1;
			for (int i = 0; i < m_teamInfoList.Count; i++)
			{
				if (num2 < 0 && m_teamInfoList.get_Item(i) != null && !m_teamInfoList.get_Item(i).ColdState && i < m_maxTeamCount)
				{
					num2 = i;
				}
				else if (num < 0 && m_teamInfoList.get_Item(i) == null && i < m_maxTeamCount)
				{
					num = i;
				}
			}
			m_selectIndex = ((num2 >= 0) ? num2 : ((num >= 0) ? num : 0));
		}
		else
		{
			m_selectIndex = p1;
		}
		RefreshList(m_selectIndex);
	}

	public GuildExpeditionTeamInfo GetSelectTeamInfo()
	{
		if (m_selectIndex < m_teamInfoList.Count && m_selectIndex >= 0)
		{
			return m_teamInfoList.get_Item(m_selectIndex);
		}
		return null;
	}

	private void RefreshList(int p1 = 0)
	{
		for (int i = 0; i < m_selectItemCtrlList.Count; i++)
		{
			m_selectItemCtrlList.get_Item(i).UpdateItem(p1, i, m_teamInfoList.get_Item(i), m_maxTeamCount);
		}
		m_editItemCtrl.UpdateItem((p1 < m_teamInfoList.Count && p1 >= 0) ? m_teamInfoList.get_Item(p1) : null);
	}

	private void OnEditButtonClick(UIControllerBase p1)
	{
		if (m_selectIndex >= 0 && m_selectIndex < m_teamInfoList.Count && EventOnEditButtonClick != null)
		{
			EventOnEditButtonClick();
		}
	}

	private void OnSelectItemClick(int p1)
	{
		m_selectIndex = p1;
		RefreshList(p1);
		if (EventOnSelectItemClick != null)
		{
			EventOnSelectItemClick(p1);
		}
	}

	private List<GuildExpeditionTeamInfo> GetTeamList()
	{
		List<GuildExpeditionTeamInfo> list = new List<GuildExpeditionTeamInfo>();
		for (int i = 0; i < Guild._0024McC(); i++)
		{
			list.Add(Guild.GetExpeditionTeam(i));
		}
		m_maxTeamCount = list.Count;
		if (m_selectItemCtrlList.Count > list.Count)
		{
			for (int j = 0; j < m_selectItemCtrlList.Count - m_teamInfoList.Count; j++)
			{
				list.Add(null);
			}
		}
		return list;
	}
}
