using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLianTravelSetUICtrl : UIControllerBase
{
	private List<HomeAutoTravelData> m_itemInfo = new List<HomeAutoTravelData>();

	private HomeXianLianTravelSetUITask m_ownerTask;

	private List<IStaticActor> m_unFullLevelActors = new List<IStaticActor>();

	private List<IStaticActor> m_fullLevelActors = new List<IStaticActor>();

	private List<IStaticActor> m_allActors = new List<IStaticActor>();

	private HomeXianLianCurrencyUIController m_currencyCtrl;

	private List<TravelSetCityInfoUICtrl> m_cityInfoUICtrlPool;

	private HashSet<int> m_heroInTravel = new HashSet<int>();

	private TravelSetCityInfoUICtrl m_selectCityInfoCtrl;

	private const string m_fullFormatStr = "<color=#ff0000>{0}</color>/{1}";

	private const string m_normalFormatStr = "<color=#ffffff>{0}</color>/{1}";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/LeftPanel/CityContent", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_cityContent;

	[AutoBind("./Detail/LeftPanel/CityContent/CityInfoItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_cityInfoItem;

	[AutoBind("./Detail/LeftPanel/TravelNum/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_peopleNumText;

	[AutoBind("./Detail/LeftPanel/TipText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText;

	[AutoBind("./Detail/RightPanel/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_heroScrollView;

	[AutoBind("./Detail/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./Detail/LeftPanel/GotoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemPrefab;

	[AutoBind("./Detail/LeftPanel/DishGroup/DishIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_dishIcon;

	[AutoBind("./Detail/LeftPanel/DishGroup/DishButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dishButton;

	[AutoBind("./Detail/LeftPanel/DishGroup/DishNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dishNameText;

	[AutoBind("./Detail/LeftPanel/DishGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroScrollView.prefabPool.EventOnPoolObjectCreated += OnActorItemCreate;
		m_heroScrollView.prefabPool.CreatePools();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<HomeXianLianCurrencyUIController>(m_playerCurrencyPanel);
		m_currencyCtrl.SetHomeList(m_playerCurrencyPanel);
		Dictionary<int, ConfigDataHomeTravelCityInfo> allConfigDataHomeTravelCityInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityInfo();
		m_cityInfoUICtrlPool = new List<TravelSetCityInfoUICtrl>(allConfigDataHomeTravelCityInfo.Count);
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityInfo> item in allConfigDataHomeTravelCityInfo)
		{
			TravelSetCityInfoUICtrl travelSetCityInfoUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetCityInfoUICtrl>(GameObjectInstanteUtil.Instantiate(m_cityInfoItem, m_cityContent));
			if (travelSetCityInfoUICtrl != null)
			{
				travelSetCityInfoUICtrl.ActionOnClick = OnCityInfoClick;
				travelSetCityInfoUICtrl.ActionOnHeroClick = OnCityInfoHeroClick;
				travelSetCityInfoUICtrl.InitData(item.Value, m_heroItemPrefab);
				m_cityInfoUICtrlPool.Add(travelSetCityInfoUICtrl);
			}
		}
	}

	private void RefreshCurrency()
	{
		m_itemInfo.Clear();
		foreach (HomeAutoTravelData travelData in m_ownerTask.TravelDatas)
		{
			if (travelData.CharacterIds.Count > 0)
			{
				m_itemInfo.Add(travelData);
			}
		}
		List<ItemInfo> p = GameStaticVar.gamePlayer._0024dYd(m_itemInfo, m_ownerTask.FoodId);
		m_currencyCtrl.RefreshAddItems(p);
	}

	public override void Clear()
	{
		base.Clear();
		m_ownerTask = null;
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void InitData(HomeXianLianTravelSetUITask p1)
	{
		m_ownerTask = p1;
		m_currencyCtrl.SetBelongTask(p1);
	}

	public void UpdateView(bool p1)
	{
		if (p1)
		{
			m_heroInTravel.Clear();
			foreach (HomeAutoTravelData travelData in m_ownerTask.TravelDatas)
			{
				foreach (int characterId in travelData.CharacterIds)
				{
					m_heroInTravel.Add(characterId);
				}
			}
			foreach (HomeTravelInfo travelInfo in m_ownerTask.TravelBuilding.GetTravelInfos())
			{
				foreach (int characterId2 in travelInfo.CharacterIds)
				{
					m_heroInTravel.Add(characterId2);
				}
			}
		}
		m_currencyCtrl.Refresh();
		if (m_selectCityInfoCtrl == null)
		{
			m_selectCityInfoCtrl = m_cityInfoUICtrlPool.get_Item(0);
		}
		m_tipText.text = HomeUtility.GetAutoTravelTip();
		UpdateCityInfoView();
		UpdateHeroView(p1);
		UpdateDishData();
		UpdatePeopleNumInfo();
		RefreshCurrency();
	}

	private void UpdateCityInfoView()
	{
		foreach (TravelSetCityInfoUICtrl item in m_cityInfoUICtrlPool)
		{
			item.UpdateView(m_ownerTask.TravelBuilding, GetTravelData(item.Config.ID), m_ownerTask.FoodId);
			item.SetSelect(item == m_selectCityInfoCtrl);
		}
	}

	private void OnCityInfoClick(TravelSetCityInfoUICtrl p1)
	{
		if (m_selectCityInfoCtrl == p1)
		{
			return;
		}
		m_selectCityInfoCtrl = p1;
		foreach (TravelSetCityInfoUICtrl item in m_cityInfoUICtrlPool)
		{
			item.SetSelect(item == m_selectCityInfoCtrl);
		}
	}

	private void OnCityInfoHeroClick(int p1, int p2)
	{
		HomeAutoTravelData travelData = GetTravelData(p1);
		if (travelData != null && travelData.CharacterIds.Remove(p2))
		{
			if (m_heroInTravel.Contains(p2))
			{
				m_heroInTravel.Remove(p2);
			}
			UpdateCityInfoView();
			UpdateHeroView();
			UpdatePeopleNumInfo();
			RefreshCurrency();
		}
	}

	private HomeAutoTravelData GetTravelData(int p1)
	{
		foreach (HomeAutoTravelData travelData in m_ownerTask.TravelDatas)
		{
			if (travelData.CityId == p1)
			{
				return travelData;
			}
		}
		return null;
	}

	private void UpdateHeroView(bool p1 = false)
	{
		m_fullLevelActors.Clear();
		m_unFullLevelActors.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SnD())
		{
			int num = item._0024IJC();
			if (!m_heroInTravel.Contains(num))
			{
				if (m_ownerTask.TravelBuilding.IsCharacterLevelMax(num))
				{
					m_fullLevelActors.Add(item);
				}
				else
				{
					m_unFullLevelActors.Add(item);
				}
			}
		}
		m_unFullLevelActors.Sort(SortHeroes);
		m_fullLevelActors.Sort(SortHeroes);
		m_allActors.Clear();
		m_allActors.AddRange(m_unFullLevelActors);
		m_allActors.AddRange(m_fullLevelActors);
		m_heroScrollView.totalCount = m_allActors.Count;
		m_heroScrollView.RefillCells((!p1) ? m_heroScrollView.StartItemIndex : 0, p1);
	}

	public int SortHeroes(IStaticActor p1, IStaticActor p2)
	{
		int num = p1._0024IJC();
		int num2 = p2._0024IJC();
		HomeTravelCharacterInfo characterInfo = m_ownerTask.TravelBuilding.GetCharacterInfo(num);
		if (characterInfo == null)
		{
			Debug.LogError($"HomeTravelCharacterInfo not exist charId {num}!");
			return num.CompareTo(num2);
		}
		HomeTravelCharacterInfo characterInfo2 = m_ownerTask.TravelBuilding.GetCharacterInfo(num2);
		if (characterInfo2 == null)
		{
			Debug.LogError($"HomeTravelCharacterInfo not exist charId {num2}!");
			return num.CompareTo(num2);
		}
		int level = characterInfo.Level;
		int level2 = characterInfo2.Level;
		if (level != level2)
		{
			return -level.CompareTo(level2);
		}
		int num3 = (int)p1._0024aGC();
		int num4 = (int)p2._0024aGC();
		if (num3 != num4)
		{
			return -num3.CompareTo(num4);
		}
		return -num.CompareTo(num2);
	}

	private void OnActorItemCreate(string p1, GameObject p2)
	{
		TravelSetHeroUICtrl travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(p2);
		travelSetHeroUICtrl.Init(travelSetHeroUICtrl);
		travelSetHeroUICtrl.EventOnUIItemNeedFill = OnHeroItemNeedFill;
		travelSetHeroUICtrl.ActionOnClick = OnHeroItemClick;
	}

	private void OnHeroItemNeedFill(UIControllerBase p1)
	{
		TravelSetHeroUICtrl travelSetHeroUICtrl = p1 as TravelSetHeroUICtrl;
		if (!(travelSetHeroUICtrl == null))
		{
			int itemIndex = p1.gameObject.GetComponent<ScrollItemBaseUIController>().ItemIndex;
			int p2 = m_allActors.get_Item(itemIndex)._0024IJC();
			travelSetHeroUICtrl.UpdateView(m_ownerTask.TravelBuilding, p2, TravelSetHeroUICtrl.State.Normal);
		}
	}

	private void OnHeroItemClick(int p1)
	{
		if (m_selectCityInfoCtrl == null)
		{
			return;
		}
		if (IsPeopleFull())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelSetTip2);
			return;
		}
		HomeAutoTravelData travelData = GetTravelData(m_selectCityInfoCtrl.Config.ID);
		if (travelData == null)
		{
			return;
		}
		if (travelData.CharacterIds.Count >= 3)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelSetTip1);
			return;
		}
		travelData.CharacterIds.Add(p1);
		if (!m_heroInTravel.Contains(p1))
		{
			m_heroInTravel.Add(p1);
		}
		UpdateCityInfoView();
		UpdateHeroView();
		UpdatePeopleNumInfo();
		RefreshCurrency();
	}

	public void UpdateDishData()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_ownerTask.FoodId);
		if (configDataItemInfo != null)
		{
			m_dishNameText.text = configDataItemInfo.ItemName;
			m_dishIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_redMark.SetActiveSafely(HomeUtility.HasHomeAutoDishNew());
		}
	}

	private void UpdatePeopleNumInfo()
	{
		int curTravelHeroNum = GetCurTravelHeroNum();
		int num = GameStaticVar.gamePlayer._0024nCe();
		string format = "<color=#ffffff>{0}</color>/{1}";
		if (curTravelHeroNum >= num)
		{
			format = "<color=#ff0000>{0}</color>/{1}";
		}
		m_peopleNumText.text = string.Format(format, num - curTravelHeroNum, num);
	}

	private bool IsPeopleFull()
	{
		int curTravelHeroNum = GetCurTravelHeroNum();
		int num = GameStaticVar.gamePlayer._0024nCe();
		return curTravelHeroNum >= num;
	}

	private int GetCurTravelHeroNum()
	{
		int num = 0;
		foreach (HomeAutoTravelData travelData in m_ownerTask.TravelDatas)
		{
			num += travelData.CharacterIds.Count;
		}
		return num;
	}
}
