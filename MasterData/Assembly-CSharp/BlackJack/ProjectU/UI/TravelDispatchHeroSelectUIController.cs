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

	public List<TravelDispatchHeroCard> HeroCards => m_scrollRect.GetActiveGameObjectListInContext(m_tempHeroCardsGoList).ConvertAll((GameObject p1) => p1.GetComponent<TravelDispatchHeroCard>());

	public List<TravelFilterTagCard> FilterTagCards { get; private set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<UIControllerBase> EventOnHeroCardSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefabCard = transform.parent.Find("Prefab/HeroDispatchItem").gameObject;
		m_prefabCard.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_prefabCard);
		GameObjectUtility.AddControllerToGameObject<TravelDispatchHeroCard>(m_prefabCard);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		TravelFilterTagCard item = GameObjectUtility.AddControllerToGameObject<TravelFilterTagCard>(m_prefabFilterTagCard);
		FilterTagCards = new List<TravelFilterTagCard> { item };
		SetButtonClickListener("m_btnOpenFilter", OnOpenFilterBtnClicked);
		SetButtonClickListener("m_btnCloseFilter", OnCloseFilterBtnClicked);
		SetSelectHeroPanelActive(p1: false, p2: false);
		SetFilterPanelActive(p1: false, p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (p1 == "HeroCardPool")
		{
			TravelDispatchHeroCard component = p2.GetComponent<TravelDispatchHeroCard>();
			ScrollItemBaseUIController component2 = p2.GetComponent<ScrollItemBaseUIController>();
			component2.Init(component);
			component2.EventOnUIItemClick = OnHeroCardClick;
			component2.EventOnUIItemNeedFill = OnHeroCardNeedFill;
		}
	}

	public void InitData(ConfigDataHomeTravelCityInfo p1, TravelHomeBuilding p2, Func<List<int>> p3)
	{
		m_curFilterTag = HomeTravelCharacterTagType.HomeTravelCharacterTagType_None;
		m_cityId = p1.ID;
		m_travelBuilding = p2;
		m_getAllSelectedHeroIds = p3;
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

	public void SetSelectHeroPanelActive(bool p1, bool p2)
	{
		SelectHeroState selectHeroState = (p1 ? SelectHeroState.Show : SelectHeroState.Close);
		if (p2)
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
			m_selectHeroStateCtrl.SetToUIStateExtra(m_selectHeroPanelState.ToString(), p2: true);
			m_selectHeroStateCtrl.gameObject.SetActiveSafely(p1);
		}
		if (p1)
		{
			RefreshCards();
			TravelUIUtility.SetFilterTagNameText(m_txtFilterTagName, m_curFilterTag);
		}
	}

	public void RefreshCards()
	{
		m_actors = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024SnD().ToList() : new List<IStaticActor>());
		m_actors = FilterHeros(m_actors, m_curFilterTag);
		m_actors.Sort(SortHeros);
		m_scrollRect.totalCount = m_actors.Count;
		m_scrollRect.RefillCells();
	}

	private void OnHeroCardClick(UIControllerBase p1)
	{
		if (EventOnHeroCardSelect != null)
		{
			EventOnHeroCardSelect(p1);
		}
	}

	private void OnHeroCardNeedFill(UIControllerBase p1)
	{
		TravelDispatchHeroCard obj = p1 as TravelDispatchHeroCard;
		int itemIndex = p1.gameObject.GetComponent<ScrollItemBaseUIController>().ItemIndex;
		int num = m_actors.get_Item(itemIndex)._0024IJC();
		obj.Inflate(m_travelBuilding, num, m_cityId);
		TravelDispatchHeroCard.CardState p2 = TravelDispatchHeroCard.CardState.Unselect;
		if (m_getAllSelectedHeroIds != null && m_getAllSelectedHeroIds().Contains(num))
		{
			p2 = TravelDispatchHeroCard.CardState.Select;
		}
		if (m_travelBuilding.IsCharacterInTravel(num))
		{
			p2 = TravelDispatchHeroCard.CardState.Gray;
		}
		obj.SetCardState(p2, p2: false);
	}

	public List<IStaticActor> FilterHeros(List<IStaticActor> p1, HomeTravelCharacterTagType p2)
	{
		if (p1 == null)
		{
			return new List<IStaticActor>();
		}
		if (p2 == HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
		{
			return p1;
		}
		ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterTagTextInfo((int)p2);
		if (configDataHomeTravelCharacterTagTextInfo == null || !configDataHomeTravelCharacterTagTextInfo.Visibility)
		{
			return p1;
		}
		return p1.FindAll((IStaticActor staticActor) =>
		{
			ConfigDataHomeTravelCharacterInfo configDataHomeTravelCharacterInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterInfo(staticActor._0024IJC());
			return configDataHomeTravelCharacterInfo != null && !configDataHomeTravelCharacterInfo.Tags.IsNullOrEmpty() && configDataHomeTravelCharacterInfo.Tags.Contains(p2);
		});
	}

	public int SortHeros(IStaticActor p1, IStaticActor p2)
	{
		int num = p1._0024IJC();
		int num2 = p2._0024IJC();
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
		Rarity rarity = p1._0024aGC();
		Rarity rarity2 = p2._0024aGC();
		if (rarity != rarity2)
		{
			return -rarity.CompareTo(rarity2);
		}
		return num.CompareTo(num2);
	}

	public TravelDispatchHeroCard FindHeroCard(int p1)
	{
		return HeroCards.Find((TravelDispatchHeroCard travelDispatchHeroCard) => (bool)travelDispatchHeroCard && travelDispatchHeroCard.CharId == p1);
	}

	public void OnOpenFilterBtnClicked(UIControllerBase p1)
	{
		if (m_filterPanelState == FilterPanelState.Close || m_filterPanelState == FilterPanelState.None)
		{
			SetFilterPanelActive(p1: true, p2: true);
		}
		else if (m_filterPanelState == FilterPanelState.Show)
		{
			SetFilterPanelActive(p1: false, p2: true);
		}
	}

	public void OnCloseFilterBtnClicked(UIControllerBase p1)
	{
		SetFilterPanelActive(p1: false, p2: true);
	}

	public void OnTagBtnClicked(UIControllerBase p1, bool p2)
	{
		TravelFilterTagCard travelFilterTagCard = p1 as TravelFilterTagCard;
		if (!(travelFilterTagCard == null) && p2)
		{
			if (m_curFilterTag != travelFilterTagCard.Tag)
			{
				m_curFilterTag = travelFilterTagCard.Tag;
				TravelUIUtility.SetFilterTagNameText(m_txtFilterTagName, m_curFilterTag);
				RefreshCards();
			}
			SetFilterPanelActive(p1: false, p2: true);
		}
	}

	public void SetFilterPanelActive(bool p1, bool p2)
	{
		FilterPanelState filterPanelState = (p1 ? FilterPanelState.Show : FilterPanelState.Close);
		if (p2)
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
			m_filterPanelStateCtrl.SetToUIStateExtra(m_filterPanelState.ToString(), p2: true);
			m_filterPanelStateCtrl.gameObject.SetActiveSafely(p1);
		}
		if (p1)
		{
			RefreshFilterTagCards();
		}
	}

	public TravelFilterTagCard CreateFilterTagCard()
	{
		TravelFilterTagCard travelFilterTagCard = GameObjectUtility.AddControllerToGameObject<TravelFilterTagCard>(GameObjectInstanteUtil.Instantiate(m_prefabFilterTagCard, m_filterLayout.transform));
		travelFilterTagCard.Initlize("TravelFilterTagCard", p2: true);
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
			bool p = homeTravelCharacterTagType2 == m_curFilterTag;
			TravelFilterTagCard travelFilterTagCard = (FilterTagCards.IsIndexValid(i) ? FilterTagCards.get_Item(i) : CreateFilterTagCard());
			travelFilterTagCard.SetActive(p1: true);
			travelFilterTagCard.Inflate(homeTravelCharacterTagType2, p, OnTagBtnClicked, m_filterToggleGroup);
		}
		for (int j = count; j < FilterTagCards.Count; j++)
		{
			FilterTagCards.get_Item(j).SetActive(p1: false);
		}
	}
}
