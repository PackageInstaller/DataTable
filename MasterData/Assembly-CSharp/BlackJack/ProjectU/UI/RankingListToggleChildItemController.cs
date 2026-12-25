using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RankingListToggleChildItemController : MonoBehaviour
{
	protected Action<RankingListType, int> m_onSelectRankingList;

	public ToggleEx ToggleUI;

	public Text text1;

	public Text text2;

	public RankingListType RankingListType { get; protected set; }

	public int RankingParam { get; protected set; }

	public void InitRankingListType(RankingListType p1, Action<RankingListType, int> p2)
	{
		if (null == ToggleUI)
		{
			ToggleUI = transform.GetComponent<ToggleEx>();
			text1 = transform.Find("TextItem").GetComponent<Text>();
			text2 = transform.Find("TextItemSelacted").GetComponent<Text>();
		}
		RankingListType = p1;
		m_onSelectRankingList = p2;
		text1.SetTextSafely(RankingListUIUtil.RankingListType2Str(p1));
		text2.SetTextSafely(RankingListUIUtil.RankingListType2Str(p1));
		ToggleUI.onValueChanged.RemoveListener(OnSelectRankingListType);
		ToggleUI.onValueChanged.AddListener(OnSelectRankingListType);
	}

	public void Select()
	{
		if (!ToggleUI.isOn)
		{
			ToggleUI.isOn = true;
		}
	}

	protected void OnSelectRankingListType(bool p1)
	{
		if (p1 && m_onSelectRankingList != null)
		{
			m_onSelectRankingList(RankingListType, RankingParam);
		}
		ToggleUI.interactable = !p1;
	}
}
