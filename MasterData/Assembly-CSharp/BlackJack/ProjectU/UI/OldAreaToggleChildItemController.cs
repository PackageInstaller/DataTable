using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldAreaToggleChildItemController : RankingListToggleChildItemController
{
	public void InitRankingListType(RankingListType _1, int _1, Action<RankingListType, int> _1)
	{
		if (null == ToggleUI)
		{
			ToggleUI = transform.GetComponent<ToggleEx>();
			text1 = transform.Find("TextItem").GetComponent<Text>();
			text2 = transform.Find("TextItemSelacted").GetComponent<Text>();
		}
		RankingListType = _1;
		RankingParam = _1;
		m_onSelectRankingList = _1;
		text1.SetTextSafely(RankingListUIUtil.RankingListType2Str(_1, _1));
		text2.SetTextSafely(RankingListUIUtil.RankingListType2Str(_1, _1));
		ToggleUI.onValueChanged.RemoveListener(OnSelectRankingListType);
		ToggleUI.onValueChanged.AddListener(OnSelectRankingListType);
	}
}
