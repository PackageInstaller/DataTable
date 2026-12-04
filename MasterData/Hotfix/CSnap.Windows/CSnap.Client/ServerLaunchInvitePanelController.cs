using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Setting;
using Model;
using UnityEngine;
using cfg;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class ServerLaunchInvitePanelController : ActivityPanelBase
{
	private MonoServerLaunchInvitePanelController monoData;

	private ModelInvite _modelInvite;

	private ModelTask _modelTask;

	private List<ServerLaunchInviteCellItem_New> _taskGroupItem = new List<ServerLaunchInviteCellItem_New>();

	private uint _timerId;

	private int specialTaskId = 389;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelInvite == null)
		{
			_modelInvite = ModelFacade4Lobby.GetModel<ModelInvite>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (monoData == null)
		{
			monoData = GetComponent<MonoServerLaunchInvitePanelController>();
		}
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
		RefreshUI();
		Signals.Get<BinderInviteRefreshSignal>().AddListener(RefreshUI);
		Signals.Get<UpdateTaskEndSignal>().AddListener(RefreshUI);
	}

	protected override void OnClose()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<BinderInviteRefreshSignal>().RemoveListener(RefreshUI);
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI()
	{
		RefreshTask();
		RefreshInviteGrp();
		RefreshGetBtn();
	}

	private void RefreshGetBtn()
	{
		int binderRewardCount = _modelInvite.GetBinderRewardCount();
		int binderHasGetRewardCount = _modelInvite.GetBinderHasGetRewardCount();
		monoData.goCanGet.SetActive(binderRewardCount > 0);
		if (binderRewardCount > 0)
		{
			monoData.goCanGet.GetComponent<Animation>().Play();
		}
		monoData.goNormal.SetActive(binderRewardCount <= 0);
		monoData.btnGet.interactable = binderRewardCount > 0;
		KeyValuePair<int, int> keyValuePair = PbConfigManager.GetTables().TbSocialFission.Get(1).BindeeRewards.First();
		monoData.txtNormalNum.SetText((keyValuePair.Value * binderHasGetRewardCount).ToString());
		monoData.txtGetNum.SetText((keyValuePair.Value * binderRewardCount).ToString());
	}

	private void RefreshTask()
	{
		ClearTaskItem();
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
			if (activityTaskGroup.Showtype != 0)
			{
				specialTaskId = activityTaskGroup.TaskIdList.get_Item(0);
				continue;
			}
			GameObject gameObject = monoData.listInvite.AddListItem();
			gameObject.GetComponent<ServerLaunchInviteCellItem_New>().SetData(_actId, taskGroupListByActId.get_Item(i));
			_taskGroupItem.Add(gameObject.GetComponent<ServerLaunchInviteCellItem_New>());
		}
		RefreshSingleTask();
	}

	private void RefreshSingleTask()
	{
		if (!_modelTask.TryGetTaskInfo(specialTaskId, out var taskinfo))
		{
			Debug.LogError("！！！当前任务查询失败：" + specialTaskId);
		}
		if (taskinfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> reward in PbConfigManager.GetTables().TbActivityTask.Get(specialTaskId).Rewards)
		{
			monoData.txtNormalNum.SetText(reward.Value.ToString());
		}
	}

	private void ClearTaskItem()
	{
		for (int i = 0; i < _taskGroupItem.Count; i++)
		{
			_taskGroupItem.get_Item(i).DisposeCell();
		}
		_taskGroupItem.Clear();
		monoData.listInvite.IdleAll();
	}

	private void RefreshInviteGrp()
	{
		monoData.txtCode.text = _modelInvite.GetInviteCode();
	}

	private void OnBtnCheckClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnSingleCheckClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ServerLaunchInviteAchievePanelController");
	}

	private void OnBtnTeamCheckClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ServerLaunchInviteAchievePanelController");
	}

	private void OnBtnCopyClick()
	{
		GUIUtility.systemCopyBuffer = monoData.txtCode.text;
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(8501uL);
	}

	private void OnBtnShareClick()
	{
		Application.OpenURL(FormatShareLink());
	}

	private void OnBtnGetClick()
	{
		if (_modelInvite.GetBinderRewardCount() > 0)
		{
			_modelInvite.Req_GetInviteReward();
		}
	}

	private string FormatShareLink()
	{
		string share = PbConfigManager.GetTables().TbSocialFission.Get(1).Share;
		string roleName = ModelFacade4All.GetModel<ModelPlayer>().RoleName;
		string inviteCode = _modelInvite.GetInviteCode();
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		int headId = model.UserData.head.headId;
		int frameId = model.UserData.head.frameId;
		Tables tables = PbConfigManager.GetTables();
		DecorationConfig decorationConfig = tables.TbDecoration.Get(headId);
		DecorationConfig decorationConfig2 = tables.TbDecoration.Get(frameId);
		Icon icon = tables.TBIcon.Get(decorationConfig.Icon);
		Icon icon2 = tables.TBIcon.Get(decorationConfig2.Icon);
		string[] array = icon.SpritePath.Split('/');
		string text = array[array.Length - 1].Replace(".png", "");
		string[] array2 = icon2.SpritePath.Split('/');
		string text2 = array2[array2.Length - 1].Replace(".png", "");
		if (string.IsNullOrEmpty(share) || string.IsNullOrEmpty(roleName) || string.IsNullOrEmpty(inviteCode) || string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return "https://gffc.hecategames.com/active/shareboost";
		}
		return $"{share}?name={roleName}&code={inviteCode}&lang={RuntimeSetting<LocalizationSetting>.inst.languageSelectType}&icon={text}&frame={text2}";
	}

	private void OnTimer()
	{
		monoData.txtEndTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	protected override void __RefreshId(int id)
	{
		if (_actId == id)
		{
			RefreshUI();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoServerLaunchInvitePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCheck.onClick.AddListener(OnBtnCheckClick);
		monoData.btnCopy.onClick.AddListener(OnBtnCopyClick);
		monoData.btnShare.onClick.AddListener(OnBtnShareClick);
		monoData.btnGet.onClick.AddListener(OnBtnGetClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCheck.onClick.RemoveListener(OnBtnCheckClick);
		monoData.btnCopy.onClick.RemoveListener(OnBtnCopyClick);
		monoData.btnShare.onClick.RemoveListener(OnBtnShareClick);
		monoData.btnGet.onClick.RemoveListener(OnBtnGetClick);
	}
}
