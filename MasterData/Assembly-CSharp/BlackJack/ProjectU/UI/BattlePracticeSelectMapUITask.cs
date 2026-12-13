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

	public static BattlePracticeSelectMapUITask StartTask(BattleType _1, Action<int> _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(BattlePracticeSelectMapUITask).Name);
		uIIntentReturnable.SetParam("BattleType", _1);
		uIIntentReturnable.SetParam("OKCallback", _1);
		uIIntentReturnable.SetParam("CancelCallback", _1);
		BattlePracticeSelectMapUITask battlePracticeSelectMapUITask = UIManager.Instance.StartUITask(uIIntentReturnable, true) as BattlePracticeSelectMapUITask;
		if (battlePracticeSelectMapUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(BattlePracticeSelectMapUITask).Name);
		}
		return battlePracticeSelectMapUITask;
	}

	public BattlePracticeSelectMapUITask(string _1)
		: base(_1)
	{
	}

	public static PracticeMapUIData GetPracticeMapInfo(BattleType _1, int _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_ArenaBattle:
		{
			ConfigDataArenaBattlePracticeMapInfo configDataArenaBattlePracticeMapInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattlePracticeMapInfo(_1);
			PracticeMapUIData practiceMapUIData2 = new PracticeMapUIData();
			practiceMapUIData2.battleSceneId = _1;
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
			practiceMapUIData3.battleSceneId = _1;
			foreach (KeyValuePair<int, ConfigDataPeakArenaBattleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBattleInfo())
			{
				if (item.Value.BattleScene_ID == _1)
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
			practiceMapUIData.battleSceneId = _1;
			foreach (KeyValuePair<int, ConfigDataPeakArenaBattleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBattleInfo())
			{
				if (item2.Value.BattleScene_ID == _1)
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			m_mainCtrl.RefreshView(m_mapDatas);
		}
		else
		{
			m_mainCtrl.RefreshView(m_mapDatas);
		}
	}

	private void OnCancelBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
			if (m_cancelCallback != null)
			{
				m_cancelCallback();
			}
		});
	}

	private void OnOkBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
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

	private int MapSorter(PracticeMapUIData _1, PracticeMapUIData _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		if (_1.sort != _1.sort)
		{
			return _1.sort - _1.sort;
		}
		return _1.battleSceneId - _1.battleSceneId;
	}
}
