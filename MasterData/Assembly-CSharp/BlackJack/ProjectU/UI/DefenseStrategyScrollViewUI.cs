using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DefenseStrategyScrollViewUI : UIControllerBase
{
	public bool m_isReadOnly;

	public int m_cityLevelInfoId;

	public int m_cityId;

	public ConfigDataSelfBuildSectCityLevelInfo m_cityLevelInfo;

	public ScrollRect m_scrollRect;

	public Action<DefenseStrategyItemUICtrl> EventOnStrategyItemSelect;

	public List<DefenseStrategyItemInfo> m_strategyList = new List<DefenseStrategyItemInfo>();

	public GameObjectPool<DefenseStrategyItemUICtrl> m_strategyItems = new GameObjectPool<DefenseStrategyItemUICtrl>();

	[AutoBind("./Viewport/Contect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contect;

	[AutoBind("./Viewport/Contect/DefenseItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_strategyItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_strategyItems.Setup(m_strategyItem.gameObject, m_contect);
		m_strategyItem.SetActiveSafely(p2: false);
	}

	public void Init(Action<DefenseStrategyItemUICtrl> p1, bool p2, int p3)
	{
		EventOnStrategyItemSelect = p1;
		m_isReadOnly = p2;
		m_scrollRect.ScrollToTop();
		if (m_cityLevelInfoId == p3)
		{
			return;
		}
		m_cityLevelInfoId = p3;
		m_cityLevelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityLevelInfo(p3);
		if (m_cityId == m_cityLevelInfo.CityId)
		{
			return;
		}
		m_cityId = m_cityLevelInfo.CityId;
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(m_cityId);
		m_strategyList.Clear();
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(m_cityId, configDataSelfBuildSectCityInfo.MaxLevel);
		if (cityLevelInfo == null)
		{
			Debug.LogError("maxLevelInfo==null");
			return;
		}
		foreach (AssistTargetInfo item in cityLevelInfo.Strategy)
		{
			int assistId = item.AssistId;
			int strategyUnlockedLevel = ConfigDataSelfBuildSectCityLevelInfo.GetStrategyUnlockedLevel(m_cityId, assistId);
			m_strategyList.Add(new DefenseStrategyItemInfo(assistId, strategyUnlockedLevel));
		}
	}

	public void RefreshUI(int p1)
	{
		m_strategyItems.Deactive();
		foreach (DefenseStrategyItemInfo strategy in m_strategyList)
		{
			if (p1 <= 0 && strategy.m_isUnlock)
			{
				p1 = strategy.m_strategyId;
			}
			DefenseStrategyItemUICtrl itemUI = m_strategyItems.Allocate(out var p2);
			if (p2)
			{
				itemUI.m_btn.AddClickListener(() =>
				{
					if (EventOnStrategyItemSelect != null)
					{
						EventOnStrategyItemSelect(itemUI);
					}
				});
			}
			itemUI.ShowItem(m_isReadOnly, strategy, strategy.m_unlockLevel <= m_cityLevelInfo.Level, strategy.m_strategyId == p1);
		}
	}
}
