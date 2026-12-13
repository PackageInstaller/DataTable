using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelSetCityInfoUICtrl : UIControllerBase
{
	private TravelSetHeroUICtrl[] m_heroCtrlArray = new TravelSetHeroUICtrl[3];

	private bool m_isLock;

	private List<int> m_foodIds = new List<int>(1);

	public Action<TravelSetCityInfoUICtrl> ActionOnClick;

	public Action<int, int> ActionOnHeroClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./CityGroup/BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bannerImage;

	[AutoBind("./CityGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./CityGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./CityGroup/LockGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockDescText;

	[AutoBind("./HeroItmDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroItemDummy1;

	[AutoBind("./HeroItmDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroItemDummy2;

	[AutoBind("./HeroItmDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroItemDummy3;

	[AutoBind("./OutPutSpeed/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_speedIcon;

	[AutoBind("./OutPutSpeed/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_speedText;

	public ConfigDataHomeTravelCityInfo Config { get; private set; }

	public bool IsLock => m_isLock;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnClick);
	}

	public void InitData(ConfigDataHomeTravelCityInfo _1, GameObject _1)
	{
		Config = _1;
		m_isLock = !_1.IsCityUnlock();
		m_bannerImage.sprite = AssetUtility.GetSprite(_1.BannerImg);
		m_nameText.text = _1.Name;
		m_unlockDescText.text = _1.UnlockDesc;
		if (!m_isLock)
		{
			TravelSetHeroUICtrl travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(GameObjectInstanteUtil.Instantiate(_1, m_heroItemDummy1));
			travelSetHeroUICtrl.ActionOnClick = OnHeroClick;
			m_heroCtrlArray[0] = travelSetHeroUICtrl;
			travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(GameObjectInstanteUtil.Instantiate(_1, m_heroItemDummy2));
			travelSetHeroUICtrl.ActionOnClick = OnHeroClick;
			m_heroCtrlArray[1] = travelSetHeroUICtrl;
			travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(GameObjectInstanteUtil.Instantiate(_1, m_heroItemDummy3));
			travelSetHeroUICtrl.ActionOnClick = OnHeroClick;
			m_heroCtrlArray[2] = travelSetHeroUICtrl;
		}
	}

	public void UpdateView(TravelHomeBuilding _1, HomeAutoTravelData _1, int _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(m_isLock ? "Lock" : "Normal");
		HomeTravelCityInfo cityInfo = _1.GetCityInfo(Config.ID);
		UpdateRateLevelInfo(cityInfo, _1, _1);
		if (m_isLock)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			int num = 0;
			TravelSetHeroUICtrl.State state = TravelSetHeroUICtrl.State.Blank;
			if (_1 != null && i < _1.CharacterIds.Count)
			{
				num = _1.CharacterIds.get_Item(i);
				state = TravelSetHeroUICtrl.State.Select;
			}
			m_heroCtrlArray[i].UpdateView(_1, num, state);
		}
	}

	public void SetSelect(bool _1)
	{
		if (!m_isLock)
		{
			m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Normal");
		}
	}

	private void UpdateRateLevelInfo(HomeTravelCityInfo _1, HomeAutoTravelData _1, int _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		m_valueText.text = UIUtility.GetComplexChineseNumber(_1.Level);
		int num = 0;
		int num2 = 0;
		string text = string.Empty;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1.CityId, _1.Level);
		if (homeTravelCityLevelConf != null)
		{
			num2 = homeTravelCityLevelConf.ProductIntervalTime;
			if (homeTravelCityLevelConf.Product.IsIndexValid(0))
			{
				ItemInfo itemInfo = homeTravelCityLevelConf.Product.get_Item(0);
				num = itemInfo.Count;
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				text = ((configDataItemInfo != null) ? configDataItemInfo.ItemIcon : string.Empty);
			}
		}
		m_foodIds.Clear();
		m_foodIds.Add(_1);
		double num3 = GameStaticVar.gamePlayer._0024UwD(_1.CityId, _1.CharacterIds, m_foodIds);
		int num4 = TravelUIUtility.CalcSpecialtyHourRateByIntervalTimeAndFixValue(num2, num, num3);
		TravelUIUtility.SetSpecialtyHourRateTextAndIcon(m_speedText, num4, m_speedIcon, text);
	}

	private void OnClick()
	{
		if (m_isLock)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LockedTip);
		}
		else if (ActionOnClick != null)
		{
			ActionOnClick(this);
		}
	}

	private void OnHeroClick(int _1)
	{
		if (!m_isLock && ActionOnHeroClick != null)
		{
			ActionOnHeroClick(Config.ID, _1);
		}
	}
}
