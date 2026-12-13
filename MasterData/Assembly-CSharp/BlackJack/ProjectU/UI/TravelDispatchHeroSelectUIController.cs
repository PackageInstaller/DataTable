using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchHeroSelectUIController : UIControllerBase
{
	public enum SelectHeroState
	{
		None,
		Show,
		Close
	}

	public enum FilterPanelState
	{
		None,
		Show,
		Close
	}

	private List<GameObject> m_tempHeroCardsGoList;

	private SelectHeroState m_selectHeroPanelState;

	private FilterPanelState m_filterPanelState;

	private int m_cityId;

	private TravelHomeBuilding m_travelBuilding;

	private HomeTravelCharacterTagType m_curFilterTag;

	private List<IStaticActor> m_actors;

	private Func<List<int>> m_getAllSelectedHeroIds;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectHeroStateCtrl;

	[AutoBind("./ScrollViewList", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_scrollRect;

	[AutoBind("./ScrollViewList/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_layout;

	[AutoBind("./ScrollViewList", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	public GameObject m_prefabCard;

	[AutoBind("./SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnOpenFilter;

	[AutoBind("./SortButton/SortText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtFilterTagName;

	[AutoBind("./SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterPanelStateCtrl;

	[AutoBind("./SortGroupPanel/CloseSortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCloseFilter;

	[AutoBind("./SortGroupPanel/Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_filterScrollRect;

	[AutoBind("./SortGroupPanel/Detail/ScrollRect/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_filterLayout;

	[AutoBind("./SortGroupPanel/Detail/ScrollRect/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_filterToggleGroup;

	[AutoBind("./SortGroupPanel/Detail/ScrollRect/ViewPort/ToggleGroup/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabFilterTagCard;

	public List<TravelDispatchHeroCard> HeroCards => m_scrollRect.GetActiveGameObjectListInContext(m_tempHeroCardsGoList).ConvertAll((GameObject gameObject) => gameObject.GetComponent<TravelDispatchHeroCard>());

	public List<TravelFilterTagCard> FilterTagCards { get; private set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<UIControllerBase> EventOnHeroCardSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefabCard = transform.parent.Find("Prefab/HeroDispatchItem").gameObject;
		m_prefabCard.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_prefabCard);
		GameObjectUtility.AddControllerToGameObject<TravelDispatchHeroCard>(m_prefabCard);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		TravelFilterTagCard item = GameObjectUtility.AddControllerToGameObject<TravelFilterTagCard>(m_prefabFilterTagCard);
		FilterTagCards = new List<TravelFilterTagCard> { item };
		SetButtonClickListener("m_btnOpenFilter", OnOpenFilterBtnClicked);
		SetButtonClickListener("m_btnCloseFilter", OnCloseFilterBtnClicked);
		SetSelectHeroPanelActive(false, false);
		SetFilterPanelActive(false, false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (_1 == "HeroCardPool")
		{
			TravelDispatchHeroCard component = _1.GetComponent<TravelDispatchHeroCard>();
			ScrollItemBaseUIController component2 = _1.GetComponent<ScrollItemBaseUIController>();
			component2.Init(component);
			component2.EventOnUIItemClick = OnHeroCardClick;
			component2.EventOnUIItemNeedFill = OnHeroCardNeedFill;
		}
	}

	public void InitData(ConfigDataHomeTravelCityInfo _1, TravelHomeBuilding _1, Func<List<int>> _1)
	{
		m_curFilterTag = HomeTravelCharacterTagType.HomeTravelCharacterTagType_None;
		m_cityId = _1.ID;
		m_travelBuilding = _1;
		m_getAllSelectedHeroIds = _1;
	}

	public void CleanUp()
	{
		try
		{
			foreach (GameObject item in m_scrollRect.GetAllGameObjectListInContext())
			{
				TravelDispatchHeroCard component = item.GetComponent<TravelDispatchHeroCard>();
				if (component != null)
				{
					component.m_imgHead.sprite = null;
				}
			}
			m_scrollRect.ClearCells();
		}
		catch (Exception)
		{
		}
	}

	public void SetSelectHeroPanelActive(bool _1, bool _1)
	{
		SelectHeroState selectHeroState = (_1 ? SelectHeroState.Show : SelectHeroState.Close);
		if (_1)
		{
			if (selectHeroState == SelectHeroState.Close && m_selectHeroPanelState != SelectHeroState.Show)
			{
				return;
			}
			m_selectHeroPanelState = selectHeroState;
			m_selectHeroStateCtrl.SetToUIStateExtra(m_selectHeroPanelState.ToString());
		}
		else
		{
			m_selectHeroPanelState = selectHeroState;
			m_selectHeroStateCtrl.SetToUIStateExtra(m_selectHeroPanelState.ToString(), true);
			m_selectHeroStateCtrl.gameObject.SetActiveSafely(_1);
		}
		if (_1)
		{
			RefreshCards();
			TravelUIUtility.SetFilterTagNameText(m_txtFilterTagName, m_curFilterTag);
		}
	}

	public void RefreshCards()
	{
		m_actors = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024QmD().ToList() : new List<IStaticActor>());
		m_actors = FilterHeros(m_actors, m_curFilterTag);
		m_actors.Sort(SortHeros);
		m_scrollRect.totalCount = m_actors.Count;
		m_scrollRect.RefillCells();
	}

	private void OnHeroCardClick(UIControllerBase _1)
	{
		if (EventOnHeroCardSelect != null)
		{
			EventOnHeroCardSelect(_1);
		}
	}

	private void OnHeroCardNeedFill(UIControllerBase _1)
	{
		TravelDispatchHeroCard obj = _1 as TravelDispatchHeroCard;
		int itemIndex = _1.gameObject.GetComponent<ScrollItemBaseUIController>().ItemIndex;
		int num = m_actors.get_Item(itemIndex)._0024MIC();
		obj.Inflate(m_travelBuilding, num, m_cityId);
		TravelDispatchHeroCard.CardState cardState = TravelDispatchHeroCard.CardState.Unselect;
		if (m_getAllSelectedHeroIds != null && m_getAllSelectedHeroIds().Contains(num))
		{
			cardState = TravelDispatchHeroCard.CardState.Select;
		}
		if (m_travelBuilding.IsCharacterInTravel(num))
		{
			cardState = TravelDispatchHeroCard.CardState.Gray;
		}
		obj.SetCardState(cardState, _1: false);
	}

	public List<IStaticActor> FilterHeros(List<IStaticActor> _1, HomeTravelCharacterTagType _1)
	{
		if (_1 == null)
		{
			return new List<IStaticActor>();
		}
		if (_1 == HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
		{
			return _1;
		}
		ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterTagTextInfo((int)_1);
		if (configDataHomeTravelCharacterTagTextInfo == null || !configDataHomeTravelCharacterTagTextInfo.Visibility)
		{
			return _1;
		}
		return _1.FindAll((IStaticActor staticActor) =>
		{
			ConfigDataHomeTravelCharacterInfo configDataHomeTravelCharacterInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterInfo(staticActor._0024MIC());
			return configDataHomeTravelCharacterInfo != null && !configDataHomeTravelCharacterInfo.Tags.IsNullOrEmpty() && configDataHomeTravelCharacterInfo.Tags.Contains(_1);
		});
	}

	public int SortHeros(IStaticActor _1, IStaticActor _1)
	{
		int num = _1._0024MIC();
		int num2 = _1._0024MIC();
		HomeTravelCharacterInfo characterInfo = m_travelBuilding.GetCharacterInfo(num);
		if (characterInfo == null)
		{
			Debug.LogError($"HomeTravelCharacterInfo not exist charId {num}!");
			return num.CompareTo(num2);
		}
		HomeTravelCharacterInfo characterInfo2 = m_travelBuilding.GetCharacterInfo(num2);
		if (characterInfo2 == null)
		{
			Debug.LogError($"HomeTravelCharacterInfo not exist charId {num2}!");
			return num.CompareTo(num2);
		}
		int num3 = (TravelUIUtility.HasCharWishLable(num, m_cityId, m_travelBuilding) ? 1 : 0);
		int num4 = (TravelUIUtility.HasCharWishLable(num2, m_cityId, m_travelBuilding) ? 1 : 0);
		if (num3 != num4)
		{
			return -num3.CompareTo(num4);
		}
		int level = characterInfo.Level;
		int level2 = characterInfo2.Level;
		if (level != level2)
		{
			return -level.CompareTo(level2);
		}
		int exp = characterInfo.Exp;
		int exp2 = characterInfo2.Exp;
		if (exp != exp2)
		{
			return -exp.CompareTo(exp2);
		}
		Rarity rarity = _1._0024EFC();
		Rarity rarity2 = _1._0024EFC();
		if (rarity != rarity2)
		{
			return -rarity.CompareTo(rarity2);
		}
		return num.CompareTo(num2);
	}

	public TravelDispatchHeroCard FindHeroCard(int _1)
	{
		return HeroCards.Find((TravelDispatchHeroCard travelDispatchHeroCard) => (bool)travelDispatchHeroCard && travelDispatchHeroCard.CharId == _1);
	}

	public void OnOpenFilterBtnClicked(UIControllerBase _1)
	{
		if (m_filterPanelState == FilterPanelState.Close || m_filterPanelState == FilterPanelState.None)
		{
			SetFilterPanelActive(true, true);
		}
		else if (m_filterPanelState == FilterPanelState.Show)
		{
			SetFilterPanelActive(false, true);
		}
	}

	public void OnCloseFilterBtnClicked(UIControllerBase _1)
	{
		SetFilterPanelActive(false, true);
	}

	public void OnTagBtnClicked(UIControllerBase _1, bool _1)
	{
		TravelFilterTagCard travelFilterTagCard = _1 as TravelFilterTagCard;
		if (!(travelFilterTagCard == null) && _1)
		{
			if (m_curFilterTag != travelFilterTagCard.Tag)
			{
				m_curFilterTag = travelFilterTagCard.Tag;
				TravelUIUtility.SetFilterTagNameText(m_txtFilterTagName, m_curFilterTag);
				RefreshCards();
			}
			SetFilterPanelActive(false, true);
		}
	}

	public void SetFilterPanelActive(bool _1, bool _1)
	{
		FilterPanelState filterPanelState = (_1 ? FilterPanelState.Show : FilterPanelState.Close);
		if (_1)
		{
			if (filterPanelState == FilterPanelState.Close && m_filterPanelState != FilterPanelState.Show)
			{
				return;
			}
			m_filterPanelState = filterPanelState;
			m_filterPanelStateCtrl.SetToUIStateExtra(m_filterPanelState.ToString());
		}
		else
		{
			m_filterPanelState = filterPanelState;
			m_filterPanelStateCtrl.SetToUIStateExtra(m_filterPanelState.ToString(), true);
			m_filterPanelStateCtrl.gameObject.SetActiveSafely(_1);
		}
		if (_1)
		{
			RefreshFilterTagCards();
		}
	}

	public TravelFilterTagCard CreateFilterTagCard()
	{
		TravelFilterTagCard travelFilterTagCard = GameObjectUtility.AddControllerToGameObject<TravelFilterTagCard>(GameObjectInstanteUtil.Instantiate(m_prefabFilterTagCard, m_filterLayout.transform));
		travelFilterTagCard.Initlize("TravelFilterTagCard", _1: true);
		FilterTagCards.Add(travelFilterTagCard);
		return travelFilterTagCard;
	}

	public void RefreshFilterTagCards()
	{
		List<HomeTravelCharacterTagType> list = new List<HomeTravelCharacterTagType>();
		foreach (int value in Enum.GetValues(typeof(HomeTravelCharacterTagType)))
		{
			HomeTravelCharacterTagType homeTravelCharacterTagType = (HomeTravelCharacterTagType)value;
			if (homeTravelCharacterTagType == HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
			{
				list.Add(homeTravelCharacterTagType);
				continue;
			}
			ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterTagTextInfo(value);
			if (configDataHomeTravelCharacterTagTextInfo != null && configDataHomeTravelCharacterTagTextInfo.Visibility)
			{
				list.Add(homeTravelCharacterTagType);
			}
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			HomeTravelCharacterTagType homeTravelCharacterTagType2 = list.get_Item(i);
			bool flag = homeTravelCharacterTagType2 == m_curFilterTag;
			TravelFilterTagCard travelFilterTagCard = (FilterTagCards.IsIndexValid(i) ? FilterTagCards.get_Item(i) : CreateFilterTagCard());
			travelFilterTagCard.SetActive(_1: true);
			travelFilterTagCard.Inflate(homeTravelCharacterTagType2, flag, OnTagBtnClicked, m_filterToggleGroup);
		}
		for (int j = count; j < FilterTagCards.Count; j++)
		{
			FilterTagCards.get_Item(j).SetActive(_1: false);
		}
	}
}
