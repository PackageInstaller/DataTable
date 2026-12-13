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
		List<ItemInfo> list = GameStaticVar.gamePlayer._0024WSd(m_itemInfo, m_ownerTask.FoodId);
		m_currencyCtrl.RefreshAddItems(list);
	}

	public override void Clear()
	{
		base.Clear();
		m_ownerTask = null;
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void InitData(HomeXianLianTravelSetUITask _1)
	{
		m_ownerTask = _1;
		m_currencyCtrl.SetBelongTask(_1);
	}

	public void UpdateView(bool _1)
	{
		if (_1)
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
		UpdateHeroView(_1);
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

	private void OnCityInfoClick(TravelSetCityInfoUICtrl _1)
	{
		if (m_selectCityInfoCtrl == _1)
		{
			return;
		}
		m_selectCityInfoCtrl = _1;
		foreach (TravelSetCityInfoUICtrl item in m_cityInfoUICtrlPool)
		{
			item.SetSelect(item == m_selectCityInfoCtrl);
		}
	}

	private void OnCityInfoHeroClick(int _1, int _1)
	{
		HomeAutoTravelData travelData = GetTravelData(_1);
		if (travelData != null && travelData.CharacterIds.Remove(_1))
		{
			if (m_heroInTravel.Contains(_1))
			{
				m_heroInTravel.Remove(_1);
			}
			UpdateCityInfoView();
			UpdateHeroView();
			UpdatePeopleNumInfo();
			RefreshCurrency();
		}
	}

	private HomeAutoTravelData GetTravelData(int _1)
	{
		foreach (HomeAutoTravelData travelData in m_ownerTask.TravelDatas)
		{
			if (travelData.CityId == _1)
			{
				return travelData;
			}
		}
		return null;
	}

	private void UpdateHeroView(bool _1 = false)
	{
		m_fullLevelActors.Clear();
		m_unFullLevelActors.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024AhD())
		{
			int num = item._0024QeC();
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
		m_heroScrollView.RefillCells((!_1) ? m_heroScrollView.StartItemIndex : 0, _1);
	}

	public int SortHeroes(IStaticActor _1, IStaticActor _1)
	{
		int num = _1._0024QeC();
		int num2 = _1._0024QeC();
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
		int num3 = (int)_1._0024IbC();
		int num4 = (int)_1._0024IbC();
		if (num3 != num4)
		{
			return -num3.CompareTo(num4);
		}
		return -num.CompareTo(num2);
	}

	private void OnActorItemCreate(string _1, GameObject _1)
	{
		TravelSetHeroUICtrl travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(_1);
		travelSetHeroUICtrl.Init(travelSetHeroUICtrl);
		travelSetHeroUICtrl.EventOnUIItemNeedFill = OnHeroItemNeedFill;
		travelSetHeroUICtrl.ActionOnClick = OnHeroItemClick;
	}

	private void OnHeroItemNeedFill(UIControllerBase _1)
	{
		TravelSetHeroUICtrl travelSetHeroUICtrl = _1 as TravelSetHeroUICtrl;
		if (!(travelSetHeroUICtrl == null))
		{
			int itemIndex = _1.gameObject.GetComponent<ScrollItemBaseUIController>().ItemIndex;
			int num = m_allActors.get_Item(itemIndex)._0024QeC();
			travelSetHeroUICtrl.UpdateView(m_ownerTask.TravelBuilding, num, TravelSetHeroUICtrl.State.Normal);
		}
	}

	private void OnHeroItemClick(int _1)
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
		travelData.CharacterIds.Add(_1);
		if (!m_heroInTravel.Contains(_1))
		{
			m_heroInTravel.Add(_1);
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
		int num = GameStaticVar.gamePlayer._0024TwD();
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
		int num = GameStaticVar.gamePlayer._0024TwD();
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
