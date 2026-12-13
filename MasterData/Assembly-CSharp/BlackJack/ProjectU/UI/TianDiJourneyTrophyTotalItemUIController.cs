using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyTrophyTotalItemUIController : UIControllerBase
{
	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_percent;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_itemParent.childCount; i++)
		{
			GameObjectUtility.AddControllerToGameObject<TianDiJourneyTrophyItemPartUIController>(m_itemParent.GetChild(i).gameObject).Init();
		}
	}

	public void UpdateView()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataBadgeTypeInfo trophyConfigInfo = TianDiJourneyTrophyUITask.GetTrophyConfigInfo();
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || trophyConfigInfo == null)
		{
			return;
		}
		BusinessCard businessCard = projectUPlayerContext.GamePlayer._0024FyD();
		IDictionary<int, DateTime> dictionary = projectUPlayerContext.GamePlayer._0024QjD();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<int, DateTime> item in dictionary)
		{
			if (trophyConfigInfo.BadgeList.Contains(item.Key))
			{
				num3++;
			}
		}
		num += num3;
		num2 += trophyConfigInfo.TotalBadge;
		m_itemParent.GetChild(0).Find("BorderImage2/Text").GetComponent<Text>()
			.text = num3 + "/" + trophyConfigInfo.TotalBadge;
		if (businessCard.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_SSR))
		{
			num += businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_SSR);
			num2 += trophyConfigInfo.TotalPrizeSSR;
			m_itemParent.GetChild(1).Find("BorderImage2/Text").GetComponent<Text>()
				.text = businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_SSR) + "/" + trophyConfigInfo.TotalPrizeSSR;
		}
		if (businessCard.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_SR))
		{
			num += businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_SR);
			num2 += trophyConfigInfo.TotalPrizeSR;
			m_itemParent.GetChild(2).Find("BorderImage2/Text").GetComponent<Text>()
				.text = businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_SR) + "/" + trophyConfigInfo.TotalPrizeSR;
		}
		if (businessCard.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_R))
		{
			num += businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_R);
			num2 += trophyConfigInfo.TotalPrizeR;
			m_itemParent.GetChild(3).Find("BorderImage2/Text").GetComponent<Text>()
				.text = businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_R) + "/" + trophyConfigInfo.TotalPrizeR;
		}
		if (businessCard.CardInfo.UnlockTrophiesRarityAndCount.ContainsKey(Rarity.Rarity_N))
		{
			num += businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_N);
			num2 += trophyConfigInfo.TotalPrizeN;
			m_itemParent.GetChild(4).Find("BorderImage2/Text").GetComponent<Text>()
				.text = businessCard.CardInfo.UnlockTrophiesRarityAndCount.get_Item(Rarity.Rarity_N) + "/" + trophyConfigInfo.TotalPrizeN;
		}
		m_percent.text = $"{(float)num * 100f / (float)num2:0.#}%";
	}
}
