using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class TeamBattlePanelController : ActivityPanelBase
{
	private MonoTeamBattlePanelController monoData;

	private ModelRecruitTeam _modelRecruitTeam;

	private ModelFriend _modelFriend;

	private ModelTask _modelTask;

	private List<uint> _friendlist;

	private bool showRecruit;

	private uint _timerId;

	private const float AutoRefreshRecruitInterval = 4f;

	private float _nextAutoRefreshRecruitTime;

	private bool _needUpdateRefreshButton;

	private new int _actId;

	private TaskRefreshType _taskRefreshType;

	private List<int> _taskIdList;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelRecruitTeam == null)
		{
			_modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		}
		Signals.Get<UpdateRecruitTeamListSignal>().AddListener(RefreshRecruitList);
		UIToggleEx component = monoData.listTabTitle.AddListItem().GetComponent<UIToggleEx>();
		component.onValueChanged.AddListener(OnTabRecruitClick);
		LocalizationManager.Instance.TryGetLanguage(110027uL, out var value);
		component.SetText(value);
		component.SetIsOnWithoutNotify(showRecruit);
		UIToggleEx component2 = monoData.listTabTitle.AddListItem().GetComponent<UIToggleEx>();
		component2.onValueChanged.AddListener(OnTabFriendClick);
		LocalizationManager.Instance.TryGetLanguage(386uL, out value);
		component2.SetText(value);
		component2.SetIsOnWithoutNotify(!showRecruit);
		_friendlist = _modelFriend.GetViewTypeList(FRIEND_VIEW_TYPE.ViewFriend);
		_friendlist.Sort(_modelFriend.FriendListSort);
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		Signals.Get<UpdatTaskSignal>().AddListener(OnTaskUpdate);
		Signals.Get<RecruitTeamStatusChangeSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<LeaveMatchTeamSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<AddMatchTeamUserSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<RemoveMatchTeamUserSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<MatchRoomWindowSignal>().AddListener(RefreshRecruitBtn);
		Signals.Get<UpdateMatchTeamSignal>().AddListener(RefreshRecruitBtn);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<UpdateRecruitTeamListSignal>().RemoveListener(RefreshRecruitList);
		monoData.listAwardList.Clear();
		monoData.listTabTitle.Clear();
		_taskIdList = null;
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnTaskUpdate);
		Signals.Get<RecruitTeamStatusChangeSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<AddMatchTeamUserSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<RemoveMatchTeamUserSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(RefreshRecruitBtn);
		Signals.Get<UpdateMatchTeamSignal>().RemoveListener(RefreshRecruitBtn);
	}

	protected override void __RefreshId(int id)
	{
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		RefreshActivity();
	}

	private void RefreshActivity()
	{
		monoData.listAwardList.IdleAll();
		int num = 0;
		int b = 0;
		_taskIdList = _modelTask.GetTaskListByActId(_actId);
		_taskRefreshType = TaskRefreshType.None;
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		if (taskGroupListByActId.Count > 0)
		{
			int key = taskGroupListByActId.get_Item(0);
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(key);
			if (activityTaskGroup != null)
			{
				_taskRefreshType = (TaskRefreshType)activityTaskGroup.RefreshType;
			}
		}
		if (_taskRefreshType == TaskRefreshType.Weekly)
		{
			string weeklyRemainTimeStr = GetWeeklyRemainTimeStr();
			monoData.txtWeeklyRemainTime.SetText(weeklyRemainTimeStr);
		}
		else
		{
			monoData.txtWeeklyRemainTime.SetText("");
		}
		for (int i = 0; i < _taskIdList.Count; i++)
		{
			monoData.listAwardList.AddListItem();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.listAwardList.transform as RectTransform);
		RectTransform component = monoData.sliderAccum.GetComponent<RectTransform>();
		List<(int, float)> list = new List<(int, float)>();
		for (int j = 0; j < _taskIdList.Count; j++)
		{
			int taskId = _taskIdList.get_Item(j);
			if (_modelTask.TryGetTaskInfo(taskId, out var taskinfo) && _modelTask.TryGetTaskTBInfo(taskId, out var taskUIInfo))
			{
				int progress = taskinfo.progress;
				int num2 = taskUIInfo.targets.get_Item(0);
				num = Mathf.Max(progress, num);
				b = Mathf.Max(num2, b);
				TeamBattleAwardItem component2 = monoData.listAwardList.GetItemByIndex(j).GetComponent<TeamBattleAwardItem>();
				component2.RefreshUI(taskinfo, taskUIInfo);
				RectTransform component3 = component2.monoData.goCompleted.GetComponent<RectTransform>();
				list.Add((num2, CalculateRange(component3, component)));
			}
		}
		float value = 0f;
		for (int k = 0; k < list.Count; k++)
		{
			if (num <= list.get_Item(k).Item1)
			{
				int num3 = ((k > 0) ? list.get_Item(k - 1).Item1 : 0);
				int item = list.get_Item(k).Item1;
				float a = ((k > 0) ? list.get_Item(k - 1).Item2 : 0f);
				float item2 = list.get_Item(k).Item2;
				float t = Mathf.InverseLerp(num3, item, num);
				value = Mathf.Lerp(a, item2, t);
				break;
			}
		}
		monoData.sliderAccum.value = value;
		monoData.txtIntegral.SetText(IntToStringCache.ToStringCached(num));
	}

	private float CalculateRange(RectTransform rectTrans, RectTransform sliderRectTrans)
	{
		float width = sliderRectTrans.rect.width;
		return (sliderRectTrans.InverseTransformPoint(rectTrans.position).x + width * sliderRectTrans.pivot.x) / width;
	}

	protected override void OnShow()
	{
		_needUpdateRefreshButton = true;
		RefreshView();
		RefreshActivity();
		TryRemoveTimer();
		AddTimer();
	}

	protected override void OnHide()
	{
		TryRemoveTimer();
	}

	private void RefreshView()
	{
		UIUtils.SetActive(monoData.scrollRecruitList.gameObject, showRecruit);
		UIUtils.SetActive(monoData.goBtn, showRecruit);
		UIUtils.SetActive(monoData.scrollTeamList.gameObject, !showRecruit);
		if (showRecruit)
		{
			RefreshRecruit();
		}
		else
		{
			RefreshFriendList();
		}
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnGradeClick()
	{
		_modelRecruitTeam.RefreshRecruitTeam();
		_needUpdateRefreshButton = true;
		RefreshUpdateTeamBtn(forceUpdate: true);
	}

	private void OnBtnRecruitClick()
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

	private void OnTabRecruitClick(bool isOn)
	{
		if (isOn)
		{
			showRecruit = true;
			RefreshView();
		}
	}

	private void OnTabFriendClick(bool isOn)
	{
		if (isOn)
		{
			showRecruit = false;
			RefreshView();
		}
	}

	private void RefreshUpdateTeamBtn(bool forceUpdate)
	{
		if (_needUpdateRefreshButton || forceUpdate)
		{
			long serverTimeStamp = Util.GetServerTimeStamp();
			long num = _modelRecruitTeam.GetNextRefreshColdDate() - serverTimeStamp;
			if (num > 0)
			{
				LocalizationManager.Instance.TryGetLanguage(8190uL, out var value);
				monoData.txtEnter.SetText(string.Format(value, num));
			}
			else
			{
				monoData.txtEnter.SetText(12080uL);
				_needUpdateRefreshButton = false;
			}
			monoData.btnGrade.interactable = num <= 0;
		}
	}

	private void RefreshRecruitList()
	{
		if (!showRecruit)
		{
			return;
		}
		List<ulong> showRecruitTeamIdList = _modelRecruitTeam.GetShowRecruitTeamIdList();
		monoData.goEmpty.SetActive(showRecruitTeamIdList.Count == 0);
		int dataCount = monoData.scrollRecruitList.DataCount;
		monoData.scrollRecruitList.InitScrollView();
		if (showRecruitTeamIdList.Count > 0)
		{
			System.Random random = new System.Random();
			List<ulong> dataList = showRecruitTeamIdList.OrderBy((ulong x) => random.Next()).Take(Mathf.Min(showRecruitTeamIdList.Count, 2)).ToList();
			monoData.scrollRecruitList.UpdateScrollView(dataList, dataCount == 0);
		}
		else
		{
			monoData.scrollRecruitList.UpdateScrollView(showRecruitTeamIdList, playUpdateAnim: false);
		}
		ShowEmpty(showRecruitTeamIdList.Count == 0);
	}

	private void RefreshFriendList()
	{
		monoData.scrollTeamList.UpdateScrollView(_friendlist);
		ShowEmpty(_friendlist.Count == 0);
	}

	private void ShowEmpty(bool b)
	{
		int num = (showRecruit ? 110017 : 110214);
		monoData.txtEmpty.SetText((ulong)num);
		UIUtils.SetActive(monoData.goEmpty, b);
	}

	private void TryRemoveTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void AddTimer()
	{
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
	}

	private void OnTimer()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
		if (_taskRefreshType == TaskRefreshType.Weekly)
		{
			string weeklyRemainTimeStr = GetWeeklyRemainTimeStr();
			monoData.txtWeeklyRemainTime.SetText(weeklyRemainTimeStr);
		}
		if (Time.time > _nextAutoRefreshRecruitTime)
		{
			RefreshRecruit();
		}
		RefreshUpdateTeamBtn(forceUpdate: false);
	}

	private string GetWeeklyRemainTimeStr()
	{
		long nextMondayRefreshUtc = Util.GetNextMondayRefreshUtc(-1L);
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		string text = UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(nextMondayRefreshUtc - serverTimeStampMs));
		if (LocalizationManager.Instance.TryGetLanguage(2319uL, out var value))
		{
			text = string.Format(value, text);
		}
		return text;
	}

	private void RefreshRecruit()
	{
		_nextAutoRefreshRecruitTime = Time.time + 4f;
		_modelRecruitTeam.DefaultFilter();
		_modelRecruitTeam.CS_GetPublishTeam();
		RefreshRecruitBtn();
		RefreshUpdateTeamBtn(forceUpdate: true);
	}

	private void OnTaskUpdate(int taskId)
	{
		if (_taskIdList != null && _taskIdList.Contains(taskId))
		{
			RefreshActivity();
		}
	}

	private void RefreshRecruitBtn(uint playerId)
	{
		RefreshRecruitBtn();
	}

	private void RefreshRecruitBtn()
	{
		_modelRecruitTeam.RefreshRecruitBtnImpl(monoData.btnRecruit, monoData.btnStopRecruit, monoData.btnDisableRecruit, monoData.txtStopRecruit, monoData.txtDisableRecruit);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTeamBattlePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		monoData.btnGrade.onClick.AddListener(OnBtnGradeClick);
		monoData.btnRecruit.onClick.AddListener(OnBtnRecruitClick);
		monoData.btnStopRecruit.onClick.AddListener(OnBtnRecruitClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		monoData.btnGrade.onClick.RemoveListener(OnBtnGradeClick);
		monoData.btnRecruit.onClick.RemoveListener(OnBtnRecruitClick);
		monoData.btnStopRecruit.onClick.RemoveListener(OnBtnRecruitClick);
	}
}
