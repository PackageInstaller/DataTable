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

	public void InitRankingListType(RankingListType _1, Action<RankingListType, int> _1)
	{
		if (null == ToggleUI)
		{
			ToggleUI = transform.GetComponent<ToggleEx>();
			text1 = transform.Find("TextItem").GetComponent<Text>();
			text2 = transform.Find("TextItemSelacted").GetComponent<Text>();
		}
		RankingListType = _1;
		m_onSelectRankingList = _1;
		text1.SetTextSafely(RankingListUIUtil.RankingListType2Str(_1));
		text2.SetTextSafely(RankingListUIUtil.RankingListType2Str(_1));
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

	protected void OnSelectRankingListType(bool _1)
	{
		if (_1 && m_onSelectRankingList != null)
		{
			m_onSelectRankingList(RankingListType, RankingParam);
		}
		ToggleUI.interactable = !_1;
	}
}
