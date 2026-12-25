using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class TravelBookUITask(string p1) : UITask(typeof(TravelBookUITask).Name)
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
		UIIntent p = new UIIntent(name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is TravelBookUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1)
	{
		Debug.Log($"[TravelBookUITask] {p1}");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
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
		Singleton<EventManager>.Instance._0024wob(EventID.HomeTravel_RefreshRedPoint, RefreshView);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeTravel_RefreshRedPoint, RefreshView);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshView();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		Quit();
	}

	public void InitData()
	{
		m_noteVOs.Clear();
		m_noteVOs.AddRange(ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo().Values);
		m_travelBuilding = m_playerContext.GamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
	}

	public int SortNoteVOsImpl(ConfigDataHomeTravelNoteInfo p1, ConfigDataHomeTravelNoteInfo p2)
	{
		int num = ((m_travelBuilding.GetAchievementInfosByNoteId(p1.ID).Count > 0) ? 1 : 0);
		int num2 = ((m_travelBuilding.GetAchievementInfosByNoteId(p2.ID).Count > 0) ? 1 : 0);
		if (num == num2)
		{
			return p1.ID.CompareTo(p2.ID);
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
		int p = m_noteVOs.Sum((ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo) => m_travelBuilding.GetAchievementInfosByNoteId(configDataHomeTravelNoteInfo.ID).Count);
		TravelUIUtility.SetTravelBookProgressText(m_uiCtrl.m_txtProgress, p, allTravelBookAchievementCount);
	}
}
