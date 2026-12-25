using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public class PeakArenaMapsUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaMapsUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/SeasonBattlefieldPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaMapsUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaMapsUICtrl"),
			m_ctrlName = ""
		}
	};

	private PeakArenaMapsUICtrl m_mainCtrl;

	private List<PracticeMapUIData> m_mapDatas = new List<PracticeMapUIData>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("openPeakArenaMapsUITask", "打开流火地图查看界面", new string[] { })]
	public static PeakArenaMapsUITask StartTask(UIIntent p1 = null)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(PeakArenaMapsUITask).Name);
		return UIManager.Instance.StartUITask(p2) as PeakArenaMapsUITask;
	}

	public PeakArenaMapsUITask(string p1)
		: base(typeof(PeakArenaMapsUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_mapDatas.Clear();
		foreach (int arenaBattleScene in ConfigDataLoader.Instance.GetArenaBattleScenes())
		{
			PracticeMapUIData practiceMapInfo = BattlePracticeSelectMapUITask.GetPracticeMapInfo(BattleType.BattleType_PeakArena, arenaBattleScene);
			if (practiceMapInfo != null)
			{
				m_mapDatas.Add(practiceMapInfo);
			}
		}
		m_mapDatas.Sort(MapSorter);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaMapsUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseClick);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_mapDatas);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private int MapSorter(PracticeMapUIData p1, PracticeMapUIData p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		if (p1.sort != p2.sort)
		{
			return p1.sort - p2.sort;
		}
		return p1.battleSceneId - p2.battleSceneId;
	}
}
