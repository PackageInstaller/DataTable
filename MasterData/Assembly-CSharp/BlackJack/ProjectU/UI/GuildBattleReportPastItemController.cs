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

	public void UpdateView(GuildBattleSeasonRecord p1, Action<string> p2)
	{
		int num = ((p1 != null && p1.GuildInfos != null) ? p1.GuildInfos.Count : 0);
		for (int i = 0; i < num && i < m_items.Count; i++)
		{
			m_items.get_Item(i).SetActiveSafely(p2: true);
			m_items.get_Item(i).UpdateView(i + 1, p1.GuildInfos.get_Item(i), p2);
		}
		for (int j = num; j < m_items.Count; j++)
		{
			m_items.get_Item(j).SetActiveSafely(p2: false);
		}
		DateTime dateTime = ((p1 != null) ? new DateTime(p1.SeasonStartDate) : DateTime.Now);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuilBattleSeasonRankDate);
		m_dateTimeTxt.text = string.Format(format, dateTime.ToString("yyyy"), dateTime.ToString("MM"), dateTime.ToString("dd"));
	}
}
