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

	public void UpdateView(GuildBattleStageRecordInfo _1, Action<string> _1)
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
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleBattle);
		m_stageTxt.text = string.Format(format, UIUtility.GetSingleChineseNumber((int)(_1.Stage - 4)));
	}
}
