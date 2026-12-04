using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIPetEggChallengeLevel : UIBaseWindow
{
	protected class UIB_UIPetEggChallengeLevel
	{
		public GameObject topLeftBack { get; protected set; }

		public ExRawImage levelImageBg { get; protected set; }

		public ExText levelName { get; protected set; }

		public GameObject weakItem { get; protected set; }

		public GameObject rewardItem { get; protected set; }

		public ExButton enterBtn { get; protected set; }

		public ExLoopHorizontalScrollRect challengeLevelList { get; protected set; }

		public GameObject sweep { get; protected set; }

		public ExRawImage imageBig { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject commonFormationDefaultTeam { get; protected set; }

		public ExText textCD { get; protected set; }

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
			__binding.TryGetVariableValue<ExButton>("enterBtn", out var value6);
			enterBtn = value6;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("challengeLevelList", out var value7);
			challengeLevelList = value7;
			__binding.TryGetVariableValue<GameObject>("sweep", out var value8);
			sweep = value8;
			__binding.TryGetVariableValue<ExRawImage>("imageBig", out var value9);
			imageBig = value9;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value10);
			assetBar = value10;
			__binding.TryGetVariableValue<GameObject>("commonFormationDefaultTeam", out var value11);
			commonFormationDefaultTeam = value11;
			__binding.TryGetVariableValue<ExText>("textCD", out var value12);
			textCD = value12;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetEggChallengeLevel",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_PetEggChallengeLevelCell> _petEggChallengeLevelAdapter;

	private ListScrollAdapter<UIN_OneItem> _rewardCells;

	private ListScrollAdapter<UIN_CommonImage> _weakItemCells;

	private PetEggChallengeData _petEggChallengeData;

	private UIN_CommonFormationDefaultTeam _formationTeam;

	private int _indexLevelCellSelected;

	private List<int> _weakItemList;

	private IReadOnlyList<int> _rewardIds;

	private float _lastUpdateTime;

	private bool _isEnteringChallenge;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_UIPetEggChallengeLevel _ud => _data as UD_UIPetEggChallengeLevel;

	protected UIB_UIPetEggChallengeLevel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetEggChallengeLevel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIChallenge.assetBarItems);
		_petEggChallengeLevelAdapter = InitLoopScroll<UIN_PetEggChallengeLevelCell>(ui.challengeLevelList, OnChallengeLevelCellChanged);
		_petEggChallengeLevelAdapter.InitSelector(UnitSelectType.ByExToggle, OnChallengeLevelCellSelected);
		_rewardCells = InitListScroll<UIN_OneItem>(ui.rewardItem, OnRewardCellChanged);
		_weakItemCells = InitListScroll<UIN_CommonImage>(ui.weakItem, OnWeakItemCellChanged);
		InitChildNode<UIN_ChallengeSweep>(ui.sweep);
		_formationTeam = InitChildNode<UIN_CommonFormationDefaultTeam>(ui.commonFormationDefaultTeam);
	}

	protected override void OnShow(UIBaseData data)
	{
		_isEnteringChallenge = false;
		RefreshView();
		ui.enterBtn.interactable = true;
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_UIPetEggChallengeLevel.Create(_ud.petEggChallengeCid);
	}

	protected override void AddUGUIListener()
	{
		ui.enterBtn.onClick.AddListener(OnClickEnterBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		if (!(Time.time - _lastUpdateTime < 1f))
		{
			_lastUpdateTime = Time.time;
			RefreshChallengeCD();
		}
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		if (_ud != null && Singleton<PetEggChallengeModule>.Instance.TryGetPetEggChallengeData(_ud.petEggChallengeCid, out _petEggChallengeData))
		{
			_petEggChallengeLevelAdapter.RefillCells(_petEggChallengeData.petEggChallengeLevelDatas.Count);
		}
	}

	private void OnChallengeLevelCellChanged(UIN_PetEggChallengeLevelCell cell, int index)
	{
		cell.Show(_petEggChallengeData.petEggChallengeLevelDatas.get_Item(index));
	}

	private void OnChallengeLevelCellSelected(int index, UIN_PetEggChallengeLevelCell cell, bool isOn)
	{
		if (isOn)
		{
			_indexLevelCellSelected = index;
			ShowChallengeLevelInfo();
		}
	}

	private void ShowChallengeLevelInfo()
	{
		PetEggChallengeLevelData petEggChallengeLevelData = _petEggChallengeData.petEggChallengeLevelDatas.get_Item(_indexLevelCellSelected);
		SetRawImageTexture(ui.imageBig, _petEggChallengeData.cfgInfo.BG_fullPath);
		SetRawImageTexture(ui.levelImageBg, _petEggChallengeData.cfgInfo.DiscIcon_fullPath);
		ui.levelName.text = _petEggChallengeData.cfgInfo.Name;
		_rewardIds = petEggChallengeLevelData.cfgInfo.Reward;
		_rewardCells.RefillCells(_rewardIds.Count / 2);
		_weakItemList = petEggChallengeLevelData.GetLevelWeekIds();
		_weakItemCells.RefillCells(_weakItemList.Count);
		int formId = Singleton<FormationLastUsedModule>.Instance.Get("PetEggChallenge", _petEggChallengeData.petEggChallengeCid, Singleton<FormationModule>.Instance.defaultFormId);
		_formationTeam.Show(petEggChallengeLevelData.cfgInfo.CombatPower, formId);
	}

	private void RefreshChallengeCD()
	{
		TimeSpan petEggChallengeCD = Singleton<PetEggChallengeModule>.Instance.GetPetEggChallengeCD();
		if (petEggChallengeCD.TotalSeconds > 0.0)
		{
			ui.textCD.text = petEggChallengeCD.ToString("hh\\:mm\\:ss");
		}
		else
		{
			ui.textCD.text = "";
		}
	}

	private void OnClickEnterBtn()
	{
		if (_isEnteringChallenge)
		{
			return;
		}
		if (!_petEggChallengeData.petEggChallengeLevelDatas.get_Item(_indexLevelCellSelected).IsUnlock())
		{
			NoticeModule.ShowNotice(APIUIPetEggChallengeLevel.NoticeCid_PetEggChallengeLevelLock).Forget();
			return;
		}
		TimeSpan petEggChallengeCD = Singleton<PetEggChallengeModule>.Instance.GetPetEggChallengeCD();
		if (petEggChallengeCD.TotalSeconds > 0.0)
		{
			NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_CommonFloat, APIUIPetEggChallengeLevel.PetEggChallengeTimeStr(petEggChallengeCD.ToString("hh\\:mm\\:ss")));
		}
		else if (_formationTeam.formationData != null)
		{
			EnterChallenge().Forget();
		}
	}

	private async UniTask EnterChallenge()
	{
		if (_isEnteringChallenge)
		{
			return;
		}
		PetEggChallengeLevelData petEggChallengeLevelData = _petEggChallengeData.petEggChallengeLevelDatas.get_Item(_indexLevelCellSelected);
		_isEnteringChallenge = true;
		ui.enterBtn.interactable = false;
		bool keepSettlementReturn = false;
		if (!Singleton<PetEggChallengeModule>.Instance.TryPrepareSettlementReturn(_petEggChallengeData.petEggChallengeCid))
		{
			_isEnteringChallenge = false;
			ui.enterBtn.interactable = true;
			return;
		}
		bool requestPrepared = true;
		try
		{
			if ((await PetEggChallengeModule.NetCore.CS_challenge(petEggChallengeLevelData.cfgInfo.Id, _formationTeam.formationData.formId)).IsSuccess)
			{
				Singleton<FormationLastUsedModule>.Instance.SetPending("PetEggChallenge", _petEggChallengeData.petEggChallengeCid, _formationTeam.formationData.formId);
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
				Singleton<PetEggChallengeModule>.Instance.CompleteChallengeRequest(keepSettlementReturn);
			}
			_isEnteringChallenge = false;
			ui.enterBtn.interactable = true;
		}
	}

	private void OnRewardCellChanged(UIN_OneItem cell, int index)
	{
		int num = index * 2;
		cell.Show(_rewardIds.get_Item(num), _rewardIds.get_Item(num + 1));
	}

	private void OnWeakItemCellChanged(UIN_CommonImage cell, int index)
	{
		string weakNessIcon = APIUIBattle.GetWeakNessIcon((EWeaknessType)_weakItemList.get_Item(index));
		cell.SetImage(weakNessIcon);
	}
}
