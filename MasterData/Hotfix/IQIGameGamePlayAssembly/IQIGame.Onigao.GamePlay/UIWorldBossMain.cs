using System;
using System.Collections.Generic;
using System.Threading;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIWorldBossMain : UIBaseWindow
{
	protected class UIB_UIWorldBossMain
	{
		public GameObject topLeftBack { get; protected set; }

		public ExButton button_RewardPreview { get; protected set; }

		public ExButton button_Mall { get; protected set; }

		public ExButton button_Info { get; protected set; }

		public ExButton button_Enter { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Live { get; protected set; }

		public GameObject weakItem { get; protected set; }

		public GameObject mould_Buff { get; protected set; }

		public GameObject rankPlayer { get; protected set; }

		public GameObject worldBossMonsterHead { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject commonFormationDefaultTeam { get; protected set; }

		public ExRawImage image_BossFrame { get; protected set; }

		public RectTransform bossNode { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExButton>("button_RewardPreview", out var value2);
			button_RewardPreview = value2;
			__binding.TryGetVariableValue<ExButton>("button_Mall", out var value3);
			button_Mall = value3;
			__binding.TryGetVariableValue<ExButton>("button_Info", out var value4);
			button_Info = value4;
			__binding.TryGetVariableValue<ExButton>("button_Enter", out var value5);
			button_Enter = value5;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value6);
			text_Name = value6;
			__binding.TryGetVariableValue<ExText>("text_Live", out var value7);
			text_Live = value7;
			__binding.TryGetVariableValue<GameObject>("weakItem", out var value8);
			weakItem = value8;
			__binding.TryGetVariableValue<GameObject>("mould_Buff", out var value9);
			mould_Buff = value9;
			__binding.TryGetVariableValue<GameObject>("rankPlayer", out var value10);
			rankPlayer = value10;
			__binding.TryGetVariableValue<GameObject>("worldBossMonsterHead", out var value11);
			worldBossMonsterHead = value11;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value12);
			commonItem = value12;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value13);
			assetBar = value13;
			__binding.TryGetVariableValue<GameObject>("commonFormationDefaultTeam", out var value14);
			commonFormationDefaultTeam = value14;
			__binding.TryGetVariableValue<ExRawImage>("image_BossFrame", out var value15);
			image_BossFrame = value15;
			__binding.TryGetVariableValue<RectTransform>("bossNode", out var value16);
			bossNode = value16;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIWorldBossMain",
		layer = EUILayer.Normal
	};

	private int _operationEventCfgId;

	private WorldBossData _worldBossData;

	private BattleTeamPOD _monsterTeamPOD;

	private List<int> _weakItemList;

	private IReadOnlyList<int> _rewardIds;

	private CfgWorldBossEventAffixGroup _cfgWorldBossAffixGroup;

	private ListScrollAdapter<UIN_OneItem> _rewardCells;

	private ListScrollAdapter<UIN_WorldBossBuff> _buffCells;

	private ListScrollAdapter<UIN_WorldBossMonster> _monsterHeadCells;

	private ListScrollAdapter<UIN_CommonImage> _weakItemCells;

	private UIN_CommonFormationDefaultTeam _formationTeam;

	private UIN_WorldBossRankPlayer _rankPlayer;

	private CancellationTokenSource _viewCts;

	private GameObject _bossInstance;

	private bool _rankRequestRunning;

	private bool _rankRefreshPending;

	private int _pendingRankId;

	private int _pendingRankOperationEventCfgId;

	private bool _isEnteringChallenge;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIWorldBossMain ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIWorldBossMain();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIWorldBossMain.assetBarItems);
		_rewardCells = InitListScroll<UIN_OneItem>(ui.commonItem, OnRewardCellChanged);
		_buffCells = InitListScroll<UIN_WorldBossBuff>(ui.mould_Buff, OnBuffCellChanged);
		_monsterHeadCells = InitListScroll<UIN_WorldBossMonster>(ui.worldBossMonsterHead, OnMonsterHeadCellChanged);
		_weakItemCells = InitListScroll<UIN_CommonImage>(ui.weakItem, OnWeakItemCellChanged);
		_formationTeam = InitChildNode<UIN_CommonFormationDefaultTeam>(ui.commonFormationDefaultTeam);
		_rankPlayer = InitChildNode<UIN_WorldBossRankPlayer>(ui.rankPlayer);
		isLateUpdate = true;
	}

	protected override void OnShow(UIBaseData data)
	{
		ClearViewCts();
		_viewCts = new CancellationTokenSource();
		ClearBossInstance();
		_operationEventCfgId = (data as UD_WorldBossMain)?.operationEventCfgId ?? 0;
		_isEnteringChallenge = false;
		RefreshData();
		RefreshView(_viewCts);
		ui.button_Enter.interactable = true;
	}

	protected override void OnHide()
	{
		ClearViewCts();
		ClearBossInstance();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_WorldBossMain.Create(_operationEventCfgId);
	}

	protected override void AddUGUIListener()
	{
		ui.button_RewardPreview.onClick.AddListener(OnClickRewardPreview);
		ui.button_Mall.onClick.AddListener(OnClickMall);
		ui.button_Info.onClick.AddListener(OnClickInfo);
		ui.button_Enter.onClick.AddListener(OnClickEnter);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ClearViewCts();
		ClearBossInstance();
	}

	protected override void OnLateUpdate()
	{
	}

	private void RefreshData()
	{
		_worldBossData = null;
		if (_operationEventCfgId > 0)
		{
			_worldBossData = Singleton<OpEventWorldBossModule>.Instance.GetPlayerWorldBossData(_operationEventCfgId);
		}
	}

	private void RefreshView(CancellationTokenSource viewCts)
	{
		if (_worldBossData != null)
		{
			WorldBossData worldBossData = _worldBossData;
			CfgWorldBossEvent cfgWorldBossEvent = worldBossData.cfgWorldBossEvent;
			if (cfgWorldBossEvent != null)
			{
				ShowMonster(viewCts, cfgWorldBossEvent.MonsterShowPrefab_fullPath).Forget();
				SetRawImageTexture(ui.image_BossFrame, cfgWorldBossEvent.BackGroundImage_fullPath);
				CfgMonster cfgMonster = TableCenter.monster.Get(cfgWorldBossEvent.Monster);
				ui.text_Name.text = cfgMonster.Name;
				ui.text_Live.text = APIUIWorldBossMain.ShowWorldBossLV(worldBossData.level);
				int monsterTeamID = TableCenter.monsterTeamGroup.Get(cfgWorldBossEvent.MonsterTeamGroup).MonsterTeamID.get_Item(0);
				_monsterTeamPOD = UnitFactory.CreateMonsterTeamPOD(monsterTeamID);
				_monsterHeadCells.RefillCells(_monsterTeamPOD.units.Count);
				float num = (float)cfgWorldBossEvent.RecommendPower * (1f + (float)(worldBossData.level - 1) * cfgWorldBossEvent.PowerGrowthUP);
				int formId = Singleton<FormationLastUsedModule>.Instance.Get("WorldBoss", cfgWorldBossEvent.Id, Singleton<FormationModule>.Instance.defaultFormId);
				_formationTeam.Show((int)num, formId);
				_rewardIds = cfgWorldBossEvent.Reward;
				_rewardCells.RefillCells(_rewardIds.Count / 2);
				_weakItemList = worldBossData.GetLevelWeekIds();
				_weakItemCells.RefillCells(_weakItemList.Count);
				_cfgWorldBossAffixGroup = worldBossData.cfgWorldBossAffixGroup;
				_buffCells.RefillCells(_cfgWorldBossAffixGroup.AffixSkill.Count);
				RequestPlayerRank(viewCts, cfgWorldBossEvent.RankId, _operationEventCfgId);
			}
		}
	}

	private async UniTaskVoid ShowMonster(CancellationTokenSource viewCts, string assetName)
	{
		try
		{
			GameObject gameObject = await resLoader.LoadABAssetAwait<GameObject>(assetName);
			if (IsCurrentView(viewCts) && !(gameObject == null) && !(ui.bossNode == null))
			{
				ClearBossInstance();
				_bossInstance = UnityEngine.Object.Instantiate(gameObject, ui.bossNode, worldPositionStays: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void RequestPlayerRank(CancellationTokenSource viewCts, int rankId, int operationEventCfgId)
	{
		if (IsCurrentView(viewCts))
		{
			if (_rankRequestRunning)
			{
				_rankRefreshPending = true;
				_pendingRankId = rankId;
				_pendingRankOperationEventCfgId = operationEventCfgId;
			}
			else
			{
				_rankRequestRunning = true;
				ShowPlayerRank(viewCts, rankId, operationEventCfgId).Forget();
			}
		}
	}

	private async UniTaskVoid ShowPlayerRank(CancellationTokenSource viewCts, int rankId, int operationEventCfgId)
	{
		try
		{
			CNetCentralRank.GetRankResultData getRankData = await RankModule.NetCore.CS_getRank(rankId, 0, needUserData: false);
			if (getRankData.IsSuccess && IsCurrentView(viewCts))
			{
				_rankPlayer.Show(getRankData, operationEventCfgId);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_rankRequestRunning = false;
			if (_rankRefreshPending)
			{
				_rankRefreshPending = false;
				RequestPlayerRank(_viewCts, _pendingRankId, _pendingRankOperationEventCfgId);
			}
		}
	}

	private bool IsCurrentView(CancellationTokenSource viewCts)
	{
		if (_viewCts == viewCts && viewCts != null && !viewCts.IsCancellationRequested && isActive)
		{
			return !isDisposed;
		}
		return false;
	}

	private void ClearViewCts()
	{
		_rankRefreshPending = false;
		CancellationTokenSource viewCts = _viewCts;
		_viewCts = null;
		if (viewCts != null)
		{
			viewCts.Cancel();
			viewCts.Dispose();
		}
	}

	private void ClearBossInstance()
	{
		if (!(_bossInstance == null))
		{
			UnityEngine.Object.Destroy(_bossInstance);
			_bossInstance = null;
		}
	}

	private void OnWeakItemCellChanged(UIN_CommonImage cell, int index)
	{
		string weakNessIcon = APIUIBattle.GetWeakNessIcon((EWeaknessType)_weakItemList.get_Item(index));
		cell.SetImage(weakNessIcon);
	}

	private void OnRewardCellChanged(UIN_OneItem cell, int index)
	{
		int num = index * 2;
		cell.Show(_rewardIds.get_Item(num), _rewardIds.get_Item(num + 1));
	}

	private void OnBuffCellChanged(UIN_WorldBossBuff cell, int index)
	{
		cell.Show(_cfgWorldBossAffixGroup.AffixSkill.get_Item(index), _cfgWorldBossAffixGroup.AffixLv.get_Item(index), _worldBossData.level);
	}

	private void OnMonsterHeadCellChanged(UIN_WorldBossMonster cell, int index)
	{
		int configID = _monsterTeamPOD.units.get_Item(index).configID;
		cell.Show(_worldBossData.cfgWorldBossEvent.MonsterTeamGroup, configID, selected: false, _worldBossData.PowerCoefficient());
	}

	private void OnClickRewardPreview()
	{
		OpenUI<UIWorldBossRank>(UD_WorldBossRank.Create(_operationEventCfgId));
	}

	private void OnClickMall()
	{
		OpenUI<UIMallNormal>();
	}

	private void OnClickInfo()
	{
		_ = _worldBossData;
	}

	private void OnClickEnter()
	{
		if (!_isEnteringChallenge)
		{
			EnterChallenge().Forget();
		}
	}

	private async UniTaskVoid EnterChallenge()
	{
		if (_isEnteringChallenge || _operationEventCfgId <= 0 || _worldBossData == null || _worldBossData.cfgWorldBossEvent == null || _formationTeam == null || _formationTeam.formationData == null)
		{
			return;
		}
		_isEnteringChallenge = true;
		ui.button_Enter.interactable = false;
		int operationEventCfgId = _operationEventCfgId;
		int worldBossId = _worldBossData.cfgWorldBossEvent.Id;
		int formId = _formationTeam.formationData.formId;
		bool keepSettlementReturn = false;
		if (!Singleton<OpEventWorldBossModule>.Instance.TryPrepareSettlementReturn(operationEventCfgId))
		{
			_isEnteringChallenge = false;
			ui.button_Enter.interactable = true;
			return;
		}
		bool requestPrepared = true;
		try
		{
			CNetOpEventWorldBoss.ChallengeResultData challengeResultData = await OpEventWorldBossModule.NetCore.CS_challenge(operationEventCfgId, formId);
			if (!challengeResultData.IsSuccess)
			{
				if (challengeResultData.code == 10029)
				{
					NoticeModule.ShowNoticeNoCall(20194);
				}
			}
			else
			{
				Singleton<FormationLastUsedModule>.Instance.SetPending("WorldBoss", worldBossId, formId);
				keepSettlementReturn = true;
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (requestPrepared)
			{
				Singleton<OpEventWorldBossModule>.Instance.CompleteChallengeRequest(keepSettlementReturn);
			}
			_isEnteringChallenge = false;
			ui.button_Enter.interactable = true;
		}
	}
}
