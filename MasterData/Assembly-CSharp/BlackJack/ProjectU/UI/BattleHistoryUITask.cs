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

	public static void ReqAndStartTask(UIIntent p1, BattleType p2, int p3, List<int> p4, Action p5 = null)
	{
		UIIntentReturnable intent = new UIIntentReturnable(p1, typeof(BattleHistoryUITask).Name);
		if (m_battleHistoryParam == null || m_battleHistoryParam.battleSceneId != p3 || m_battleHistoryParam.battleType != p2)
		{
			new BattleHistoryReqNetTask(p2, p3).Send((BattleHistoryReqNetTask battleHistoryReqNetTask) =>
			{
				if (battleHistoryReqNetTask.Result == 0)
				{
					m_battleHistoryParam = new BattleHistoryParam
					{
						m_myTeamCharIds = p4,
						battleSceneId = battleHistoryReqNetTask.battleSceneId,
						battleType = battleHistoryReqNetTask.battleType,
						recordSummaryInfos = battleHistoryReqNetTask.recordSummaryInfos
					};
					if (!(UIManager.Instance.StartUITask(intent, p2: true, p3: false, p5) is BattleHistoryUITask))
					{
						Debug.LogErrorFormat("{0} start failed!", typeof(BattleHistoryUITask).Name);
					}
				}
				else if (p5 != null)
				{
					p5();
				}
			});
		}
		else if (!(UIManager.Instance.StartUITask(intent, p2: true, p3: false, p5) is BattleHistoryUITask))
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(BattleHistoryUITask).Name);
		}
	}

	public BattleHistoryUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		m_battleHistoryParam = null;
		base.OnStop();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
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
			m_mainCtrl.RefreshView(m_recordDatas, p2: true);
			ExecAfterTicks(() =>
			{
				m_mainCtrl.m_rootCanvasGroup.alpha = 1f;
				m_mainCtrl.m_scrollRect.enabled = false;
				PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
				{
					m_mainCtrl.m_scrollRect.enabled = true;
				});
			}, 1uL);
		}
		else
		{
			m_mainCtrl.RefreshView(m_recordDatas, p2: false);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEventReplayRecord(PassLevelRecordSummaryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		ulong instanceId = p1.InstanceId;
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
						Singleton<BattleManager>.Instance.StartBattle(context, p2: false);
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

	private void EventOnReplayEnd(BattleReplayContext p1)
	{
		Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
		UIManager.Instance.StopUITask(typeof(ReplayReportUITask).Name);
		if (p1.customParamDict == null)
		{
			return;
		}
		BattleResultDataCollection collection = p1.customParamDict.get_Item("Collection") as BattleResultDataCollection;
		Action p2 = p1.customParamDict.get_Item("actionOnEnd") as Action;
		BattleResultBase p3 = p1.customParamDict.get_Item("battleResult") as BattleResultBase;
		BattleResultUITask.Show(collection, p2, (bool flag) =>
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
		}, p3);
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

	private int RecordDataSorter(RecordUIData p1, RecordUIData p2)
	{
		if (p2 == null || p2.info == null)
		{
			return -1;
		}
		if (p1 == null || p1.info == null)
		{
			return 1;
		}
		if (p1.heroMatchNum != p2.heroMatchNum)
		{
			return p2.heroMatchNum - p1.heroMatchNum;
		}
		if (p1.info.BattlePower != p2.info.BattlePower)
		{
			return p2.info.BattlePower - p1.info.BattlePower;
		}
		if (p1.info.TurnCount != p2.info.TurnCount)
		{
			return p1.info.TurnCount - p2.info.TurnCount;
		}
		return (int)(p2.info.InstanceId - p1.info.InstanceId);
	}

	private int GetHeroMatchNum(List<PassLevelRecordCharInfo> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return 0;
		}
		if (m_myTeamCharIds == null || m_myTeamCharIds.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < p1.Count; i++)
		{
			if (m_myTeamCharIds.Contains(p1.get_Item(i).CharId))
			{
				num++;
			}
		}
		return num;
	}
}
