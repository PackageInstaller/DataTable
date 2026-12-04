using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIChallengeLevel : UIBaseWindow
{
	protected class UIB_UIChallengeLevel
	{
		public GameObject topLeftBack { get; protected set; }

		public ExRawImage levelImageBg { get; protected set; }

		public ExText levelName { get; protected set; }

		public GameObject weakItem { get; protected set; }

		public GameObject rewardItem { get; protected set; }

		public ExButton sweepBtn { get; protected set; }

		public ExButton enterBtn { get; protected set; }

		public ExLoopHorizontalScrollRect challengeLevelList { get; protected set; }

		public GameObject sweep { get; protected set; }

		public ExRawImage imageBig { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject commonFormationDefaultTeam { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExRawImage>("levelImageBg", out var value2);
			levelImageBg = value2;
			__binding.TryGetVariableValue<ExText>("levelName", out var value3);
			levelName = value3;
			__binding.TryGetVariableValue<GameObject>("weakItem", out var value4);
			weakItem = value4;
			__binding.TryGetVariableValue<GameObject>("rewardItem", out var value5);
			rewardItem = value5;
			__binding.TryGetVariableValue<ExButton>("sweepBtn", out var value6);
			sweepBtn = value6;
			__binding.TryGetVariableValue<ExButton>("enterBtn", out var value7);
			enterBtn = value7;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("challengeLevelList", out var value8);
			challengeLevelList = value8;
			__binding.TryGetVariableValue<GameObject>("sweep", out var value9);
			sweep = value9;
			__binding.TryGetVariableValue<ExRawImage>("imageBig", out var value10);
			imageBig = value10;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value11);
			assetBar = value11;
			__binding.TryGetVariableValue<GameObject>("commonFormationDefaultTeam", out var value12);
			commonFormationDefaultTeam = value12;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIChallengeLevel",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_ChallengeLevelCell> _challengeLevelCells;

	private ListScrollAdapter<UIN_OneItem> _rewardCells;

	private ListScrollAdapter<UIN_CommonImage> _weakItemCells;

	private UIN_ChallengeSweep _sweepNode;

	private UIN_CommonFormationDefaultTeam _formationTeam;

	private int _indexLevelCellSelected;

	private List<CfgChallengeLevel> _cfgChallengeLevels = new List<CfgChallengeLevel>();

	private IReadOnlyList<int> _rewardIds;

	private List<string> _weekItemImages = new List<string>();

	private int _currentChallengeType;

	private bool _isEnteringChallenge;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIChallengeLevel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIChallengeLevel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_challengeLevelCells = InitLoopScroll<UIN_ChallengeLevelCell>(ui.challengeLevelList, OnChallengeLevelCellChanged);
		_challengeLevelCells.InitSelector(UnitSelectType.ByExToggle, OnChallengeLevelCellSelected);
		_rewardCells = InitListScroll<UIN_OneItem>(ui.rewardItem, OnRewardCellChanged);
		_weakItemCells = InitListScroll<UIN_CommonImage>(ui.weakItem, OnWeakItemCellChanged);
		_formationTeam = InitChildNode<UIN_CommonFormationDefaultTeam>(ui.commonFormationDefaultTeam);
		_sweepNode = InitChildNode<UIN_ChallengeSweep>(ui.sweep);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIChallenge.assetBarItems);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_UIChallengeLevel uD_UIChallengeLevel = data as UD_UIChallengeLevel;
		_isEnteringChallenge = false;
		SetData(uD_UIChallengeLevel.challengeType);
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_UIChallengeLevel.Create(_currentChallengeType);
	}

	protected override void AddUGUIListener()
	{
		ui.sweepBtn.onClick.AddListener(OnClickSweepBtn);
		ui.enterBtn.onClick.AddListener(OnClickEnterBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetData(int challengeType)
	{
		_cfgChallengeLevels.Clear();
		_indexLevelCellSelected = 0;
		_currentChallengeType = challengeType;
		if (!TableCenter.challengeLevel.challengeTypeMap.TryGetValue(challengeType, out var value))
		{
			_challengeLevelCells?.RefillCells(0);
			return;
		}
		int level = GameDataCenter.PlayerData.level;
		for (int i = 0; i < value.Count; i++)
		{
			CfgChallengeLevel cfgChallengeLevel = TableCenter.challengeLevel.Get(value.get_Item(i));
			_cfgChallengeLevels.Add(cfgChallengeLevel);
			if (level >= cfgChallengeLevel.Unlock)
			{
				_indexLevelCellSelected = i;
			}
		}
		ShowView();
	}

	private void ShowView()
	{
		int startIndex = 0;
		for (int i = 0; i < _cfgChallengeLevels.Count; i++)
		{
			CfgChallengeLevel cfgChallengeLevel = _cfgChallengeLevels.get_Item(i);
			if (Singleton<ChallengeModule>.Instance.CheckChallengeLevelUnlock(cfgChallengeLevel.Id))
			{
				startIndex = i;
			}
		}
		_challengeLevelCells.RefillCellsToIndex(_cfgChallengeLevels.Count, startIndex);
	}

	private void OnChallengeLevelCellChanged(UIN_ChallengeLevelCell cell, int index)
	{
		cell.Show(_cfgChallengeLevels.get_Item(index));
	}

	private void OnChallengeLevelCellSelected(int index, UIN_ChallengeLevelCell cell, bool isOn)
	{
		if (isOn)
		{
			_indexLevelCellSelected = index;
			ShowChallengeLevelInfo();
		}
	}

	private void OnRewardCellChanged(UIN_OneItem cell, int index)
	{
		int num = index * 2;
		cell.Show(_rewardIds.get_Item(num), _rewardIds.get_Item(num + 1));
	}

	private void OnWeakItemCellChanged(UIN_CommonImage cell, int index)
	{
		cell.SetImage(_weekItemImages.get_Item(index));
	}

	private void ShowChallengeLevelInfo()
	{
		CfgChallenge cfgChallenge = TableCenter.challenge.Get(_currentChallengeType);
		if (cfgChallenge != null)
		{
			SetRawImageTexture(ui.imageBig, cfgChallenge.BG_fullPath);
			SetRawImageTexture(ui.levelImageBg, cfgChallenge.DiscIcon_fullPath);
		}
		ui.levelName.text = cfgChallenge.Name;
		CfgChallengeLevel cfgChallengeLevel = _cfgChallengeLevels.get_Item(_indexLevelCellSelected);
		_rewardIds = cfgChallengeLevel.Reward;
		int totalCount = cfgChallengeLevel.Reward.Count / 2;
		_rewardCells.RefillCells(totalCount);
		DealWeakDataList(cfgChallengeLevel);
		CfgMonsterTeamGroup cfgMonsterTeamGroup = TableCenter.monsterTeamGroup.Get(cfgChallengeLevel.MonsterTeamGroup);
		int formId = Singleton<FormationLastUsedModule>.Instance.Get("Challenge", _currentChallengeType, Singleton<FormationModule>.Instance.defaultFormId);
		_formationTeam.Show(cfgMonsterTeamGroup.MonsterTeamPower, formId);
		ui.sweepBtn.SetActive(Singleton<ChallengeModule>.Instance.HaveFinishedChallengeLevel(cfgChallengeLevel.Id));
	}

	private void DealWeakDataList(CfgChallengeLevel cfgChallengeLevel)
	{
		List<int> list = new List<int>();
		foreach (int item in TableCenter.monsterTeamGroup.Get(cfgChallengeLevel.MonsterTeamGroup).MonsterTeamID)
		{
			foreach (int item2 in TableCenter.monsterTeam.Get(item).MonsterId)
			{
				if (item2 <= 0)
				{
					continue;
				}
				CfgMonster cfgMonster = TableCenter.monster.Get(item2);
				if (cfgMonster == null)
				{
					continue;
				}
				foreach (int item3 in cfgMonster.WeakType)
				{
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
				}
			}
		}
		list.Sort();
		_weekItemImages.Clear();
		foreach (int item4 in list)
		{
			_weekItemImages.Add(APIUIBattle.GetWeakNessIcon((EWeaknessType)item4));
		}
		_weakItemCells.RefillCells(list.Count);
	}

	private void OnClickSweepBtn()
	{
		if (!_isEnteringChallenge && _formationTeam.formationData != null)
		{
			_sweepNode.Show(_cfgChallengeLevels.get_Item(_indexLevelCellSelected), _formationTeam.formationData.formId);
		}
	}

	private void OnClickEnterBtn()
	{
		if (!_isEnteringChallenge)
		{
			CfgChallengeLevel cfgChallengeLevel = _cfgChallengeLevels.get_Item(_indexLevelCellSelected);
			if (Singleton<ChallengeModule>.Instance.CheckChallengeLevelUnlock(cfgChallengeLevel.Id))
			{
				EnterChallenge().Forget();
			}
			else
			{
				NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_LevelLock).Forget();
			}
		}
	}

	private async UniTask EnterChallenge()
	{
		CfgChallengeLevel cfgChallengeLevel = _cfgChallengeLevels.get_Item(_indexLevelCellSelected);
		if (Singleton<ItemModule>.Instance.GetNum(4) < cfgChallengeLevel.Cost)
		{
			NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_NoPower, () =>
			{
				Singleton<ItemModule>.Instance.BuyItem(4);
			});
		}
		else
		{
			if (_formationTeam.formationData == null)
			{
				return;
			}
			_isEnteringChallenge = true;
			if (Singleton<ChallengeModule>.Instance.TryPrepareSettlementReturn(_currentChallengeType))
			{
				bool keepSettlementReturn = false;
				try
				{
					if ((await ChallengeModule.NetCore.CS_challenge(cfgChallengeLevel.Id, _formationTeam.formationData.formId, 1)).IsSuccess)
					{
						Singleton<FormationLastUsedModule>.Instance.SetPending("Challenge", _currentChallengeType, _formationTeam.formationData.formId);
						keepSettlementReturn = true;
					}
					return;
				}
				catch (OperationCanceledException)
				{
					return;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					return;
				}
				finally
				{
					Singleton<ChallengeModule>.Instance.CompleteChallengeRequest(keepSettlementReturn);
					_isEnteringChallenge = false;
				}
			}
			_isEnteringChallenge = false;
		}
	}
}
