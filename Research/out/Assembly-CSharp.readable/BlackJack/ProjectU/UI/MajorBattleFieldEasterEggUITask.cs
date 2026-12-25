using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldEasterEggUITask(string p1) : UITask(p1)
{
	private int m_entryId;

	private bool m_dataDirty;

	private string m_battleName;

	private string m_progress;

	private readonly List<MajorBattleFieldEasterEggUIController.ItemViewData> m_items = new List<MajorBattleFieldEasterEggUIController.ItemViewData>();

	private MajorBattleFieldEasterEggUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldEasterEggUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoEasterEggUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldEasterEggUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldEasterEggUIController"),
			m_ctrlName = "MajorBattleFieldEasterEggUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void StartUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldEasterEggUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldEasterEggUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_close", OnClose);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return m_dataDirty;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryId = ((UIIntentCustom)m_currIntent).GetStructParam<int>("EntryId");
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId);
		List<ConfigDataMajorBattleFieldAnecdoteInfo> list = (from configDataMajorBattleFieldAnecdoteInfo in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldAnecdoteInfo().Values
			where configDataMajorBattleFieldAnecdoteInfo.EntryId == m_entryId
			orderby configDataMajorBattleFieldAnecdoteInfo.ID
			select configDataMajorBattleFieldAnecdoteInfo).ToList();
		m_battleName = configDataMajorBattleFieldEntryInfo.BattleName;
		m_progress = Enumerable.Count(list, Unlocked) + "/" + list.Count;
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_playerContext.GamePlayer._0024ODe(m_entryId);
		m_items.Clear();
		List<ItemInfo> p = new List<ItemInfo>();
		foreach (ConfigDataMajorBattleFieldAnecdoteInfo info in list)
		{
			ConfigDataMajorBattleFieldPerformanceInfo performance = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldPerformanceInfo(info.PerformanceId);
			m_items.Add(new MajorBattleFieldEasterEggUIController.ItemViewData
			{
				Info = info,
				Performance = performance,
				AnecdoteReward = GetRewardPreview(info.RewardDropId, p),
				PerformanceReward = GetRewardPreview(performance?.RewardDropId ?? 0, p),
				Unlocked = Unlocked(info),
				Claimed = (majorBattleFieldEntryInfo != null && majorBattleFieldEntryInfo.AnecdoteRewardStates.ContainsKey(info.ID) && majorBattleFieldEntryInfo.AnecdoteRewardStates.get_Item(info.ID)),
				StageClaimed = (majorBattleFieldEntryInfo != null && performance != null && majorBattleFieldEntryInfo.PerformanceRewardStates.ContainsKey(performance.ID) && majorBattleFieldEntryInfo.PerformanceRewardStates.get_Item(performance.ID)),
				Claim = () =>
				{
					OnClaimAnecdote(info);
				},
				Watch = () =>
				{
					OnWatch(info, performance);
				}
			});
		}
		RefreshRedPoint();
		m_dataDirty = false;
	}

	private static ItemInfo GetRewardPreview(int p1, List<ItemInfo> p2)
	{
		p2.Clear();
		if (p1 > 0)
		{
			UIUtility.AddItemInfoToListByDropGroup(p1, p2);
		}
		return p2.FirstOrDefault();
	}

	private void OnClaimAnecdote(ConfigDataMajorBattleFieldAnecdoteInfo p1)
	{
		if (p1.DialogueId <= 0)
		{
			SendAnecdoteClaim(p1);
			return;
		}
		DialogUITask.StartDialogUITask(p1.DialogueId, DialogCallType.Normal, (int num) =>
		{
			SendAnecdoteClaim(p1);
		});
	}

	private bool CanClaimAnecdote(ConfigDataMajorBattleFieldAnecdoteInfo p1)
	{
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_playerContext.GamePlayer._0024ODe(p1.EntryId);
		if (majorBattleFieldEntryInfo != null && Unlocked(p1))
		{
			if (majorBattleFieldEntryInfo.AnecdoteRewardStates.ContainsKey(p1.ID))
			{
				return !majorBattleFieldEntryInfo.AnecdoteRewardStates.get_Item(p1.ID);
			}
			return true;
		}
		return false;
	}

	private void SendAnecdoteClaim(ConfigDataMajorBattleFieldAnecdoteInfo p1)
	{
		if (CanClaimAnecdote(p1))
		{
			new MajorBattleFieldAnecdoteRewardClaimReqNetTask(p1.EntryId, p1.ID).Send((MajorBattleFieldAnecdoteRewardClaimReqNetTask majorBattleFieldAnecdoteRewardClaimReqNetTask) =>
			{
				OnRewardClaimed(majorBattleFieldAnecdoteRewardClaimReqNetTask.Result, majorBattleFieldAnecdoteRewardClaimReqNetTask.Rewards);
			});
		}
	}

	private bool Unlocked(ConfigDataMajorBattleFieldAnecdoteInfo p1)
	{
		if (p1.AchievementIds.Count > 0)
		{
			return p1.AchievementIds.All(m_playerContext.GamePlayer._0024yKd);
		}
		return false;
	}

	protected override void UpdateView()
	{
		m_ctrl.Refresh(m_battleName, m_progress, m_items);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
		}
	}

	private void RefreshRedPoint()
	{
		MajorBattleFieldEntryInfo entry = m_playerContext.GamePlayer._0024ODe(m_entryId);
		bool flag = entry != null && ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldAnecdoteInfo().Values.Any((ConfigDataMajorBattleFieldAnecdoteInfo p1) => p1.EntryId == m_entryId && Unlocked(p1) && (!entry.AnecdoteRewardStates.ContainsKey(p1.ID) || !entry.AnecdoteRewardStates.get_Item(p1.ID) || (p1.PerformanceId > 0 && (!entry.PerformanceRewardStates.ContainsKey(p1.PerformanceId) || !entry.PerformanceRewardStates.get_Item(p1.PerformanceId)))));
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MAJORBATTLE_EASTEREGG, flag ? 1 : 0);
	}

	private void OnWatch(ConfigDataMajorBattleFieldAnecdoteInfo p1, ConfigDataMajorBattleFieldPerformanceInfo p2)
	{
		if (p2 == null || !Unlocked(p1))
		{
			return;
		}
		Action p3 = null;
		if (CanClaimPerformance(p1, p2))
		{
			p3 = () =>
			{
				if (CanClaimPerformance(p1, p2))
				{
					new MajorBattleFieldPerformanceRewardClaimReqNetTask(p2.EntryId, p2.ID).Send((MajorBattleFieldPerformanceRewardClaimReqNetTask majorBattleFieldPerformanceRewardClaimReqNetTask) =>
					{
						OnRewardClaimed(majorBattleFieldPerformanceRewardClaimReqNetTask.Result, majorBattleFieldPerformanceRewardClaimReqNetTask.Rewards);
					});
				}
			};
		}
		SimulationGamePerformanceUITask.StartUITask(p2.TuneTitleInfoId, p2.FameInfoId, p3);
	}

	private bool CanClaimPerformance(ConfigDataMajorBattleFieldAnecdoteInfo p1, ConfigDataMajorBattleFieldPerformanceInfo p2)
	{
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = m_playerContext.GamePlayer._0024ODe(p2.EntryId);
		if (majorBattleFieldEntryInfo != null && Unlocked(p1))
		{
			if (majorBattleFieldEntryInfo.PerformanceRewardStates.ContainsKey(p2.ID))
			{
				return !majorBattleFieldEntryInfo.PerformanceRewardStates.get_Item(p2.ID);
			}
			return true;
		}
		return false;
	}

	private void OnRewardClaimed(int p1, List<BagItem> p2)
	{
		m_dataDirty = true;
		RefreshRedPoint();
		if (p1 == 0 && p2 != null && p2.Count > 0)
		{
			ShowRewardUITask.StartUITask(p2);
		}
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void OnReconnectInitEnd()
	{
		m_dataDirty = true;
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
