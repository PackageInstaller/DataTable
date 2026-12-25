using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldAreaToggleBigItemController : RankingListToggleBigItemController
{
	protected Text m_titleTxt;

	public override void InitToggleUIType(RankingListUIType p1, Action<RankingListType, int> p2)
	{
		base.InitToggleUIType(p1, p2);
		m_titleTxt = ((m_titleTxt != null) ? m_titleTxt : transform.Find("ArenaButton/Text").GetComponent<Text>());
		if (null != m_titleTxt)
		{
			m_titleTxt.text = ((p1 == RankingListUIType.OldRegionSingle) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_OldRegionRankGaodi) : ConfigDataUtils._0024thb(StringTableId.StringTableId_OldRegionRankTianqian));
		}
		ToggleGroupParent.SetActiveSafely(p2: true);
	}
}
