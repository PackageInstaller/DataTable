using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIWorldBossBattleSettlement : UIBaseWindow
{
	protected class UIB_UIWorldBossBattleSettlement
	{
		public ExButtonBack btnConfirm { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public GameObject tag_NewScore { get; protected set; }

		public GameObject monsterMould { get; protected set; }

		public RectTransform piont_HeroBody { get; protected set; }

		public ExText mvpTxt { get; protected set; }

		public GameObject rewardRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnConfirm", out var value);
			btnConfirm = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
			__binding.TryGetVariableValue<GameObject>("tag_NewScore", out var value3);
			tag_NewScore = value3;
			__binding.TryGetVariableValue<GameObject>("monsterMould", out var value4);
			monsterMould = value4;
			__binding.TryGetVariableValue<RectTransform>("piont_HeroBody", out var value5);
			piont_HeroBody = value5;
			__binding.TryGetVariableValue<ExText>("mvpTxt", out var value6);
			mvpTxt = value6;
			__binding.TryGetVariableValue<GameObject>("rewardRoot", out var value7);
			rewardRoot = value7;
		}
	}

	public class WorldBossSettlementData
	{
		public int eventCfgId;

		public int newLevel;

		public int bossLevel;

		public long dmg;

		public bool newRecord;

		public static WorldBossSettlementData Parse(BattleWorldBossSettlementPOD worldBossSettlementPOD)
		{
			WorldBossSettlementData worldBossSettlementData = new WorldBossSettlementData();
			if (worldBossSettlementPOD != null)
			{
				worldBossSettlementData.eventCfgId = worldBossSettlementPOD.eventCfgId;
				worldBossSettlementData.newLevel = worldBossSettlementPOD.newLevel;
				worldBossSettlementData.dmg = worldBossSettlementPOD.dmg;
				worldBossSettlementData.newRecord = worldBossSettlementPOD.newRecord;
			}
			return worldBossSettlementData;
		}

		public void SyncWorldBossData(WorldBossData worldBossData)
		{
			bossLevel = worldBossData?.level ?? newLevel;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIWorldBossBattleSettlement",
		layer = EUILayer.Middle,
		isFullScreen = true
	};

	private BattleSettlementData _settlementData;

	private WorldBossSettlementData _worldBossSettlementData;

	private readonly List<(int, int)> _rewards = new List<(int, int)>();

	private readonly List<(string, string)> _battleInfos = new List<(string, string)>();

	private ListScrollAdapter<UIN_OneItem> _rewardCells;

	private ListScrollAdapter<UIN_WorldBossBattleSettlement> _monsterCells;

	private UIEntityViewHelper _entityHelper;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIWorldBossBattleSettlement ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIWorldBossBattleSettlement();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_rewardCells = InitListScroll<UIN_OneItem>(ui.commonItem, OnRewardCellChanged);
		_monsterCells = InitListScroll<UIN_WorldBossBattleSettlement>(ui.monsterMould, OnMonsterCellChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.btnConfirm.interactable = true;
		if (!(data is UD_UIWorldBossBattleSettlement uD_UIWorldBossBattleSettlement))
		{
			_settlementData = null;
			_worldBossSettlementData = null;
			ClearView();
		}
		else
		{
			_settlementData = uD_UIWorldBossBattleSettlement.settlementData;
			_worldBossSettlementData = uD_UIWorldBossBattleSettlement.worldBossSettlementData;
			RefreshView();
		}
	}

	protected override void OnHide()
	{
		UIEntityViewHelper entityHelper = _entityHelper;
		_entityHelper = null;
		entityHelper?.Put2Pool();
	}

	protected override void AddUGUIListener()
	{
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		ui.tag_NewScore.SetActive(_worldBossSettlementData.newRecord);
		RefreshRewards();
		RefreshBattleInfoList();
		RefreshHero();
	}

	private void ClearView()
	{
		_rewards.Clear();
		_battleInfos.Clear();
		_rewardCells?.RefillCells(0);
		_monsterCells?.RefillCells(0);
		ui.rewardRoot?.SetActive(value: false);
		ui.tag_NewScore?.SetActive(value: false);
		if (ui.mvpTxt != null)
		{
			ui.mvpTxt.text = string.Empty;
		}
	}

	private void RefreshRewards()
	{
		_rewards.Clear();
		if (_worldBossSettlementData != null && _settlementData?.rewards != null)
		{
			_rewards.AddRange(_settlementData.rewards);
		}
		ui.rewardRoot.SetActive(_rewards.Count > 0);
		_rewardCells.RefillCells(_rewards.Count);
	}

	private void RefreshBattleInfoList()
	{
		_battleInfos.Clear();
		if (_worldBossSettlementData != null)
		{
			_battleInfos.Add((_worldBossSettlementData.dmg.ToString(), APIUIWorldBossBattleSettlement.BossLevel(_worldBossSettlementData.bossLevel)));
		}
		_monsterCells?.RefillCells(_battleInfos.Count);
	}

	private void RefreshHero()
	{
		if (ui.mvpTxt != null)
		{
			ui.mvpTxt.text = string.Empty;
		}
		BattleStatisticsUnitPOD randomDisplayStat = GetRandomDisplayStat();
		if (randomDisplayStat == null)
		{
			return;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(randomDisplayStat.skinCid);
		if (cfgSkin == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(cfgSkin.MiniL2D))
		{
			ShowModel(cfgSkin.MiniL2D_fullPath, ui.piont_HeroBody?.gameObject);
		}
		CfgCV cfgCV = TableCenter.cv.Get(cfgSkin.BattleWinCV);
		if (cfgCV != null)
		{
			if (cfgCV.AudioID > 0)
			{
				ManagerCenter.Audio.PlayAudioById(cfgCV.AudioID);
			}
			if (ui.mvpTxt != null)
			{
				ui.mvpTxt.text = cfgCV.Text;
			}
		}
	}

	private BattleStatisticsUnitPOD GetRandomDisplayStat()
	{
		if (_settlementData?.statisticsPods == null || _settlementData.statisticsPods.Count == 0)
		{
			return null;
		}
		List<BattleStatisticsUnitPOD> list = ListPool<BattleStatisticsUnitPOD>.Get();
		foreach (BattleStatisticsUnitPOD statisticsPod in _settlementData.statisticsPods)
		{
			if (statisticsPod.hp > 0)
			{
				list.Add(statisticsPod);
			}
		}
		List<BattleStatisticsUnitPOD> list2 = ((list.Count > 0) ? list : _settlementData.statisticsPods);
		BattleStatisticsUnitPOD result = list2.get_Item(Random.Range(0, list2.Count));
		ListPool<BattleStatisticsUnitPOD>.Put(list);
		return result;
	}

	private void OnRewardCellChanged(UIN_OneItem cell, int index)
	{
		(int, int) tuple = _rewards.get_Item(index);
		cell.Show(tuple.Item1, tuple.Item2);
	}

	private void OnMonsterCellChanged(UIN_WorldBossBattleSettlement cell, int index)
	{
		(string, string) tuple = _battleInfos.get_Item(index);
		cell.Show(tuple.Item1, tuple.Item2);
	}

	private void ShowModel(string assetPath, GameObject parent)
	{
		if (_entityHelper == null)
		{
			_entityHelper = UIEntityViewHelper.NewFromPool();
		}
		_entityHelper.ShowModel(assetPath, parent);
	}

	public override bool EscapeBack()
	{
		OnClickConfirm();
		return true;
	}

	private void OnClickConfirm()
	{
		Close();
	}
}
