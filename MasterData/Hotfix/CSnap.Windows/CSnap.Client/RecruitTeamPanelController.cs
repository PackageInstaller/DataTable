using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RecruitTeamPanelController : APanelController
{
	private MonoRecruitTeamPanelController monoData;

	private const float GetPublishIntervalTime = 4f;

	private const float UpdateIntervalTime = 1f;

	private bool OnSearch;

	private float deltaTime;

	private float pullDeltaTime;

	private ModelRecruitTeam _modelRecruitTeam;

	private float position = -1f;

	private int curMaxCount;

	private List<ulong> teamIdList;

	private ScrollView scrollView;

	private bool filterShow;

	private bool init;

	private List<int> _listGameMode;

	private List<string> _dropDownOptions;

	protected override void OnOpen()
	{
		init = false;
		Signals.Get<UpdateRecruitTeamListSignal>().AddListener(RefreshRecruitTeamList);
		Signals.Get<RecruitTeamStatusChangeSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<LeaveMatchTeamSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<MatchEnterTeamSignal>().AddListener(OnBtnCloseClick);
		Signals.Get<MatchRoomWindowSignal>().AddListener(SetButtonStatus);
		Signals.Get<UpdateMatchTeamSignal>().AddListener(SetButtonStatus);
		Signals.Get<AddMatchTeamUserSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<RemoveMatchTeamUserSignal>().AddListener(RefreshRecruitBtn);
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		_modelRecruitTeam.DefaultFilter();
		position = 0f;
		curMaxCount = 0;
		pullDeltaTime = 0f;
		AddUpdate();
		scrollView = monoData.scrollList.GetComponent<ScrollView>();
		filterShow = false;
		AutoRefreshRecruitTeam();
		SetButtonStatus();
		init = true;
		InitDropdownList();
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateRecruitTeamListSignal>().RemoveListener(RefreshRecruitTeamList);
		Signals.Get<RecruitTeamStatusChangeSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<MatchEnterTeamSignal>().RemoveListener(OnBtnCloseClick);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(SetButtonStatus);
		Signals.Get<UpdateMatchTeamSignal>().RemoveListener(SetButtonStatus);
		Signals.Get<AddMatchTeamUserSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<RemoveMatchTeamUserSignal>().RemoveListener(RefreshRecruitBtn);
		RemoveUpdate();
		CloseRecruitTeamPanel();
		ClearDropdownList();
	}

	protected override void OnShow()
	{
		RefreshDropdownValue();
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		deltaTime += Time.deltaTime;
		if (deltaTime >= 1f)
		{
			pullDeltaTime += deltaTime;
			deltaTime = 0f;
			RefreshUpdateTeamBtn();
			RefreshQuickJoinTeamBtn();
			if (pullDeltaTime >= 4f)
			{
				pullDeltaTime = 0f;
				AutoRefreshRecruitTeam();
			}
		}
	}

	private void AutoRefreshRecruitTeam()
	{
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		_modelRecruitTeam.CS_GetPublishTeam();
	}

	public void CloseRecruitTeamPanel()
	{
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		_modelRecruitTeam.CS_ExitViewPublishTeam();
	}

	private void RefreshList()
	{
		if (init)
		{
			bool flag = monoData.scrollList.DataCount == 0;
			teamIdList = _modelRecruitTeam.GetShowRecruitTeamIdList();
			monoData.scrollList.InitScrollView();
			monoData.scrollList.UpdateScrollView(teamIdList, flag && teamIdList.Count > 0);
			SetPosition();
		}
	}

	private void RefreshRecruitTeamList()
	{
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		RefreshList();
		bool active = teamIdList.Count == 0;
		scrollView.enabled = true;
		monoData.goEmpty.SetActive(active);
	}

	private void RefreshRecruitBtn(uint playerId)
	{
		RefreshRecruitBtn();
	}

	private void RefreshRecruitBtn()
	{
		_modelRecruitTeam.RefreshRecruitBtnImpl(monoData.btnPublish, monoData.btnStopPublish, monoData.btnCanNoPublish, monoData.txtStopPublish, monoData.txtCanNoPublish);
	}

	private void RefreshUpdateTeamBtn()
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		long num = _modelRecruitTeam.GetNextRefreshColdDate() - serverTimeStamp;
		UIUtils.SetActive(monoData.imgUpdateBg.gameObject, num <= 0);
		UIUtils.SetActive(monoData.goUpdateBtnDown, num > 0);
		UIUtils.SetActive(monoData.txtUpdateNum.gameObject, num > 0);
		if (num > 0)
		{
			LocalizationManager.Instance.TryGetLanguage(8190uL, out var value);
			monoData.txtUpdateNum.SetText(string.Format(value, num));
			monoData.btnUpdate.interactable = false;
		}
		else
		{
			monoData.btnUpdate.interactable = true;
		}
	}

	private void RefreshQuickJoinTeamBtn()
	{
		UIUtils.SetActive(monoData.btnQuick.gameObject, flag: false);
	}

	private void SetButtonStatus()
	{
		RefreshRecruitBtn();
		RefreshUpdateTeamBtn();
		RefreshQuickJoinTeamBtn();
	}

	private float GetPosition()
	{
		return (1f - scrollView.verticalNormalizedPosition) * scrollView.content.rect.height;
	}

	private void SetPosition()
	{
		scrollView.verticalNormalizedPosition = 1f - position / scrollView.content.rect.height;
		ClearPosition();
	}

	private void ClearPosition()
	{
		position = -1f;
	}

	private void OnBtnUpdateClick()
	{
		_modelRecruitTeam.RefreshRecruitTeam();
		RefreshUpdateTeamBtn();
	}

	private void OnBtnQuickClick()
	{
		_modelRecruitTeam.FastJoinRecruitTeam();
		RefreshQuickJoinTeamBtn();
	}

	private void OnBtnPublishClick()
	{
		if (_modelRecruitTeam.CheckIsOpenRecruit())
		{
			_modelRecruitTeam.CS_PullOffTeam();
		}
		else
		{
			_modelRecruitTeam.CS_PublishTeam();
		}
	}

	private void OnBtnStopPublishClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9129uL);
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	private void OnDropdownOpen()
	{
		ReloadDropdownList();
	}

	private void OnDropdownClick(int index)
	{
		if (FindCurrentDropdownIndex() != index)
		{
			_modelRecruitTeam.DefaultFilter();
			if (index > 0)
			{
				_modelRecruitTeam.GetFilterInstance().AddModeFilter(_listGameMode.get_Item(index), flag: true);
			}
			_modelRecruitTeam.CS_GetPublishTeam();
		}
	}

	private void ReloadDropdownList()
	{
		_listGameMode.Clear();
		_dropDownOptions.Clear();
		_listGameMode.Add(0);
		LocalizationManager.Instance.TryGetLanguage(110247uL, out var value);
		_dropDownOptions.Add(value);
		TbGameModeLobby tbGameModeLobby = PbConfigManager.GetTables().TbGameModeLobby;
		foreach (int canFilterMode in _modelRecruitTeam.GetCanFilterModeList())
		{
			GameModeLobby gameModeLobby = tbGameModeLobby.Get(canFilterMode);
			if (gameModeLobby == null)
			{
				continue;
			}
			if (gameModeLobby.TimeLimit != null && gameModeLobby.TimeLimit.Count > 1)
			{
				long serverTimeStampMs = Util.GetServerTimeStampMs();
				if (serverTimeStampMs < Util.TBConvertToUnixTimestampMs(gameModeLobby.TimeLimit.get_Item(0), isLocalTime: true) || serverTimeStampMs >= Util.TBConvertToUnixTimestampMs(gameModeLobby.TimeLimit.get_Item(1), isLocalTime: true))
				{
					continue;
				}
			}
			_listGameMode.Add(canFilterMode);
			GameModeLobby gameModeLobby2 = PbConfigManager.GetTables().TbGameModeLobby.Get(canFilterMode);
			LocalizationManager.Instance.TryGetLanguage((ulong)gameModeLobby2.GameModeName.GetValueOrDefault(), out var value2);
			_dropDownOptions.Add(value2);
		}
		monoData.dropdownFilter.ClearOptions();
		monoData.dropdownFilter.AddOptions(_dropDownOptions);
		int valueWithoutNotify = FindCurrentDropdownIndex();
		monoData.dropdownFilter.SetValueWithoutNotify(valueWithoutNotify);
	}

	private void InitDropdownList()
	{
		_listGameMode = CollectionPool<List<int>, int>.Get();
		_dropDownOptions = CollectionPool<List<string>, string>.Get();
		ReloadDropdownList();
	}

	private void RefreshDropdownValue()
	{
		int valueWithoutNotify = FindCurrentDropdownIndex();
		monoData.dropdownFilter.SetValueWithoutNotify(valueWithoutNotify);
	}

	private int FindCurrentDropdownIndex()
	{
		int result = 0;
		List<int> currentMode = _modelRecruitTeam.GetFilterInstance().CurrentMode;
		if (currentMode.Count > 0)
		{
			result = _listGameMode.IndexOf(currentMode.get_Item(0));
			result = Mathf.Max(0, result);
		}
		return result;
	}

	private void ClearDropdownList()
	{
		if (_listGameMode != null)
		{
			_listGameMode.Clear();
			CollectionPool<List<int>, int>.Release(_listGameMode);
			_listGameMode = null;
		}
		if (_dropDownOptions != null)
		{
			_dropDownOptions.Clear();
			CollectionPool<List<string>, string>.Release(_dropDownOptions);
			_dropDownOptions = null;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRecruitTeamPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnUpdate.onClick.AddListener(OnBtnUpdateClick);
		monoData.btnQuick.onClick.AddListener(OnBtnQuickClick);
		monoData.btnPublish.onClick.AddListener(OnBtnPublishClick);
		monoData.btnStopPublish.onClick.AddListener(OnBtnPublishClick);
		monoData.btnCanNoPublish.onClick.AddListener(OnBtnPublishClick);
		monoData.btnMask.onClick.AddListener(OnBtnCloseClick);
		monoData.dropdownFilter.onClick.AddListener(OnDropdownOpen);
		monoData.dropdownFilter.onValueChanged.AddListener(OnDropdownClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnUpdate.onClick.RemoveListener(OnBtnUpdateClick);
		monoData.btnQuick.onClick.RemoveListener(OnBtnQuickClick);
		monoData.btnPublish.onClick.RemoveListener(OnBtnPublishClick);
		monoData.btnStopPublish.onClick.AddListener(OnBtnPublishClick);
		monoData.btnCanNoPublish.onClick.AddListener(OnBtnPublishClick);
		monoData.btnMask.onClick.RemoveListener(OnBtnCloseClick);
		monoData.dropdownFilter.onClick.AddListener(OnDropdownOpen);
		monoData.dropdownFilter.onValueChanged.RemoveListener(OnDropdownClick);
	}
}
