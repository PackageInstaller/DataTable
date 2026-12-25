using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldAreaToggleChildItemController : RankingListToggleChildItemController
{
	public void InitRankingListType(RankingListType p1, int p2, Action<RankingListType, int> p3)
	{
		if (null == ToggleUI)
		{
			ToggleUI = transform.GetComponent<ToggleEx>();
			text1 = transform.Find("TextItem").GetComponent<Text>();
			text2 = transform.Find("TextItemSelacted").GetComponent<Text>();
		}
		RankingListType = p1;
		RankingParam = p2;
		m_onSelectRankingList = p3;
		text1.SetTextSafely(RankingListUIUtil.RankingListType2Str(p1, p2));
		text2.SetTextSafely(RankingListUIUtil.RankingListType2Str(p1, p2));
		ToggleUI.onValueChanged.RemoveListener(OnSelectRankingListType);
		ToggleUI.onValueChanged.AddListener(OnSelectRankingListType);
	}
}
