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

	public void InitData(ConfigDataHomeTravelCityInfo p1, GameObject p2)
	{
		Config = p1;
		m_isLock = !p1.IsCityUnlock();
		m_bannerImage.sprite = AssetUtility.GetSprite(p1.BannerImg);
		m_nameText.text = p1.Name;
		m_unlockDescText.text = p1.UnlockDesc;
		if (!m_isLock)
		{
			TravelSetHeroUICtrl travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(GameObjectInstanteUtil.Instantiate(p2, m_heroItemDummy1));
			travelSetHeroUICtrl.ActionOnClick = OnHeroClick;
			m_heroCtrlArray[0] = travelSetHeroUICtrl;
			travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(GameObjectInstanteUtil.Instantiate(p2, m_heroItemDummy2));
			travelSetHeroUICtrl.ActionOnClick = OnHeroClick;
			m_heroCtrlArray[1] = travelSetHeroUICtrl;
			travelSetHeroUICtrl = GameObjectUtility.AddControllerToGameObject<TravelSetHeroUICtrl>(GameObjectInstanteUtil.Instantiate(p2, m_heroItemDummy3));
			travelSetHeroUICtrl.ActionOnClick = OnHeroClick;
			m_heroCtrlArray[2] = travelSetHeroUICtrl;
		}
	}

	public void UpdateView(TravelHomeBuilding p1, HomeAutoTravelData p2, int p3)
	{
		m_mainStateCtrl.SetToUIStateExtra(m_isLock ? "Lock" : "Normal");
		HomeTravelCityInfo cityInfo = p1.GetCityInfo(Config.ID);
		UpdateRateLevelInfo(cityInfo, p2, p3);
		if (m_isLock)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			int p4 = 0;
			TravelSetHeroUICtrl.State p5 = TravelSetHeroUICtrl.State.Blank;
			if (p2 != null && i < p2.CharacterIds.Count)
			{
				p4 = p2.CharacterIds.get_Item(i);
				p5 = TravelSetHeroUICtrl.State.Select;
			}
			m_heroCtrlArray[i].UpdateView(p1, p4, p5);
		}
	}

	public void SetSelect(bool p1)
	{
		if (!m_isLock)
		{
			m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Normal");
		}
	}

	private void UpdateRateLevelInfo(HomeTravelCityInfo p1, HomeAutoTravelData p2, int p3)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		m_valueText.text = UIUtility.GetComplexChineseNumber(p1.Level);
		int p4 = 0;
		int p5 = 0;
		string p6 = string.Empty;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1.CityId, p1.Level);
		if (homeTravelCityLevelConf != null)
		{
			p5 = homeTravelCityLevelConf.ProductIntervalTime;
			if (homeTravelCityLevelConf.Product.IsIndexValid(0))
			{
				ItemInfo itemInfo = homeTravelCityLevelConf.Product.get_Item(0);
				p4 = itemInfo.Count;
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				p6 = ((configDataItemInfo != null) ? configDataItemInfo.ItemIcon : string.Empty);
			}
		}
		m_foodIds.Clear();
		m_foodIds.Add(p3);
		double p7 = GameStaticVar.gamePlayer._0024oCe(p1.CityId, p2.CharacterIds, m_foodIds);
		int p8 = TravelUIUtility.CalcSpecialtyHourRateByIntervalTimeAndFixValue(p5, p4, p7);
		TravelUIUtility.SetSpecialtyHourRateTextAndIcon(m_speedText, p8, m_speedIcon, p6);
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

	private void OnHeroClick(int p1)
	{
		if (!m_isLock && ActionOnHeroClick != null)
		{
			ActionOnHeroClick(Config.ID, p1);
		}
	}
}
