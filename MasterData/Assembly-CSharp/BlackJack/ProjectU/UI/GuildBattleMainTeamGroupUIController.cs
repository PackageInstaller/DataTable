using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainTeamGroupUIController : MonoBehaviour
{
	public List<GuildBattleMainTeamIconUIController> m_iconCtrls = new List<GuildBattleMainTeamIconUIController>();

	public event Action<GuildExpeditionTeamInfo, bool, int> EventOnTeamIconClick;

	public void Init(List<Transform> p1)
	{
		m_iconCtrls.Clear();
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			Transform transform = p1.get_Item(i);
			if (null != transform)
			{
				m_iconCtrls.Add(transform.gameObject.AddComponent<GuildBattleMainTeamIconUIController>());
			}
		}
	}

	public void UpdateView(List<GuildExpeditionTeamInfo> p1, int p2)
	{
		bool flag = GuildBattleMainUIUtil.isAfterMatch();
		transform.SetActiveSafely(flag);
		if (flag)
		{
			int num = Mathf.Min(p1?.Count ?? 0, m_iconCtrls.Count);
			for (int i = 0; i < num; i++)
			{
				m_iconCtrls.get_Item(i).UpdateView(p1.get_Item(i), i >= p2, OnTeamIconClick, i);
			}
		}
	}

	private void OnTeamIconClick(GuildExpeditionTeamInfo p1, bool p2, int p3)
	{
		int count = m_iconCtrls.Count;
		for (int i = 0; i < count; i++)
		{
			GuildBattleMainTeamIconUIController guildBattleMainTeamIconUIController = m_iconCtrls.get_Item(i);
			guildBattleMainTeamIconUIController.m_selectCtrl.SetToUIStateExtra((guildBattleMainTeamIconUIController.Slot == p3) ? "Selected" : "Normal");
		}
		if (EventOnTeamIconClick != null)
		{
			EventOnTeamIconClick(p1, p2, p3);
		}
	}
}
