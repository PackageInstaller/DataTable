using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace BlackJack.ProjectU.UI;

public sealed class TravelUIController : UIControllerBase
{
	public TitleWayPointView m_homeWayPointView;

	public List<TravelWayPointView> m_wayPointViews = new List<TravelWayPointView>(5);

	public Dictionary<int, HeroWayPointView> m_heroMoveableViews = new Dictionary<int, HeroWayPointView>(5);

	public Dictionary<int, UILineRenderer> m_paths = new Dictionary<int, UILineRenderer>(5);

	public TravelCurrencyCard m_currencyFood;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplain;

	[AutoBind("./Food", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyFoodRoot;

	[AutoBind("./UnderGroup/TravelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnTravelBook;

	[AutoBind("./UnderGroup/TravelButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_btnTravelBookRedPoint;

	[AutoBind("./UnderGroup/ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTravelBookProgress;

	[AutoBind("./UnderGroup/TravelNum/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPeopleNum;

	[AutoBind("./UnderGroup/HistoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnHistory;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./Prefab/WayPointItem", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_prefabWayPointItem;

	[AutoBind("./PathMoveables/HeroWayPointItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabHeroWayPointItem;

	[AutoBind("./Pathway", AutoBindAttribute.InitState.Active, false)]
	public Transform m_pathwayRoot;

	[AutoBind("./PathMoveables", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_pathMoveablesRoot;

	[AutoBind("./WayPoints", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_wayPointsRoot;

	[AutoBind("./TuoGuanGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tuoGuanGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	private void InitViews()
	{
		m_txtPeopleNum.text = string.Empty;
		m_txtTravelBookProgress.text = string.Empty;
		m_wayPointViews.Clear();
		m_heroMoveableViews.Clear();
		for (int i = 0; i < m_wayPointsRoot.childCount; i++)
		{
			Transform child = m_wayPointsRoot.GetChild(i);
			if (!child.name.StartsWith("City_"))
			{
				continue;
			}
			child.GetComponent<Image>().SetEnableSafely(_1: false);
			if (child.name == "City_Home")
			{
				m_homeWayPointView = GameObjectUtility.AddControllerToGameObject<TitleWayPointView>(child.Find("TitleWayPointItem").gameObject);
				continue;
			}
			TravelWayPointView travelWayPointView = GameObjectUtility.AddControllerToGameObject<TravelWayPointView>(GameObjectInstanteUtil.Instantiate(m_prefabWayPointItem, child, _1: false));
			travelWayPointView.transform.localPosition = Vector3.zero;
			travelWayPointView.SetActive(_1: true);
			m_wayPointViews.Add(travelWayPointView);
			if (travelWayPointView.m_cityIdScript != null)
			{
				CreateHeroMoveableView(travelWayPointView.m_cityIdScript.m_cityId);
			}
		}
		m_wayPointViews = m_wayPointViews.OrderBy((TravelWayPointView travelWayPointView2) => travelWayPointView2.m_cityIdScript.m_cityId).ToList();
		HideAllHeroMoveableViews();
		m_pathwayRoot.GetComponent<CanvasGroup>().SetAlpha(0f);
		m_paths.Clear();
		for (int num = 0; num < m_pathwayRoot.childCount; num++)
		{
			Transform child2 = m_pathwayRoot.GetChild(num);
			int cityId = child2.GetComponent<TravelCityIdScript>().m_cityId;
			m_paths.set_Item(cityId, child2.GetComponent<UILineRenderer>());
		}
		m_currencyFood = GameObjectUtility.AddControllerToGameObject<TravelCurrencyCard>(m_currencyFoodRoot);
		m_currencyFood.SetIcon(ConfigDataLoader.Instance.GetConfigDataItemInfo(402081001));
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		if (m_panelStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "show" : "close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetPeopleNumText(int _1, int _1)
	{
		m_txtPeopleNum.text = $"<size=75>{_1}</size>/{_1}";
	}

	public TravelWayPointView FindWayPointView(int _1)
	{
		return m_wayPointViews.Find((TravelWayPointView travelWayPointView) => travelWayPointView.m_cityIdScript != null && travelWayPointView.m_cityIdScript.m_cityId == _1);
	}

	private HeroWayPointView CreateHeroMoveableView(int _1)
	{
		HeroWayPointView heroWayPointView = GameObjectUtility.AddControllerToGameObject<HeroWayPointView>(GameObjectInstanteUtil.Instantiate(m_prefabHeroWayPointItem, m_pathMoveablesRoot));
		heroWayPointView.Initlize("HeroWayPointView", _1: true);
		heroWayPointView.name = $"HeroWayPointView(city{_1})";
		m_heroMoveableViews.set_Item(_1, heroWayPointView);
		SortHeroMoveableViewsSibling();
		return heroWayPointView;
	}

	public HeroWayPointView GetOrCreateHeroMoveableView(int _1)
	{
		if (m_heroMoveableViews.ContainsKey(_1) && m_heroMoveableViews.get_Item(_1) != null)
		{
			return m_heroMoveableViews.get_Item(_1);
		}
		return CreateHeroMoveableView(_1);
	}

	public void HideAllHeroMoveableViews()
	{
		foreach (HeroWayPointView value in m_heroMoveableViews.Values)
		{
			if (value != null)
			{
				value.Hide();
			}
		}
	}

	public void HideHeroMoveableViewsByCity(int _1)
	{
		if (m_heroMoveableViews.ContainsKey(_1) && m_heroMoveableViews.get_Item(_1) != null)
		{
			m_heroMoveableViews.get_Item(_1).Hide();
		}
	}

	public void SortHeroMoveableViewsSibling()
	{
		TravelWayPointView[] array = m_wayPointViews.OrderBy((TravelWayPointView travelWayPointView2) => (travelWayPointView2.transform.parent as RectTransform).anchoredPosition.y).ToArray();
		foreach (TravelWayPointView travelWayPointView in array)
		{
			if (!(travelWayPointView.m_cityIdScript == null))
			{
				int cityId = travelWayPointView.m_cityIdScript.m_cityId;
				if (m_heroMoveableViews.ContainsKey(cityId) && m_heroMoveableViews.get_Item(cityId) != null)
				{
					m_heroMoveableViews.get_Item(cityId).transform.SetAsFirstSibling();
				}
			}
		}
	}

	public UILineRenderer GetPath(int _1)
	{
		UILineRenderer value = null;
		m_paths.TryGetValue(_1, out value);
		return value;
	}
}
