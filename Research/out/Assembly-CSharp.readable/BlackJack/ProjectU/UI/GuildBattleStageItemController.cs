using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleStageItemController : ScrollItemBaseUIController
{
	public Text m_stageTxt;

	private List<GuildBattleStageSubItemController> m_items = new List<GuildBattleStageSubItemController>();

	public void Init()
	{
		Init(this);
		for (int i = 1; i < transform.childCount; i++)
		{
			GuildBattleStageSubItemController item = transform.GetChild(i).gameObject.AddComponent<GuildBattleStageSubItemController>();
			m_items.Add(item);
		}
		m_stageTxt = transform.Find("TopTitleGroup/DateText").GetComponent<Text>();
	}

	public void UpdateView(GuildBattleStageRecordInfo p1, Action<string> p2)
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
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleBattle);
		m_stageTxt.text = string.Format(format, UIUtility.GetSingleChineseNumber((int)(p1.Stage - 4)));
	}
}
