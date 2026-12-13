using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainTeamGroupUIController : MonoBehaviour
{
	public List<GuildBattleMainTeamIconUIController> m_iconCtrls = new List<GuildBattleMainTeamIconUIController>();

	public event Action<GuildExpeditionTeamInfo, bool, int> EventOnTeamIconClick;

	public void Init(List<Transform> _1)
	{
		m_iconCtrls.Clear();
		int num = _1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			Transform transform = _1.get_Item(i);
			if (null != transform)
			{
				m_iconCtrls.Add(transform.gameObject.AddComponent<GuildBattleMainTeamIconUIController>());
			}
		}
	}

	public void UpdateView(List<GuildExpeditionTeamInfo> _1, int _1)
	{
		bool flag = GuildBattleMainUIUtil.isAfterMatch();
		transform.SetActiveSafely(flag);
		if (flag)
		{
			int num = Mathf.Min(_1?.Count ?? 0, m_iconCtrls.Count);
			for (int i = 0; i < num; i++)
			{
				m_iconCtrls.get_Item(i).UpdateView(_1.get_Item(i), i >= _1, OnTeamIconClick, i);
			}
		}
	}

	private void OnTeamIconClick(GuildExpeditionTeamInfo _1, bool _1, int _1)
	{
		int count = m_iconCtrls.Count;
		for (int i = 0; i < count; i++)
		{
			GuildBattleMainTeamIconUIController guildBattleMainTeamIconUIController = m_iconCtrls.get_Item(i);
			guildBattleMainTeamIconUIController.m_selectCtrl.SetToUIStateExtra((guildBattleMainTeamIconUIController.Slot == _1) ? "Selected" : "Normal");
		}
		if (EventOnTeamIconClick != null)
		{
			EventOnTeamIconClick(_1, _1, _1);
		}
	}
}
