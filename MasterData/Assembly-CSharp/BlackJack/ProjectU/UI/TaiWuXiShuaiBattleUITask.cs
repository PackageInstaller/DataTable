using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBattleUITask(string _1) : UITask(_1)
{
	private enum BattleUIState
	{
		Prepare,
		Requesting,
		Playing,
		Finished
	}

	private const int SlotCount = 3;

	private const string ParamEntryId = "EntryId";

	private const string ParamMapId = "MapId";

	private const string ParamMasterNodeId = "MasterNodeId";

	private const string BattlePrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuBattleUIPrefab.prefab";

	private int m_entryId;

	private int m_mapId;

	private int m_masterNodeId;

	private int m_logIndex;

	private int m_speed = 1;

	private float m_delay;

	private float m_finishDelay;

	private BattleUIState m_state;

	private List<long> m_selectedCricketUids;

	private TaiWuXiShuaiEntryInfo m_entryInfo;

	private TaiWuXiShuaiDuelFlowContext m_flow;

	private TaiWuXiShuaiBattleReplayResult m_replay;

	private ConfigDataTaiWuXiShuaiMasterNodeInfo m_masterConfig;

	private ConfigDataTaiWuXiShuaiBattleConstInfo m_battleConstConfig;

	private TaiWuXiShuaiBattleUIController m_mainCtrl;

	private readonly List<TaiWuXiShuaiCricketInfo> m_selectedCrickets = new List<TaiWuXiShuaiCricketInfo>(3);

	private readonly List<TaiWuXiShuaiCricketInfo> m_enemyCrickets = new List<TaiWuXiShuaiCricketInfo>(3);

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiBattleLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuBattleUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiBattleLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiBattleUIController"),
			m_ctrlName = "TaiWuXiShuaiBattleUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiBattleUITask StartUITask(int _1, int _1, int _1, UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TaiWuXiShuaiBattleUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		uIIntentReturnable.SetParam("MapId", _1);
		uIIntentReturnable.SetParam("MasterNodeId", _1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DouQuQu");
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, null, _1) as TaiWuXiShuaiBattleUITask;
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
		if (!(CurrentIntent is UIIntentReturnable uIIntentReturnable))
		{
			return;
		}
		m_entryId = uIIntentReturnable.GetStructParam<int>("EntryId");
		m_mapId = uIIntentReturnable.GetStructParam<int>("MapId");
		m_masterNodeId = uIIntentReturnable.GetStructParam<int>("MasterNodeId");
		if (m_selectedCricketUids == null)
		{
			m_selectedCricketUids = new List<long>(3);
			for (int i = 0; i < 3; i++)
			{
				m_selectedCricketUids.Add(0L);
			}
		}
		IReadOnlyList<long> readOnlyList = GameStaticVar.gamePlayer._0024Afe(m_entryId);
		for (int j = 0; j < 3; j++)
		{
			if (j >= readOnlyList.Count)
			{
				m_selectedCricketUids.set_Item(j, 0L);
			}
			else
			{
				m_selectedCricketUids.set_Item(j, readOnlyList.get_Item(j));
			}
		}
		CachePrepareData();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TaiWuXiShuaiBattleUIController;
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.ActionOnExit = OnExit;
			m_mainCtrl.ActionOnSlotClick = OnSlotClick;
			m_mainCtrl.ActionOnBattle = OnBattle;
			m_mainCtrl.ActionOnSpeedChanged = OnSpeedChanged;
		}
	}

	protected override void UpdateView()
	{
		m_state = BattleUIState.Prepare;
		m_flow = null;
		m_replay = null;
		ShowPrepareView();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_state != BattleUIState.Playing || m_mainCtrl == null)
		{
			return;
		}
		m_delay -= Time.unscaledDeltaTime * (float)m_speed;
		if (m_delay > 0f)
		{
			return;
		}
		List<TaiWuXiShuaiBattleLogInfo> list = m_replay?.Logs;
		if (list == null || m_logIndex >= list.Count)
		{
			m_finishDelay -= Time.unscaledDeltaTime * (float)m_speed;
			if (m_finishDelay <= 0f)
			{
				FinishReplay();
			}
			return;
		}
		TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo = list.get_Item(m_logIndex++);
		if (taiWuXiShuaiBattleLogInfo.LogType == TaiWuXiShuaiBattleLogType.Skill && taiWuXiShuaiBattleLogInfo.SkillType == TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_MutualDamage)
		{
			while (m_logIndex < list.Count && list.get_Item(m_logIndex).LogType == TaiWuXiShuaiBattleLogType.Skill && list.get_Item(m_logIndex).SkillType == taiWuXiShuaiBattleLogInfo.SkillType && list.get_Item(m_logIndex).AttackerRuntimeId == taiWuXiShuaiBattleLogInfo.AttackerRuntimeId)
			{
				m_logIndex++;
			}
		}
		m_delay = Mathf.Max(0.05f, m_mainCtrl.PlayLog(taiWuXiShuaiBattleLogInfo));
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.StopPresentation();
			m_mainCtrl.ActionOnExit = null;
			m_mainCtrl.ActionOnSlotClick = null;
			m_mainCtrl.ActionOnBattle = null;
			m_mainCtrl.ActionOnSpeedChanged = null;
		}
		base.ClearAllContextAndRes();
	}

	protected override void ClearContextOnPause()
	{
		m_mainCtrl?.DeSpawnSpine();
		base.ClearContextOnPause();
	}

	private void CachePrepareData()
	{
		m_entryInfo = GameStaticVar.gamePlayer._0024afe(m_entryId);
		m_masterConfig = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMasterNodeInfo(m_masterNodeId);
		m_battleConstConfig = ((m_masterConfig == null) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleConstInfo(m_masterConfig.ConstId));
		m_enemyCrickets.Clear();
		if (m_masterConfig?.BattleCrickets == null)
		{
			return;
		}
		int num = Math.Min(3, m_masterConfig.BattleCrickets.Count);
		for (int i = 0; i < num; i++)
		{
			TaiWuXSBattleCricketInfo taiWuXSBattleCricketInfo = m_masterConfig.BattleCrickets.get_Item(i);
			if (!TaiWuXiShuaiHelper.Instance._0024qJc(taiWuXSBattleCricketInfo, out var , out var _))
			{
				m_enemyCrickets.Add(null);
				continue;
			}
			m_enemyCrickets.Add(new TaiWuXiShuaiCricketInfo
			{
				CricketType = .CricketType,
				ColorId = .ColorId,
				PartId = .PartId,
				SpecialId = .SpecialId,
				Grade = .Core.Grade,
				Identified = true
			});
		}
	}

	private void ShowPrepareView()
	{
		RefreshSelectedCrickets();
		m_mainCtrl?.ShowPrepare(m_masterConfig, m_selectedCrickets, m_enemyCrickets);
	}

	private void RefreshPrepareLineup()
	{
		RefreshSelectedCrickets();
		m_mainCtrl?.RefreshPrepareLineup(m_selectedCrickets);
	}

	private void RefreshSelectedCrickets()
	{
		m_selectedCrickets.Clear();
		for (int i = 0; i < 3; i++)
		{
			TaiWuXiShuaiCricketInfo value = null;
			if (m_entryInfo?.CricketInfos != null)
			{
				m_entryInfo.CricketInfos.TryGetValue(m_selectedCricketUids.get_Item(i), out value);
			}
			m_selectedCrickets.Add(value);
		}
	}

	private bool CanChallenge()
	{
		if (m_state != BattleUIState.Prepare || m_masterConfig == null || m_entryInfo?.CricketInfos == null)
		{
			return false;
		}
		if (m_battleConstConfig == null || m_battleConstConfig.MatchCount != 3)
		{
			return false;
		}
		HashSet<long> hashSet = new HashSet<long>();
		for (int i = 0; i < 3; i++)
		{
			long num = m_selectedCricketUids.get_Item(i);
			if (num <= 0 || !hashSet.Add(num) || !m_entryInfo.CricketInfos.ContainsKey(num))
			{
				return false;
			}
		}
		return true;
	}

	private void OnSlotClick(int _1)
	{
		if (m_state == BattleUIState.Prepare && _1 >= 0 && _1 < 3)
		{
			TaiWuXiShuaiDuelChooseUITask.StartUITask(m_entryId, m_selectedCricketUids, _1, OnLineupMounted);
		}
	}

	private void OnLineupMounted(List<long> _1)
	{
		if (m_state != BattleUIState.Prepare || _1 == null || _1.Count < 3 || m_entryInfo?.CricketInfos == null)
		{
			return;
		}
		HashSet<long> hashSet = new HashSet<long>();
		for (int i = 0; i < 3; i++)
		{
			long num = _1.get_Item(i);
			if (num < 0 || (num > 0 && (!hashSet.Add(num) || !m_entryInfo.CricketInfos.ContainsKey(num))))
			{
				return;
			}
		}
		m_selectedCricketUids.Clear();
		for (int j = 0; j < 3; j++)
		{
			m_selectedCricketUids.Add(_1.get_Item(j));
		}
		RefreshPrepareLineup();
	}

	private void OnBattle()
	{
		if (!CanChallenge())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiMsg35);
			return;
		}
		List<TaiWuXiShuaiCricketInfo> list = new List<TaiWuXiShuaiCricketInfo>(3);
		for (int i = 0; i < 3; i++)
		{
			list.Add(m_entryInfo.CricketInfos.get_Item(m_selectedCricketUids.get_Item(i)));
		}
		if (!GameStaticVar.gamePlayer._0024Dfe(list, m_masterConfig, out var , out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		m_flow = new TaiWuXiShuaiDuelFlowContext
		{
			EntryId = m_entryId,
			MapId = m_mapId,
			MasterNodeId = m_masterNodeId,
			SelectedCricketUids = new List<long>(m_selectedCricketUids),
			BattleCalcResult = 
		};
		m_mainCtrl?.SetPrepareLineupInteractable(_1: false);
		BeginReplay();
	}

	private void BeginReplay()
	{
		m_state = BattleUIState.Playing;
		m_replay = m_flow?.BattleCalcResult?.ReplayResult;
		m_logIndex = 0;
		m_speed = 1;
		m_delay = 0.25f;
		m_finishDelay = 1f;
		m_mainCtrl?.ShowReplay(m_replay, m_masterConfig);
	}

	private void OnSpeedChanged(int _1)
	{
		if (m_state == BattleUIState.Playing)
		{
			m_speed = Mathf.Clamp(_1, 1, 3);
			m_mainCtrl?.SetSpeed(m_speed);
		}
	}

	private void OnExit()
	{
		if (m_state != BattleUIState.Requesting && m_state != BattleUIState.Finished)
		{
			if (m_state == BattleUIState.Playing)
			{
				MessageBox.Show(StringTableId.StringTableId_TaiWuXiShuaiMsg0.GetString(), ConfirmExit, null);
				return;
			}
			Pause();
			ReturnPrevUITask();
		}
	}

	private void ConfirmExit()
	{
		if (m_state == BattleUIState.Playing)
		{
			m_state = BattleUIState.Finished;
			m_mainCtrl?.StopPresentation();
			Pause();
			ReturnPrevUITask();
		}
	}

	private void FinishReplay()
	{
		if (m_state != BattleUIState.Playing)
		{
			return;
		}
		m_state = BattleUIState.Requesting;
		new TaiWuXiShuaiMasterChallengeNetTask(m_entryId, m_mapId, m_masterNodeId, m_flow.BattleCalcResult).Send((TaiWuXiShuaiMasterChallengeNetTask taiWuXiShuaiMasterChallengeNetTask) =>
		{
			if (m_state == BattleUIState.Requesting)
			{
				if (taiWuXiShuaiMasterChallengeNetTask.Result != 0)
				{
					m_state = BattleUIState.Prepare;
					m_flow = null;
					m_replay = null;
					ShowPrepareView();
					m_mainCtrl?.SetPrepareLineupInteractable(_1: true);
					CommonUtility.ShowErrorCodeStringInfo(taiWuXiShuaiMasterChallengeNetTask.Result);
				}
				else
				{
					m_flow.IsFirstPass = taiWuXiShuaiMasterChallengeNetTask.IsFirstPass;
					m_flow.Rewards = taiWuXiShuaiMasterChallengeNetTask.Rewards;
					m_state = BattleUIState.Finished;
					TaiWuXiShuaiBattleResultUITask.StartUITask(m_flow, OnBattleResultClosed);
				}
			}
		});
	}

	private void OnBattleResultClosed()
	{
		if (m_state == BattleUIState.Finished)
		{
			Stop();
			ReturnPrevUITask();
		}
	}
}
