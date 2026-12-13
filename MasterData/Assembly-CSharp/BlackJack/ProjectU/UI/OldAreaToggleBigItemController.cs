using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldAreaToggleBigItemController : RankingListToggleBigItemController
{
	protected Text m_titleTxt;

	public override void InitToggleUIType(RankingListUIType _1, Action<RankingListType, int> _1)
	{
		base.InitToggleUIType(_1, _1);
		m_titleTxt = ((m_titleTxt != null) ? m_titleTxt : transform.Find("ArenaButton/Text").GetComponent<Text>());
		if (null != m_titleTxt)
		{
			m_titleTxt.text = ((_1 == RankingListUIType.OldRegionSingle) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_OldRegionRankGaodi) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_OldRegionRankTianqian));
		}
		ToggleGroupParent.SetActiveSafely(_1: true);
	}
}
