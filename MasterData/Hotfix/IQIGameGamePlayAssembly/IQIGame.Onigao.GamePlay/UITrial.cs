using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITrial : UIBaseWindow
{
	protected class UIB_UITrial
	{
		public GameObject topLeftBack { get; protected set; }

		public ExButton btnEmpty { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject tower { get; protected set; }

		public GameObject challenge { get; protected set; }

		public GameObject toggleGroup { get; protected set; }

		public GameObject petEggChallenge { get; protected set; }

		public GameObject residentActivities { get; protected set; }

		public GameObject toggle_04 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExButton>("btnEmpty", out var value2);
			btnEmpty = value2;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value3);
			assetBar = value3;
			__binding.TryGetVariableValue<GameObject>("tower", out var value4);
			tower = value4;
			__binding.TryGetVariableValue<GameObject>("challenge", out var value5);
			challenge = value5;
			__binding.TryGetVariableValue<GameObject>("toggleGroup", out var value6);
			toggleGroup = value6;
			__binding.TryGetVariableValue<GameObject>("petEggChallenge", out var value7);
			petEggChallenge = value7;
			__binding.TryGetVariableValue<GameObject>("residentActivities", out var value8);
			residentActivities = value8;
			__binding.TryGetVariableValue<GameObject>("toggle_04", out var value9);
			toggle_04 = value9;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITrial",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIN_Challenge _challenge;

	private UIN_Tower _tower;

	private UIN_PetEggChallenge _petEggChallenge;

	private UIN_ResidentActivities _residentActivityes;

	private PrearrangedListAdapter<UIN_CommonToggle> tags;

	private readonly List<TrialTabEnumType> _visibleTabs = new List<TrialTabEnumType>();

	private TrialTabEnumType _selectTab;

	private int _challengeID;

	private int _towerID;

	private int _petEggChallengeID;

	private int _residentActivityID;

	private UIBaseNode _currentChildView;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITrial ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITrial();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_challenge = InitChildNode<UIN_Challenge>(ui.challenge);
		_tower = InitChildNode<UIN_Tower>(ui.tower);
		_petEggChallenge = InitChildNode<UIN_PetEggChallenge>(ui.petEggChallenge);
		_residentActivityes = InitChildNode<UIN_ResidentActivities>(ui.residentActivities);
		tags = InitPrearrangedList<UIN_CommonToggle>(ui.toggleGroup, OnTagChanged);
		tags.InitSelector(UnitSelectType.ByExToggle, OnTagSelected);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIChallenge.assetBarItems);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_UITrial uD_UITrial = data as UD_UITrial;
		_selectTab = uD_UITrial.trialTab;
		_challengeID = uD_UITrial.challengeID;
		_towerID = uD_UITrial.towerID;
		_petEggChallengeID = uD_UITrial.petEggChallengeID;
		_residentActivityID = uD_UITrial.residentActivityID;
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_UITrial.NewFromPool().Sync(_selectTab, _challenge.selectChallengeID, _tower.selectTowerID, _petEggChallenge.selectPetEggChallengeID, _residentActivityes.selectActivityID);
	}

	protected override void AddUGUIListener()
	{
		ui.btnEmpty.onClick.AddListener(OnClickEmpty);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.UpdateResidentActivitiesEvent, OnUpdateResidentActivities);
		uiMsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		bool flag = Singleton<FunctionModule>.Instance.CheckIsOpen(10031);
		bool flag2 = Singleton<FunctionModule>.Instance.CheckIsOpen(10033);
		bool flag3 = RefreshTabs();
		if (!CheckTabFunctionOpen(_selectTab))
		{
			_selectTab = TrialTabEnumType.Challenge;
		}
		int selectIndex = _visibleTabs.IndexOf(_selectTab);
		int length = Enum.GetValues(typeof(TrialTabEnumType)).Length;
		tags.RefillCells(length, selectIndex);
		if (!flag)
		{
			tags.nodes.get_Item(1).Hide();
		}
		if (!flag2)
		{
			tags.nodes.get_Item(2).Hide();
		}
		if (!flag3)
		{
			tags.nodes.get_Item(3).Hide();
		}
	}

	private void OnUpdateResidentActivities()
	{
		RefreshView();
	}

	private void CheckFuncOpen(int functionType)
	{
		if (functionType == 10031 || functionType == 10033)
		{
			RefreshView();
		}
	}

	private void OnTagChanged(UIN_CommonToggle item, int index)
	{
		item.Show(index);
	}

	private void OnTagSelected(int index, UIN_CommonToggle item, bool isOn)
	{
		if (!isOn || index < 0 || index >= _visibleTabs.Count)
		{
			return;
		}
		TrialTabEnumType trialTabEnumType = _visibleTabs.get_Item(index);
		if (!CheckTabFunctionOpen(trialTabEnumType))
		{
			int num = _visibleTabs.IndexOf(_selectTab);
			tags.SetSelected(index, isOn: false, needNotify: false);
			if (num >= 0)
			{
				tags.SetSelected(num, isOn: true, needNotify: false);
			}
		}
		else
		{
			_selectTab = trialTabEnumType;
			RefreshPanel();
		}
	}

	private bool CheckTabFunctionOpen(TrialTabEnumType trialTab)
	{
		return trialTab switch
		{
			TrialTabEnumType.Tower => Singleton<FunctionModule>.Instance.CheckIsOpen(10031), 
			TrialTabEnumType.PetEggChallenge => Singleton<FunctionModule>.Instance.CheckIsOpen(10033), 
			TrialTabEnumType.ResidentActivities => Singleton<TrialResidentActivityModule>.Instance.IsOpenTrialResidentActivity(), 
			_ => true, 
		};
	}

	private bool RefreshTabs()
	{
		_visibleTabs.Clear();
		_visibleTabs.Add(TrialTabEnumType.Challenge);
		_visibleTabs.Add(TrialTabEnumType.Tower);
		_visibleTabs.Add(TrialTabEnumType.PetEggChallenge);
		_visibleTabs.Add(TrialTabEnumType.ResidentActivities);
		return Singleton<TrialResidentActivityModule>.Instance.IsOpenTrialResidentActivity();
	}

	private void RefreshPanel()
	{
		if (!CheckTabFunctionOpen(_selectTab))
		{
			_selectTab = TrialTabEnumType.Challenge;
		}
		_currentChildView?.Hide();
		_currentChildView = null;
		switch (_selectTab)
		{
		case TrialTabEnumType.Challenge:
			_challenge.Show(_challengeID);
			_currentChildView = _challenge;
			break;
		case TrialTabEnumType.Tower:
			_tower.Show(_towerID);
			_currentChildView = _tower;
			break;
		case TrialTabEnumType.PetEggChallenge:
			_petEggChallenge.Show(_petEggChallengeID);
			_currentChildView = _petEggChallenge;
			break;
		case TrialTabEnumType.ResidentActivities:
			_residentActivityes.Show(_residentActivityID);
			_currentChildView = _residentActivityes;
			break;
		}
	}

	private void OnClickEmpty()
	{
		NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_EmptyClick);
	}
}
