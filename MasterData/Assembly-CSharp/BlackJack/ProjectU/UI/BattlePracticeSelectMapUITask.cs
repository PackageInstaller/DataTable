using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class BattlePracticeSelectMapUITask : UITask
{
	private const string s_keyBattleType = "BattleType";

	private const string s_keyOkCallback = "OKCallback";

	private const string s_keyCancelCallback = "CancelCallback";

	private BattleType m_battleType;

	private Action<int> m_okCallback;

	private Action m_cancelCallback;

	private BattlePracticeSelectMapUIController m_mainCtrl;

	private List<PracticeMapUIData> m_mapDatas = new List<PracticeMapUIData>();

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattlePracticeSelectMapUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/ChooseBattlefieldPanel.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePracticeSelectMapUILayer",
			m_attachPath = "./",
			m_ctrlName = "BattlePracticeSelectMapUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePracticeSelectMapUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattlePracticeSelectMapUITask StartTask(BattleType p1, Action<int> p2, Action p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(BattlePracticeSelectMapUITask).Name);
		uIIntentReturnable.SetParam("BattleType", p1);
		uIIntentReturnable.SetParam("OKCallback", p2);
		uIIntentReturnable.SetParam("CancelCallback", p3);
		BattlePracticeSelectMapUITask battlePracticeSelectMapUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as BattlePracticeSelectMapUITask;
		if (battlePracticeSelectMapUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(BattlePracticeSelectMapUITask).Name);
		}
		return battlePracticeSelectMapUITask;
	}

	public BattlePracticeSelectMapUITask(string p1)
		: base(p1)
	{
	}

	public static PracticeMapUIData GetPracticeMapInfo(BattleType p1, int p2)
	{
		switch (p1)
		{
		case BattleType.BattleType_ArenaBattle:
		{
			ConfigDataArenaBattlePracticeMapInfo configDataArenaBattlePracticeMapInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattlePracticeMapInfo(p2);
			PracticeMapUIData practiceMapUIData2 = new PracticeMapUIData();
			practiceMapUIData2.battleSceneId = p2;
			if (configDataArenaBattlePracticeMapInfo != null)
			{
				practiceMapUIData2.name = configDataArenaBattlePracticeMapInfo.MapName;
				practiceMapUIData2.desc = configDataArenaBattlePracticeMapInfo.Desc;
				practiceMapUIData2.minMap = configDataArenaBattlePracticeMapInfo.MapImage;
				practiceMapUIData2.sort = configDataArenaBattlePracticeMapInfo.Sort;
			}
			return practiceMapUIData2;
		}
		case BattleType.BattleType_PeakArena:
		{
			PracticeMapUIData practiceMapUIData3 = new PracticeMapUIData();
			practiceMapUIData3.battleSceneId = p2;
			foreach (KeyValuePair<int, ConfigDataPeakArenaBattleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBattleInfo())
			{
				if (item.Value.BattleScene_ID == p2)
				{
					practiceMapUIData3.name = item.Value.MapName;
					practiceMapUIData3.desc = item.Value.Desc;
					practiceMapUIData3.minMap = item.Value.MapImage;
					practiceMapUIData3.sort = item.Key;
					break;
				}
			}
			return practiceMapUIData3;
		}
		case BattleType.BattleType_PeakArenaPlus:
		case BattleType.BattleType_PeakArenaOldWorld:
		{
			PracticeMapUIData practiceMapUIData = new PracticeMapUIData();
			practiceMapUIData.battleSceneId = p2;
			foreach (KeyValuePair<int, ConfigDataPeakArenaBattleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBattleInfo())
			{
				if (item2.Value.BattleScene_ID == p2)
				{
					practiceMapUIData.name = item2.Value.MapName;
					practiceMapUIData.desc = item2.Value.Desc;
					practiceMapUIData.minMap = item2.Value.MapImage;
					practiceMapUIData.sort = item2.Key;
					break;
				}
			}
			return practiceMapUIData;
		}
		default:
			return null;
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_battleType = uIIntentCustom.GetStructParam<BattleType>("BattleType");
			m_okCallback = uIIntentCustom.GetClassParam<Action<int>>("OKCallback");
			m_cancelCallback = uIIntentCustom.GetClassParam<Action>("CancelCallback");
		}
		else
		{
			m_battleType = BattleType.BattleType_ArenaBattle;
			m_okCallback = null;
			m_cancelCallback = null;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		m_okCallback = null;
		m_cancelCallback = null;
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as BattlePracticeSelectMapUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_cancelBtn", OnCancelBtnClick);
			m_mainCtrl.SetButtonClickListener("m_okBtn", OnOkBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
		_ = (bool)m_mainCtrl;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			m_mainCtrl.RefreshView(m_mapDatas);
		}
		else
		{
			m_mainCtrl.RefreshView(m_mapDatas);
		}
	}

	private void OnCancelBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
			if (m_cancelCallback != null)
			{
				m_cancelCallback();
			}
		});
	}

	private void OnOkBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
			if (m_okCallback != null)
			{
				m_okCallback(m_mainCtrl.selectBattleScene);
			}
		});
	}

	private void UpdateData()
	{
		m_mapDatas.Clear();
		if (m_battleType == BattleType.BattleType_ArenaBattle)
		{
			foreach (int arenaBattleScene in ConfigDataLoader.Instance.GetArenaBattleScenes())
			{
				PracticeMapUIData practiceMapInfo = GetPracticeMapInfo(m_battleType, arenaBattleScene);
				if (practiceMapInfo != null)
				{
					m_mapDatas.Add(practiceMapInfo);
				}
			}
		}
		else if (m_battleType == BattleType.BattleType_PeakArena)
		{
			foreach (int peakArenaBattleScene in ConfigDataLoader.Instance.GetPeakArenaBattleScenes())
			{
				PracticeMapUIData practiceMapInfo2 = GetPracticeMapInfo(m_battleType, peakArenaBattleScene);
				if (practiceMapInfo2 != null)
				{
					m_mapDatas.Add(practiceMapInfo2);
				}
			}
		}
		else if (m_battleType == BattleType.BattleType_PeakArenaPlus || m_battleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			foreach (int peakArenaBattleScene2 in ConfigDataLoader.Instance.GetPeakArenaBattleScenes())
			{
				PracticeMapUIData practiceMapInfo3 = GetPracticeMapInfo(m_battleType, peakArenaBattleScene2);
				if (practiceMapInfo3 != null)
				{
					m_mapDatas.Add(practiceMapInfo3);
				}
			}
		}
		m_mapDatas.Sort(MapSorter);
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
