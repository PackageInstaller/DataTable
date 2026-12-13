using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryUITask : UITask
{
	public class RecordUIData
	{
		public int heroMatchNum;

		public PassLevelRecordSummaryInfo info;
	}

	private BattleType m_battleType;

	private int m_battleSceneId;

	private List<int> m_myTeamCharIds;

	private List<PassLevelRecordSummaryInfo> m_recordInfos;

	private List<RecordUIData> m_recordDatas = new List<RecordUIData>();

	public static BattleHistoryParam m_battleHistoryParam;

	private BattleHistoryUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleHistoryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/PassChapterRecordPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleHistoryUI",
			m_attachPath = "./",
			m_ctrlName = "BattleHistoryUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleHistoryUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void ReqAndStartTask(UIIntent _1, BattleType _1, int _1, List<int> _1, Action _1 = null)
	{
		UIIntentReturnable intent = new UIIntentReturnable(_1, typeof(BattleHistoryUITask).Name);
		if (m_battleHistoryParam == null || m_battleHistoryParam.battleSceneId != _1 || m_battleHistoryParam.battleType != _1)
		{
			new BattleHistoryReqNetTask(_1, _1).Send((BattleHistoryReqNetTask battleHistoryReqNetTask) =>
			{
				if (battleHistoryReqNetTask.Result == 0)
				{
					m_battleHistoryParam = new BattleHistoryParam
					{
						m_myTeamCharIds = _1,
						battleSceneId = battleHistoryReqNetTask.battleSceneId,
						battleType = battleHistoryReqNetTask.battleType,
						recordSummaryInfos = battleHistoryReqNetTask.recordSummaryInfos
					};
					if (!(UIManager.Instance.StartUITask(intent, _1: true, _1: false, _1) is BattleHistoryUITask))
					{
						Debug.LogErrorFormat("{0} start failed!", typeof(BattleHistoryUITask).Name);
					}
				}
				else if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (!(UIManager.Instance.StartUITask(intent, _1: true, _1: false, _1) is BattleHistoryUITask))
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(BattleHistoryUITask).Name);
		}
	}

	public BattleHistoryUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		m_battleHistoryParam = null;
		base.OnStop();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		m_myTeamCharIds = m_battleHistoryParam.m_myTeamCharIds;
		m_battleType = m_battleHistoryParam.battleType;
		m_battleSceneId = m_battleHistoryParam.battleSceneId;
		m_recordInfos = m_battleHistoryParam.recordSummaryInfos;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as BattleHistoryUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.EventOnReplayRecord += OnEventReplayRecord;
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnReplayRecord -= OnEventReplayRecord;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateDatas();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.m_rootCanvasGroup.alpha = 0f;
			m_mainCtrl.RefreshView(m_recordDatas, _1: true);
			ExecAfterTicks(() =>
			{
				m_mainCtrl.m_rootCanvasGroup.alpha = 1f;
				m_mainCtrl.m_scrollRect.enabled = false;
				PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true), _1: true, delegate
				{
					m_mainCtrl.m_scrollRect.enabled = true;
				});
			}, 1uL);
		}
		else
		{
			m_mainCtrl.RefreshView(m_recordDatas, _1: false);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEventReplayRecord(PassLevelRecordSummaryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		ulong instanceId = _1.InstanceId;
		Debug.Log($"点击回放：{instanceId}");
		new BattleHistoryBattleRecordReqNetTask(m_battleType, m_battleSceneId, instanceId).Send((BattleHistoryBattleRecordReqNetTask battleHistoryBattleRecordReqNetTask) =>
		{
			if (battleHistoryBattleRecordReqNetTask.Result == 0)
			{
				Action action = () =>
				{
					BattleReplayContext context = new BattleReplayContext
					{
						battleType = battleHistoryBattleRecordReqNetTask.battleType,
						battleRecord = battleHistoryBattleRecordReqNetTask.battleRecord,
						battleSceneId = battleHistoryBattleRecordReqNetTask.battleSceneId,
						skipPreCutScene = true,
						skipPostCutScene = true,
						skipDialog = true,
						isReplayReport = true,
						isAutoReplay = true,
						reportSource = 11,
						actionOnBattleEndCustom = EventOnReplayEnd
					};
					if (UIManager.Instance.FindUITaskWithName(typeof(BattleResultUITask).Name) is BattleResultUITask battleResultUITask)
					{
						UIIntentCustom obj = battleResultUITask.CurrentIntent as UIIntentCustom;
						BattleResultDataCollection classParam = obj.GetClassParam<BattleResultDataCollection>("Collection");
						Action classParam2 = obj.GetClassParam<Action>("actionOnEnd");
						BattleResultBase classParam3 = obj.GetClassParam<BattleResultBase>("battleResult");
						context.customParamDict = new Dictionary<string, object>();
						context.customParamDict.set_Item("Collection", (object)classParam);
						context.customParamDict.set_Item("actionOnEnd", (object)classParam2);
						context.customParamDict.set_Item("battleResult", (object)classParam3);
					}
					LoadingUITask.StartLoadingUITask(LoadingType.Black, () =>
					{
						UIManager.Instance.StopUITask(typeof(BattleResultUITask).Name);
						Stop();
						ReplayReportUITask.StartTask(null);
						Singleton<BattleManager>.Instance.StartBattle(context, _1: false);
					});
				};
				ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
				if (configDataVersionInfo != null && configDataVersionInfo.Value != battleHistoryBattleRecordReqNetTask.battleRecord.m_version)
				{
					MessageBox.Show(StringTableId.StringTableId_ArenaBattleReportVersionNotMatching, action, null);
				}
				else
				{
					action();
				}
			}
		});
	}

	private void EventOnReplayEnd(BattleReplayContext _1)
	{
		Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
		UIManager.Instance.StopUITask(typeof(ReplayReportUITask).Name);
		if (_1.customParamDict == null)
		{
			return;
		}
		BattleResultDataCollection collection = _1.customParamDict.get_Item("Collection") as BattleResultDataCollection;
		Action action = _1.customParamDict.get_Item("actionOnEnd") as Action;
		BattleResultBase battleResultBase = _1.customParamDict.get_Item("battleResult") as BattleResultBase;
		BattleResultUITask.Show(collection, action, (bool flag) =>
		{
			if (flag)
			{
				List<int> charIdList = new List<int>();
				collection.actorInfoList.ForEach((BattleResultDataCollection.ActorResultInfo actorResultInfo) =>
				{
					charIdList.Add(actorResultInfo.id);
				});
				ReqAndStartTask(null, collection.battleType, collection.battleConfigId, charIdList);
			}
		}, battleResultBase);
	}

	private void UpdateDatas()
	{
		m_recordDatas.Clear();
		if (m_recordInfos != null)
		{
			for (int i = 0; i < m_recordInfos.Count; i++)
			{
				if (m_recordInfos.get_Item(i) != null)
				{
					RecordUIData recordUIData = new RecordUIData();
					m_recordDatas.Add(recordUIData);
					recordUIData.info = m_recordInfos.get_Item(i);
					recordUIData.heroMatchNum = GetHeroMatchNum(m_recordInfos.get_Item(i).CharInfoList);
				}
			}
			m_recordDatas.Sort(RecordDataSorter);
		}
		for (int num = m_recordDatas.Count - 1; num >= 20; num--)
		{
			m_recordDatas.RemoveAt(num);
		}
	}

	private int RecordDataSorter(RecordUIData _1, RecordUIData _1)
	{
		if (_1 == null || _1.info == null)
		{
			return -1;
		}
		if (_1 == null || _1.info == null)
		{
			return 1;
		}
		if (_1.heroMatchNum != _1.heroMatchNum)
		{
			return _1.heroMatchNum - _1.heroMatchNum;
		}
		if (_1.info.BattlePower != _1.info.BattlePower)
		{
			return _1.info.BattlePower - _1.info.BattlePower;
		}
		if (_1.info.TurnCount != _1.info.TurnCount)
		{
			return _1.info.TurnCount - _1.info.TurnCount;
		}
		return (int)(_1.info.InstanceId - _1.info.InstanceId);
	}

	private int GetHeroMatchNum(List<PassLevelRecordCharInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		if (m_myTeamCharIds == null || m_myTeamCharIds.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			if (m_myTeamCharIds.Contains(_1.get_Item(i).CharId))
			{
				num++;
			}
		}
		return num;
	}
}
