using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class HomeXianLianTravelSetUITask : UITask
{
	private HashSet<int> m_hasId = new HashSet<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeXianLianTravelSetUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuaJingXianLing_ABS/HuaJingXianLingYouliUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeXianLianTravelSetUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeXianLianTravelSetUICtrl"),
			m_ctrlName = "HomeXianLianTravelSetUICtrl"
		}
	};

	private HomeXianLianTravelSetUICtrl m_mainCtrl;

	private int m_foodId = -1;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public int FoodId => m_foodId;

	public TravelHomeBuilding TravelBuilding { get; private set; }

	public List<HomeAutoTravelData> TravelDatas { get; private set; }

	public static HomeXianLianTravelSetUITask StartTask(UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HomeXianLianTravelSetUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HomeXianLianTravelSetUITask;
	}

	public HomeXianLianTravelSetUITask(string _1)
		: base(typeof(HomeXianLianTravelSetUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as HomeXianLianTravelSetUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_gotoBtn", OnGotoClick);
			m_mainCtrl.SetButtonClickListener("m_dishButton", OnDishSelectClick);
			m_mainCtrl.InitData(this);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			return true;
		}
		return base.IsNeedUpdateDataCache();
	}

	protected override void UpdateDataCache()
	{
		if (TravelDatas == null)
		{
			TravelDatas = new List<HomeAutoTravelData>();
		}
		TravelBuilding = m_playerContext.GamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		TravelDatas.Clear();
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityInfo())
		{
			HomeAutoTravelData homeAutoTravelData = new HomeAutoTravelData();
			homeAutoTravelData.CityId = item.Key;
			TravelDatas.Add(homeAutoTravelData);
		}
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024TVD();
		if (homeAutoData == null)
		{
			return;
		}
		foreach (HomeAutoTravelData travelData in homeAutoData.TravelDatas)
		{
			foreach (HomeAutoTravelData travelData2 in TravelDatas)
			{
				if (travelData2.CityId == travelData.CityId)
				{
					travelData2.CopyFrom(travelData);
					break;
				}
			}
		}
		m_foodId = homeAutoData.FoodId;
		if (m_foodId == 0)
		{
			m_foodId = GameStaticVar.gamePlayer._0024uVD().GetValueSafely(0, 402083301);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(flag);
	}

	private void OnGotoClick(UIControllerBase _1)
	{
		if (NeedSendNet())
		{
			Dispatch();
		}
		else
		{
			Close();
		}
	}

	private bool NeedSendNet()
	{
		List<HomeAutoTravelData> list = new List<HomeAutoTravelData>();
		foreach (HomeAutoTravelData travelData in TravelDatas)
		{
			if (travelData.CharacterIds.Count > 0)
			{
				list.Add(travelData);
			}
		}
		HomeAutoData homeAutoData = GameStaticVar.gamePlayer._0024TVD();
		List<HomeAutoTravelData> travelDatas = homeAutoData.TravelDatas;
		bool flag = travelDatas == null || travelDatas.Count != list.Count || m_foodId != homeAutoData.FoodId;
		if (!flag)
		{
			Dictionary<int, HomeAutoTravelData> dictionary = new Dictionary<int, HomeAutoTravelData>(list.Count);
			foreach (HomeAutoTravelData item in list)
			{
				dictionary.set_Item(item.CityId, item);
			}
			foreach (HomeAutoTravelData item2 in travelDatas)
			{
				if (!dictionary.TryGetValue(item2.CityId, out var value))
				{
					flag = true;
					break;
				}
				if (!value.Equal(item2))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	private void Dispatch()
	{
		List<HomeAutoTravelData> tempDatas = new List<HomeAutoTravelData>();
		foreach (HomeAutoTravelData travelData in TravelDatas)
		{
			if (travelData.CharacterIds.Count > 0)
			{
				tempDatas.Add(travelData);
			}
		}
		if (!GameStaticVar.gamePlayer._0024SVD(m_foodId, tempDatas, out var ))
		{
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			return;
		}
		HomeUtility.CheckAutoReward(() =>
		{
			HomeAutoDataUpdateReqNetTask homeAutoDataUpdateReqNetTask = new HomeAutoDataUpdateReqNetTask(m_foodId, tempDatas);
			homeAutoDataUpdateReqNetTask.EventOnStop += (Task task) =>
			{
				if (task is HomeAutoDataUpdateReqNetTask { Result: 0, RewardItems: var rewardItems })
				{
					if (!rewardItems.IsNullOrEmpty())
					{
						ShowRewardUITask.StartUITask(rewardItems, _1: false, () =>
						{
							Close();
						});
					}
					else
					{
						Close();
					}
					Singleton<EventManager>.Instance._0024RNb(EventID.HomeAuto_Update);
				}
			};
			homeAutoDataUpdateReqNetTask.Start();
		});
	}

	private void OnDishSelectClick(UIControllerBase _1)
	{
		HomeXianLinDishUITask.StartUITask(m_foodId, (int foodId) =>
		{
			m_foodId = foodId;
			m_mainCtrl.UpdateView(_1: false);
		});
	}

	private void OnCloseCb(UIControllerBase _1)
	{
		if (NeedSendNet())
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeXianLinTip), Close, null);
		}
		else
		{
			Close();
		}
	}

	protected void Close()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}
}
