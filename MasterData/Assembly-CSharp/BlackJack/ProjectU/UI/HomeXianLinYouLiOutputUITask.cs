using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinYouLiOutputUITask(string _1) : UITask("HomeXianLinYouLiOutputUITask")
{
	private HomeXianLinYouLiOutputUIController m_mainUICtrl;

	private List<HomeXianLinYouLiOutputItemController.OutputInfo> m_outputInfoList = new List<HomeXianLinYouLiOutputItemController.OutputInfo>();

	private const string TaskName = "HomeXianLinYouLiOutputUITask";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeXianLinYouLiOutputUILayer",
			m_isUILayer = true,
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuaJingXianLing_ABS/HuaJingXianLingYouliOutPutUIPrefab.prefab"
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "HomeXianLinYouLiOutputUIController",
			m_attachLayerName = "HomeXianLinYouLiOutputUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeXianLinYouLiOutputUIController")
		}
	};

	public static HomeXianLinYouLiOutputUITask StartUITask()
	{
		UIIntent uIIntent = new UIIntent("HomeXianLinYouLiOutputUITask");
		if (!(UIManager.Instance.StartUITask(uIIntent, true) is HomeXianLinYouLiOutputUITask result))
		{
			Debug.LogError("start HomeXianLinYouLiOutputUITask failure");
			return null;
		}
		return result;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as HomeXianLinYouLiOutputUIController;
			m_mainUICtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024TVD();
		List<HomeAutoTravelData> list = new List<HomeAutoTravelData>();
		if (homeAutoData != null && homeAutoData.TravelDatas.Capacity != 0)
		{
			list = homeAutoData.TravelDatas;
		}
		TravelHomeBuilding travelHomeBuilding = m_playerContext.GamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeAutoTravelData item2 in list)
		{
			int cityId = item2.CityId;
			ConfigDataHomeTravelCityInfo configDataHomeTravelCityInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(cityId);
			string cityName = ConfigDataUtils._0024kGb(configDataHomeTravelCityInfo.NameLoc);
			int level = travelHomeBuilding.GetCityInfo(cityId).Level;
			TravelUIUtility.GetSpecialtyHourRateAndIcon(cityId, level, out var _, out var _2);
			string cityLevelStr = ConfigDataUtils._0024KGb((StringTableId)(114 + level));
			List<int> list2 = new List<int> { homeAutoData.FoodId };
			HomeXianLinYouLiOutputItemController.OutputInfo item = new HomeXianLinYouLiOutputItemController.OutputInfo
			{
				m_cityName = cityName,
				m_cityLevelStr = cityLevelStr,
				m_outputEfficiency = GetHourRate(cityId, level, item2.CharacterIds, list2),
				m_cityIcon = AssetUtility.GetSprite(configDataHomeTravelCityInfo.BannerImg),
				m_productIcon = AssetUtility.GetSprite(_2)
			};
			m_outputInfoList.Add(item);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_outputInfoList);
	}

	private int GetHourRate(int _1, int _1, List<int> _1, List<int> _1)
	{
		int num = 0;
		int num2 = 0;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, _1);
		if (homeTravelCityLevelConf != null)
		{
			num2 = homeTravelCityLevelConf.ProductIntervalTime;
			if (homeTravelCityLevelConf.Product.IsIndexValid(0))
			{
				num = homeTravelCityLevelConf.Product.get_Item(0).Count;
			}
		}
		double num3 = m_playerContext.GamePlayer._0024UwD(_1, _1, _1);
		return TravelUIUtility.CalcSpecialtyHourRateByIntervalTimeAndFixValue(num2, num, num3);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}
}
