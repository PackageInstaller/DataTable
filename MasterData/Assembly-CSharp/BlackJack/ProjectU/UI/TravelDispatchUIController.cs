using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchUIController : UIControllerBase
{
	private GameObject[] m_currencyGameObjects;

	public Dictionary<int, TravelCurrencyCard> m_currencyCardsDict;

	[AutoBind("./WayPointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dispatchDetailPanel;

	[AutoBind("./UnderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectHeroPanel;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./PlayerCurrency/Material1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_material1;

	[AutoBind("./PlayerCurrency/Material2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_material2;

	[AutoBind("./Dish", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_selectFoodPanel;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabHeroItem;

	[AutoBind("./Prefab/HeroDispatchItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabDispatchHeroCard;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyGameObjects = new GameObject[2] { m_material1, m_material2 };
		Array.ForEach(m_currencyGameObjects, (GameObject gameObject) =>
		{
			gameObject.SetActive(value: false);
		});
		m_currencyCardsDict = new Dictionary<int, TravelCurrencyCard>(m_currencyGameObjects.Length);
	}

	public void InitCurrencyCards(int[] _1, Action<TravelCurrencyCard, int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1.Length;
		for (int i = 0; i < num; i++)
		{
			if (!m_currencyGameObjects.IsIndexValid(i))
			{
				continue;
			}
			int itemId = _1[i];
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemId);
			TravelCurrencyCard travelCurrencyCard = GameObjectUtility.AddControllerToGameObject<TravelCurrencyCard>(m_currencyGameObjects[i]);
			travelCurrencyCard.SetActive(_1: true);
			travelCurrencyCard.SetIcon(configDataItemInfo);
			if (_1 == null)
			{
				travelCurrencyCard.SetRootBtnClickListener(null);
			}
			else
			{
				travelCurrencyCard.SetRootBtnClickListener((UIControllerBase uIControllerBase) =>
				{
					_1(uIControllerBase as TravelCurrencyCard, itemId);
				});
			}
			m_currencyCardsDict.Add(itemId, travelCurrencyCard);
		}
		for (int num2 = num; num2 < m_currencyGameObjects.Length; num2++)
		{
			m_currencyGameObjects[num2].SetActiveSafely(_1: false);
		}
	}

	public TravelCurrencyCard GetCurrencyCard(int _1)
	{
		m_currencyCardsDict.TryGetValue(_1, out var value);
		return value;
	}

	public void RefreshCurrencyCard(int _1)
	{
		TravelCurrencyCard currencyCard = GetCurrencyCard(_1);
		if (!(currencyCard == null))
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			int num = 0;
			int num2 = 0;
			if (configDataItemInfo != null)
			{
				num = m_playerContext.GamePlayer._0024GHD(configDataItemInfo.ItemType, _1);
				num2 = m_playerContext.GamePlayer._0024rtd(configDataItemInfo.ItemType, _1);
			}
			string amountText;
			if (_1 == 402081001)
			{
				amountText = num2.ToString();
			}
			else
			{
				amountText = ((num2 < num) ? $"{num2}/{num}" : string.Format("<color={0}>{1}</color>/{2}", "#FF0000FF", num2, num));
			}
			currencyCard.SetAmountText(amountText);
		}
	}
}
