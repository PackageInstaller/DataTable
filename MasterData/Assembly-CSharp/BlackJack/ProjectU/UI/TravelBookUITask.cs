using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class TravelBookUITask(string _1) : UITask(typeof(TravelBookUITask).Name)
{
	private List<ConfigDataHomeTravelNoteInfo> m_noteVOs = new List<ConfigDataHomeTravelNoteInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelBookUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeTravelBookUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelBookUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelBookUIController"),
			m_ctrlName = "TravelBookUIController"
		}
	};

	private TravelBookUIController m_uiCtrl;

	private TravelHomeBuilding m_travelBuilding;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask()
	{
		string name = typeof(TravelBookUITask).Name;
		UIIntent uIIntent = new UIIntent(name);
		if (!(UIManager.Instance.StartUITask(uIIntent, true) is TravelBookUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1)
	{
		Debug.Log($"[TravelBookUITask] {_1}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (ConfigDataHomeTravelNoteInfo value in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo().Values)
		{
			if (m_travelBuilding.GetAchievementInfosByNoteId(value.ID).Count > 0)
			{
				CollectSprite(m_assets, value.BookImg);
				CollectSprite(m_assets, value.DescImg);
			}
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as TravelBookUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.HomeTravel_RefreshRedPoint, RefreshView);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024SNb(EventID.HomeTravel_RefreshRedPoint, RefreshView);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshView();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		Quit();
	}

	public void InitData()
	{
		m_noteVOs.Clear();
		m_noteVOs.AddRange(ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo().Values);
		m_travelBuilding = m_playerContext.GamePlayer._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
	}

	public int SortNoteVOsImpl(ConfigDataHomeTravelNoteInfo _1, ConfigDataHomeTravelNoteInfo _1)
	{
		int num = ((m_travelBuilding.GetAchievementInfosByNoteId(_1.ID).Count > 0) ? 1 : 0);
		int num2 = ((m_travelBuilding.GetAchievementInfosByNoteId(_1.ID).Count > 0) ? 1 : 0);
		if (num == num2)
		{
			return _1.ID.CompareTo(_1.ID);
		}
		return -num.CompareTo(num2);
	}

	public void Quit()
	{
		Stop();
		ReturnPrevUITask();
	}

	public void RefreshView()
	{
		m_noteVOs.Sort(SortNoteVOsImpl);
		m_uiCtrl.ShowCards(m_travelBuilding, m_noteVOs, m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
		int allTravelBookAchievementCount = TravelUIUtility.GetAllTravelBookAchievementCount();
		int num = m_noteVOs.Sum((ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo) => m_travelBuilding.GetAchievementInfosByNoteId(configDataHomeTravelNoteInfo.ID).Count);
		TravelUIUtility.SetTravelBookProgressText(m_uiCtrl.m_txtProgress, num, allTravelBookAchievementCount);
	}
}
