using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleReportPastItemController : ScrollItemBaseUIController
{
	public Text m_dateTimeTxt;

	private List<GuildBattleReportPastSubItemController> m_items = new List<GuildBattleReportPastSubItemController>();

	public void Init()
	{
		Init(this);
		for (int i = 1; i < transform.childCount; i++)
		{
			GuildBattleReportPastSubItemController item = transform.GetChild(i).gameObject.AddComponent<GuildBattleReportPastSubItemController>();
			m_items.Add(item);
		}
		m_dateTimeTxt = transform.Find("TopTitleGroup/DateText").GetComponent<Text>();
	}

	public void UpdateView(GuildBattleSeasonRecord _1, Action<string> _1)
	{
		int num = ((_1 != null && _1.GuildInfos != null) ? _1.GuildInfos.Count : 0);
		for (int i = 0; i < num && i < m_items.Count; i++)
		{
			m_items.get_Item(i).SetActiveSafely(_1: true);
			m_items.get_Item(i).UpdateView(i + 1, _1.GuildInfos.get_Item(i), _1);
		}
		for (int j = num; j < m_items.Count; j++)
		{
			m_items.get_Item(j).SetActiveSafely(_1: false);
		}
		DateTime dateTime = ((_1 != null) ? new DateTime(_1.SeasonStartDate) : DateTime.Now);
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuilBattleSeasonRankDate);
		m_dateTimeTxt.text = string.Format(format, dateTime.ToString("yyyy"), dateTime.ToString("MM"), dateTime.ToString("dd"));
	}
}
