using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIWorldCollect : UIBaseWindow
{
	protected class UIB_UIWorldCollect
	{
		public ExButton btnGet { get; protected set; }

		public ExText desc { get; protected set; }

		public ExLoopVerticalScrollRect worldList { get; protected set; }

		public ExLoopVerticalScrollRect levelList { get; protected set; }

		public Text topProgress { get; protected set; }

		public ExRawImage mask { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnGet", out var value);
			btnGet = value;
			__binding.TryGetVariableValue<ExText>("desc", out var value2);
			desc = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("worldList", out var value3);
			worldList = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("levelList", out var value4);
			levelList = value4;
			__binding.TryGetVariableValue<Text>("topProgress", out var value5);
			topProgress = value5;
			__binding.TryGetVariableValue<ExRawImage>("mask", out var value6);
			mask = value6;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value7);
			topLeftBack = value7;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIWorldCollect",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	private readonly List<CfgWorld> _worlds = new List<CfgWorld>();

	private readonly List<CfgRegionInstance> _levels = new List<CfgRegionInstance>();

	private readonly List<CfgQuestPhase> _phaseCache = new List<CfgQuestPhase>();

	private LoopScrollAdapter<UIN_CollectWorldItem> _worldList;

	private LoopScrollAdapter<UIN_CollectLevelItem> _levelList;

	private int _selectedWorldId;

	private int _expandedRegionId;

	private readonly Dictionary<int, int> _claimPhases = new Dictionary<int, int>();

	private int _claimRequestVersion;

	private bool _claiming;

	private bool _teleporting;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIWorldCollect ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIWorldCollect();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_worldList = InitLoopScroll<UIN_CollectWorldItem>(ui.worldList, RefreshWorldItem);
		_levelList = InitLoopScroll<UIN_CollectLevelItem>(ui.levelList, RefreshLevelItem);
		ui.levelList.supportVariableItemSize = true;
		ui.levelList.eventGetItemSize = GetLevelItemsSize;
	}

	protected override void OnShow(UIBaseData data)
	{
		_worlds.Clear();
		if (TableCenter.world != null)
		{
			foreach (CfgWorld data2 in TableCenter.world.DataList)
			{
				if (APIUIWorldCollect.HasVisibleRegion(data2))
				{
					_worlds.Add(data2);
				}
			}
		}
		ui.mask.color = Color.white;
		_worldList.RefillCells(_worlds.Count);
		if (_worlds.Count == 0)
		{
			_selectedWorldId = 0;
			_expandedRegionId = 0;
			_levels.Clear();
			_levelList.RefillCells(0);
			ui.desc.text = APIUIWorldCollect.NoUnlockedWorldText;
			ui.topProgress.text = APIUIWorldCollect.GetWorldProgressText(0, 0);
			RefreshClaimButton();
		}
		else
		{
			if (TryFocusCurrentRegion())
			{
				return;
			}
			CfgWorld cfgWorld = _worlds.get_Item(0);
			for (int i = 0; i < _worlds.Count; i++)
			{
				if (_worlds.get_Item(i).Id == _selectedWorldId)
				{
					cfgWorld = _worlds.get_Item(i);
					break;
				}
			}
			SelectWorld(cfgWorld.Id);
		}
	}

	protected override void OnHide()
	{
		_claimRequestVersion++;
		_claiming = false;
	}

	protected override void AddUGUIListener()
	{
		ui.btnGet.onClick.AddListener(OnClickGetReward);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestStateChanged);
		uiMsgDispatcher.AddListener(MsgEventType.QuestPhaseRewardChanged, RefreshQuestState);
	}

	protected override void OnDispose()
	{
		ui.levelList.eventGetItemSize = null;
		_worlds.Clear();
		_levels.Clear();
		_phaseCache.Clear();
		_claimPhases.Clear();
	}

	private void OnQuestStateChanged(QuestPOD quest)
	{
		RefreshQuestState();
	}

	private void RefreshQuestState()
	{
		_levelList.RefreshCells();
		_worldList.RefreshCells();
		RefreshTopProgress(TableCenter.world?.GetWithoutError(_selectedWorldId));
		RefreshClaimButton();
	}

	private void RefreshWorldItem(UIN_CollectWorldItem item, int index)
	{
		CfgWorld cfgWorld = _worlds.get_Item(index);
		APIUIWorldCollect.GetWorldProgress(cfgWorld, _phaseCache, out var currentProgress, out var maxProgress);
		item.Refresh(cfgWorld, currentProgress, maxProgress, cfgWorld.Id == _selectedWorldId, SelectWorld);
	}

	private void RefreshLevelItem(UIN_CollectLevelItem item, int index)
	{
		CfgRegionInstance cfgRegionInstance = _levels.get_Item(index);
		item.Refresh(cfgRegionInstance, cfgRegionInstance.Id == _expandedRegionId, ToggleLevel, OnClickTeleport, OnClickPhaseReward);
	}

	private bool TryFocusCurrentRegion()
	{
		int num = Singleton<GameplayAreaManager>.Instance.curSceneArea?.curRegionCid ?? 0;
		if (num == 0 || !APIUIWorldCollect.IsRegionVisible(TableCenter.regionInstance.GetWithoutError(num)))
		{
			return false;
		}
		for (int i = 0; i < _worlds.Count; i++)
		{
			CfgWorld cfgWorld = _worlds.get_Item(i);
			for (int j = 0; j < cfgWorld.Regions.Count; j++)
			{
				if (cfgWorld.Regions.get_Item(j) == num)
				{
					SelectWorld(cfgWorld.Id, num);
					_worldList.RefillCellsToIndex(_worlds.Count, i);
					return true;
				}
			}
		}
		return false;
	}

	private void SelectWorld(int worldId)
	{
		SelectWorld(worldId, 0);
	}

	private void SelectWorld(int worldId, int focusRegionId)
	{
		CfgWorld withoutError = TableCenter.world.GetWithoutError(worldId);
		if (withoutError == null)
		{
			return;
		}
		_selectedWorldId = worldId;
		_expandedRegionId = 0;
		_levels.Clear();
		int startIndex = 0;
		for (int i = 0; i < withoutError.Regions.Count; i++)
		{
			CfgRegionInstance withoutError2 = TableCenter.regionInstance.GetWithoutError(withoutError.Regions.get_Item(i));
			if (withoutError2 == null)
			{
				LogGame.LogError($"[策划] World[{withoutError.Id}]引用了不存在的 RegionInstance：{withoutError.Regions.get_Item(i)}");
			}
			else if (APIUIWorldCollect.IsRegionVisible(withoutError2))
			{
				if (withoutError2.Id == focusRegionId)
				{
					_expandedRegionId = withoutError2.Id;
					startIndex = _levels.Count;
				}
				_levels.Add(withoutError2);
			}
		}
		_phaseCache.Clear();
		ui.desc.text = withoutError.Desc;
		RefreshTopProgress(withoutError);
		_worldList.RefreshCells();
		_levelList.RefillCellsToIndex(_levels.Count, startIndex);
		RefreshClaimButton();
	}

	private void OnClickTeleport(int regionId)
	{
		if (!_teleporting && APIUIWorldCollect.IsRegionVisible(TableCenter.regionInstance.GetWithoutError(regionId)) && Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10020))
		{
			TeleportToRegion(regionId).Forget();
		}
	}

	private async UniTaskVoid TeleportToRegion(int regionId)
	{
		_teleporting = true;
		try
		{
			await GameScenePlayUtil.TeleportInGame(regionId, 65535);
		}
		finally
		{
			_teleporting = false;
		}
	}

	private void ToggleLevel(int regionId)
	{
		_expandedRegionId = ((_expandedRegionId != regionId) ? regionId : 0);
		_levelList.RefillCells(_levels.Count);
		RefreshClaimButton();
	}

	private void RefreshTopProgress(CfgWorld world)
	{
		APIUIWorldCollect.GetWorldProgress(world, _phaseCache, out var currentProgress, out var maxProgress);
		ui.topProgress.text = APIUIWorldCollect.GetWorldProgressText(currentProgress, maxProgress);
	}

	private void RefreshClaimButton()
	{
		APIUIWorldCollect.FillWorldClaimablePhases(TableCenter.world?.GetWithoutError(_selectedWorldId), _phaseCache, _claimPhases);
		bool flag = _claimPhases.Count > 0;
		ui.btnGet.SetActive(isActive: true);
		ui.btnGet.interactable = flag && !_claiming;
	}

	private Vector2 GetLevelItemsSize(int itemCount)
	{
		int num = Mathf.Clamp(itemCount, 0, _levels.Count);
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 += ((_levels.get_Item(i).Id == _expandedRegionId) ? 465f : 201f);
		}
		return new Vector2(0f, num2);
	}

	private void OnClickPhaseReward(CfgQuestPhase phase)
	{
		if (!_claiming)
		{
			RefreshClaimButton();
			if (_claimPhases.TryGetValue(phase.QuestId, out var value) && phase.Phase <= value && GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(phase.QuestId, out var value2) && value2.rewardPhase < phase.Phase)
			{
				GetReward(new Dictionary<int, int> { [phase.QuestId] = phase.Phase }, ++_claimRequestVersion).Forget();
			}
		}
	}

	private void OnClickGetReward()
	{
		if (!_claiming)
		{
			RefreshClaimButton();
			if (_claimPhases.Count != 0)
			{
				GetReward(new Dictionary<int, int>(_claimPhases), ++_claimRequestVersion).Forget();
			}
		}
	}

	private async UniTaskVoid GetReward(Dictionary<int, int> phases, int requestVersion)
	{
		_claiming = true;
		ui.btnGet.interactable = false;
		try
		{
			CNetQuest.GetPhaseRewardResultData getPhaseRewardResultData = await Singleton<QuestModule>.Instance.GetPhaseRewardAsync(phases);
			if (requestVersion == _claimRequestVersion && !isDisposed && isActive && getPhaseRewardResultData.IsSuccess && getPhaseRewardResultData.awards != null && getPhaseRewardResultData.awards.Count > 0)
			{
				NoticeModule.ShowUIItemGet(getPhaseRewardResultData.awards);
			}
		}
		finally
		{
			if (requestVersion == _claimRequestVersion && !isDisposed && isActive)
			{
				_claiming = false;
				RefreshClaimButton();
			}
		}
	}
}
