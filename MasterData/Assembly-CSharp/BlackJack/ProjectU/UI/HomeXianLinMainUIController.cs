using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinMainUIController : UIControllerBase
{
	private string m_tipStr;

	public Action<HomeBuilding> EventFuncClick;

	public Action<HomeBuilding> EventItemClick;

	public Action<StaticActor> EventHeroItemClick;

	private HomeAutoData m_autoData;

	private GameObjectPool<HomeXianLInTravelItemCtrl> m_actorPool = new GameObjectPool<HomeXianLInTravelItemCtrl>();

	private List<HomeXianLinFunItemCtrl> m_funcPool = new List<HomeXianLinFunItemCtrl>();

	private List<HomeXianLinItemBaseCtrl> m_itemCtrls = new List<HomeXianLinItemBaseCtrl>();

	public HomeXianLinStoreItemCtrl m_xianLinStoreCtrl;

	private HomeXianLianCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detaill/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./Detaill/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Detaill/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Detaill/BuildingGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buildingGroup1;

	[AutoBind("./Detaill/BuildingGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buildingGroup2;

	[AutoBind("./Detaill/BuildingGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buildingGroup3;

	[AutoBind("./Detaill/BuildingGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buildingGroup4;

	[AutoBind("./Detaill/XianlingMoveState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_xianlingMoveState;

	[AutoBind("./Detaill/YouliGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_youliGroup;

	[AutoBind("./Detaill/YouliGroup/HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detaill/YouliGroup/HeroScrollView/Viewport/Content/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroItem;

	[AutoBind("./Detaill/YouliGroup/TuoGuanButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_tuoGuanButton;

	[AutoBind("./Detaill/YouliGroup/StopTuoGuanGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_stopTuoGuanGroup;

	[AutoBind("./Detaill/EntryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_entryGroup;

	[AutoBind("./Detaill/EntryGroup/EntrySrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_funcContent;

	[AutoBind("./Detaill/EntryGroup/SettingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_settingButton;

	[AutoBind("./Detaill/EntryGroup/PresentButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_presentButton;

	[AutoBind("./Detaill/EntryGroup/PresentButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bubbleText;

	[AutoBind("./Detaill/EntryGroup/PresentButton/Level/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detaill/EntryGroup/PresentButton/Level", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level;

	[AutoBind("./Detaill/EntryGroup/PresentButton/BubbleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bubbleButton;

	[AutoBind("./Detaill/YouliGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText1;

	[AutoBind("./Detaill/YouliGroup/TitleGroup/TipText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	[AutoBind("./Detaill/YouliGroup/TitleGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_image;

	[AutoBind("./Detaill/PlayerCurrencyPanel/MaterialGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup1;

	[AutoBind("./Detaill/PlayerCurrencyPanel/MaterialGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup2;

	[AutoBind("./Detaill/PlayerCurrencyPanel/MaterialGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup3;

	[AutoBind("./Detaill/PlayerCurrencyPanel/MaterialGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup4;

	[AutoBind("./Detaill/PlayerCurrencyPanel/MaterialGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup5;

	[AutoBind("./Detaill/PlayerCurrencyPanel/MaterialGroup6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup6;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(HomeAutoData _1)
	{
		m_autoData = _1;
		if (m_autoData == null)
		{
			Debug.LogError("In HomeXianLinMainUIController, data is null ~~~");
			return;
		}
		ShowTravelActors();
		ShowFunc();
		ShowContent();
		m_currencyCtrl.Refresh();
		UpdateButtom();
		UpdateMoveState();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddItemCtrl(m_buildingGroup1);
		AddItemCtrl(m_buildingGroup2);
		AddItemCtrl(m_buildingGroup3);
		m_xianLinStoreCtrl = GameObjectUtility.AddControllerToGameObject<HomeXianLinStoreItemCtrl>(m_buildingGroup4.gameObject);
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeAuto);
		});
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<HomeXianLianCurrencyUIController>(m_playerCurrencyPanel);
		m_currencyCtrl.SetHomeList(m_playerCurrencyPanel);
		for (int num = 0; num < m_funcContent.transform.childCount; num++)
		{
			HomeXianLinFunItemCtrl homeXianLinFunItemCtrl = GameObjectUtility.AddControllerToGameObject<HomeXianLinFunItemCtrl>(m_funcContent.transform.GetChild(num).gameObject);
			homeXianLinFunItemCtrl.EventOnClick = OnFuncClick;
			m_funcPool.Add(homeXianLinFunItemCtrl);
		}
		m_actorPool.Setup(m_heroItem.gameObject, m_content);
		m_heroItem.SetActiveSafely(_1: false);
		m_tipStr = m_titleText2.text;
	}

	private void AddItemCtrl(GameObject _1, bool _1 = false)
	{
		HomeXianLinItemBaseCtrl homeXianLinItemBaseCtrl = null;
		homeXianLinItemBaseCtrl = GameObjectUtility.AddControllerToGameObject<HomeXianLinItemCtrl>(_1);
		homeXianLinItemBaseCtrl.EventOnClick = OnItemClick;
		m_itemCtrls.Add(homeXianLinItemBaseCtrl);
	}

	private void UpdateMoveState()
	{
		if (m_autoData.IsAuto)
		{
			GameStaticVar.gamePlayer._0024TVD().IsAutoDataFull();
			bool flag = HomeUtility.IsAutoTravalEnd();
			m_xianlingMoveState.SetToUIStateExtra((m_autoData.TravelDatas.Count > 0 && !flag) ? "1to3" : "1to2");
		}
		else
		{
			m_xianlingMoveState.SetToUIStateExtra("Standby1");
		}
	}

	private void ShowTravelActors()
	{
		TravelHomeBuilding travelHomeBuilding = GameStaticVar.gamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		m_actorPool.Deactive();
		List<HomeAutoTravelData> travelDatas = m_autoData.TravelDatas;
		int num = 0;
		foreach (HomeAutoTravelData item in travelDatas)
		{
			foreach (int characterId in item.CharacterIds)
			{
				bool  = false;
				HomeXianLInTravelItemCtrl homeXianLInTravelItemCtrl = m_actorPool.Allocate(out );
				if ()
				{
					homeXianLInTravelItemCtrl.EventOnClick = OnHeroClick;
				}
				homeXianLInTravelItemCtrl.ShowItem(characterId, travelHomeBuilding);
				num++;
			}
		}
		int num2 = 9;
		int num3 = GameStaticVar.gamePlayer._0024TwD();
		if (num <= num2)
		{
			for (int i = num; i < num2; i++)
			{
				bool _2 = false;
				HomeXianLInTravelItemCtrl homeXianLInTravelItemCtrl2 = m_actorPool.Allocate(out _2);
				if (_2)
				{
					homeXianLInTravelItemCtrl2.EventOnClick = OnHeroClick;
				}
				homeXianLInTravelItemCtrl2.ShowNoState(num3 > i);
			}
		}
		m_titleText1.SetActiveSafely(num == 0);
		m_titleText2.SetActiveSafely(num == 0);
		m_image.SetActiveSafely(num == 0);
		m_titleText2.text = m_tipStr;
		string autoTravelTip = HomeUtility.GetAutoTravelTip();
		if (!string.IsNullOrEmpty(autoTravelTip))
		{
			m_titleText1.SetActiveSafely(_1: true);
			m_titleText2.SetActiveSafely(_1: true);
			m_image.SetActiveSafely(_1: true);
			m_titleText2.text = autoTravelTip;
		}
	}

	private void ShowContent()
	{
		HomeBuildingType[] array = new HomeBuildingType[3]
		{
			HomeBuildingType.HomeBuildingType_Plant,
			HomeBuildingType.HomeBuildingType_Cook,
			HomeBuildingType.HomeBuildingType_Travel
		};
		for (int i = 0; i < array.Length; i++)
		{
			HomeXianLinItemBaseCtrl homeXianLinItemBaseCtrl = m_itemCtrls.get_Item(i);
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(array[i]);
			homeXianLinItemBaseCtrl.ShowItem(homeBuilding);
		}
		m_xianLinStoreCtrl.ShowItem(m_autoData);
	}

	private void ShowFunc()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo())
		{
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024iVD<HomeBuilding>(item.Key);
			if (homeBuilding != null && homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.GetLevel()) != null)
			{
				HomeXianLinFunItemCtrl valueSafely = m_funcPool.GetValueSafely(num);
				if (valueSafely != null)
				{
					valueSafely.ShowItem(homeBuilding);
					num++;
				}
			}
		}
	}

	private void UpdateButtom()
	{
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit) - GameStaticVar.gamePlayer._0024VVD();
		m_levelText.text = UIUtility.GetComplexChineseNumber(num);
		m_levelText.SetActiveSafely(num != 0);
		m_level.SetActiveSafely(num != 0);
		CommonUIStateController component = m_tuoGuanButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(m_autoData.IsAuto ? "Stop" : "Continue");
		}
		IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> source = GameStaticVar.gamePlayer._0024LVD();
		int count = 0;
		source.ForEach((KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) =>
		{
			if (keyValuePair.Value.HasGift)
			{
				count++;
			}
		});
		m_bubbleText.text = count.ToString();
		m_bubbleButton.SetActiveSafely(count > 0);
		m_bubbleText.SetActiveSafely(count > 0);
	}

	private void OnFuncClick(HomeBuilding _1)
	{
		if (EventFuncClick != null)
		{
			EventFuncClick(_1);
		}
	}

	private void OnHeroClick(StaticActor _1)
	{
		if (EventHeroItemClick != null)
		{
			EventHeroItemClick(_1);
		}
	}

	private void OnItemClick(HomeBuilding _1)
	{
		if (EventItemClick != null)
		{
			EventItemClick(_1);
		}
	}
}
