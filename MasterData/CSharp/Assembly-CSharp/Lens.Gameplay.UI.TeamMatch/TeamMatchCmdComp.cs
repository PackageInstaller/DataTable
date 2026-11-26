using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;

namespace Lens.Gameplay.UI.TeamMatch;

public class TeamMatchCmdComp
{
	private bool m_teamViewing;

	private SortedDictionary<TeamMatchEvents, List<object>> m_cmdDic = new SortedDictionary<TeamMatchEvents, List<object>>();

	private List<TeamMatchEvents> m_removeList = new List<TeamMatchEvents>();

	private TeamMatchDataBeh m_beh;

	public TeamMatchCmdComp(TeamMatchDataBeh beh)
	{
		m_beh = beh;
	}

	public void TryExecuteCmds()
	{
		ExecuteCmds();
	}

	public void AddCmd(TeamMatchEvents key, List<object> list)
	{
		if (m_cmdDic.ContainsKey(key))
		{
			m_cmdDic.Remove(key);
		}
		if (m_removeList.Contains(key))
		{
			m_removeList.Remove(key);
		}
		m_cmdDic.Add(key, list);
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ExecuteViewCmd);
	}

	private void ExecuteCmds()
	{
		List<TeamMatchEvents> list = m_cmdDic.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			ExecuteCmd(list.get_Item(i));
		}
		m_removeList.Clear();
		m_cmdDic.Clear();
	}

	private void ExecuteCmd(TeamMatchEvents key)
	{
		if (!m_removeList.Contains(key) && m_cmdDic.ContainsKey(key))
		{
			m_removeList.Add(key);
			List<object> list = m_cmdDic.get_Item(key);
			int value = int.Parse(list.get_Item(0).ToString());
			long num = long.Parse(list.get_Item(1).ToString());
			long value2 = long.Parse(list.get_Item(2).ToString());
			if (num == m_beh.CurTeam.teamId)
			{
				EventAdapter<TeamMatchEvents>.instance.Dispatch(key, VarList.Get().AddInt(value).AddLong(num)
					.AddLong(value2));
			}
		}
	}
}
