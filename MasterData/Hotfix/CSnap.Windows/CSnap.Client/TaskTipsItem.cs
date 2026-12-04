using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using ProtoObject;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class TaskTipsItem : AUIItemView
{
	private MonoTaskTipsItem _monoData;

	private ModelTask _taskModel;

	private List<Image> _imgLeftList;

	private List<Image> _imgLeftCompleteList;

	private List<TextMeshProUGUI> _txtDescriptionList;

	private List<TextMeshProUGUI> _txtNumList;

	private List<TextMeshProUGUI> _txtBaseNumList;

	private List<UIButton> _btnItemList;

	private readonly Color _onLeftComplete = new Color(0.953f, 0.953f, 0.953f);

	private readonly Color _onRightComplete = new Color(1f, 1f, 1f);

	private readonly Color _onRightWorking = new Color(0f, 0f, 0f, 0.9f);

	private readonly Color _onLeftWorking = new Color(0f, 0f, 0f, 0.83f);

	private readonly Color _baseNumOnComplete = new Color(0.412f, 0.412f, 0.412f);

	private readonly Color _baseNumOnWorking = new Color(0.749f, 0.749f, 0.749f);

	private bool _isDrop;

	private uint _dropDownTimer;

	private readonly StringBuilderPool _builderPool = new StringBuilderPool();

	protected override void OnInit()
	{
		_monoData = GetComponent<MonoTaskTipsItem>();
		_imgLeftCompleteList = new List<Image> { _monoData.imgItemBgLeftComplete1, _monoData.imgItemBgLeftComplete2, _monoData.imgItemBgLeftComplete3 };
		_txtDescriptionList = new List<TextMeshProUGUI> { _monoData.txtDescription1, _monoData.txtDescription2, _monoData.txtDescription3 };
		_btnItemList = new List<UIButton> { _monoData.btnItem1, _monoData.btnItem2, _monoData.btnItem3 };
	}

	protected override void OnOpen()
	{
		Signals.Get<UpdateTipTasksSignal>().AddListener(OnUpdateTipTasks);
		if (_taskModel == null)
		{
			_taskModel = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_taskModel != null)
		{
			OnUpdateTipTasks(_taskModel.GetNeedTipTaskId());
		}
		foreach (UIButton btnItem in _btnItemList)
		{
			btnItem.gameObject.SetActive(value: false);
		}
		Signals.Get<LanguageSwitchSignal>().AddListener(OnLanguageSwitchSignal);
		Signals.Get<FunctionOpenSignalEnd>().AddListener(OnFunctionOpenSignal);
		_monoData.btnDrop.onClick.AddListener(OnDropDown);
		_monoData.btnMainBtn.onClick.AddListener(OnTaskClickValueChanged0);
		_monoData.btnItem1.onClick.AddListener(OnTaskClickValueChanged1);
		_monoData.btnItem2.onClick.AddListener(OnTaskClickValueChanged2);
		_monoData.btnItem3.onClick.AddListener(OnTaskClickValueChanged3);
		_OnDropDown();
		OnFunctionOpenSignal();
	}

	protected override void OnClose()
	{
		Signals.Get<LanguageSwitchSignal>().RemoveListener(OnLanguageSwitchSignal);
		Signals.Get<FunctionOpenSignalEnd>().RemoveListener(OnFunctionOpenSignal);
		Signals.Get<UpdateTipTasksSignal>().RemoveListener(OnUpdateTipTasks);
		_monoData.btnDrop.onClick.RemoveListener(OnDropDown);
		_monoData.btnMainBtn.onClick.RemoveListener(OnTaskClickValueChanged0);
		_monoData.btnItem1.onClick.RemoveListener(OnTaskClickValueChanged1);
		_monoData.btnItem2.onClick.RemoveListener(OnTaskClickValueChanged2);
		_monoData.btnItem3.onClick.RemoveListener(OnTaskClickValueChanged3);
		StopDropDownTimer();
	}

	private void OnDropDown()
	{
		_OnDropDown(defaultShow: false);
	}

	private void _OnDropDown(bool defaultShow = true)
	{
		if (!defaultShow)
		{
			_isDrop = !_isDrop;
			string eventName = (_isDrop ? "play_ui_toggleonaudiotype_normal" : "play_ui_toggleoffaudiotype_normal");
			AudioManager.Instance.PostVFXEvent(eventName);
		}
		UIUtils.SetActive(_monoData.goTaskShow, _isDrop);
		_monoData.aniTaskTips.Play(_isDrop ? "Ani_TaskTipsItem_In" : "Ani_TaskTipsItem_out");
		StopDropDownTimer();
		if (!_isDrop)
		{
			_dropDownTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnDropDownTimer, 0f, -1, 0.03f);
		}
		if (_taskModel != null)
		{
			OnUpdateTipTasks(_taskModel.GetNeedTipTaskId());
		}
	}

	private void OnDropDownTimer()
	{
		if (_monoData.aniTaskTips.isPlaying)
		{
			return;
		}
		foreach (UIButton btnItem in _btnItemList)
		{
			btnItem.gameObject.SetActive(value: false);
		}
		StopDropDownTimer();
	}

	private void StopDropDownTimer()
	{
		if (_dropDownTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_dropDownTimer);
			_dropDownTimer = 0u;
		}
	}

	private void OnTaskClickValueChanged0()
	{
		OnTaskClickValueChanged(0);
	}

	private void OnTaskClickValueChanged1()
	{
		OnTaskClickValueChanged(1);
	}

	private void OnTaskClickValueChanged2()
	{
		OnTaskClickValueChanged(2);
	}

	private void OnTaskClickValueChanged3()
	{
		OnTaskClickValueChanged(3);
	}

	private void OnTaskClickValueChanged(int index)
	{
		if (_taskModel != null)
		{
			List<int> needTipTaskId = _taskModel.GetNeedTipTaskId();
			if (needTipTaskId.Count > index)
			{
				NavigateController.Instance.DoTaskBelongFuncNavigate(needTipTaskId.get_Item(index));
			}
		}
	}

	private void OnUpdateTipTasks(List<int> tasks)
	{
		if (!ModelFacade4Lobby.GetModel<ModelTask>().CheckNeedTipTaskAllReceived() && MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(2500) && tasks.Count > 0)
		{
			_monoData.aniTaskTips.gameObject.SetActive(value: true);
			if (tasks == null || tasks.Count == 0)
			{
				return;
			}
			bool flag = false;
			if (_taskModel == null)
			{
				return;
			}
			StringBuilder stringBuilder = _builderPool.Rent();
			if (_taskModel.TryGetTaskTBInfo(tasks.get_Item(0), out var taskUIInfo))
			{
				_monoData.txtTaskDescription.SetTBText((int?)(int)taskUIInfo.content);
				if (_taskModel.TryGetTaskInfo(tasks.get_Item(0), out var taskinfo))
				{
					flag = taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete || flag;
					stringBuilder.Append(UIUtils.GetLanguageText((int)taskUIInfo.content)).Append('(').Append(IntToStringCache.ToStringCached(taskinfo.progress))
						.Append('/')
						.Append(IntToStringCache.ToStringCached((taskUIInfo.targets.Count == 0) ? taskinfo.progress : taskUIInfo.targets.get_Item(0)))
						.Append(')');
					flag = taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete || flag;
					_monoData.txtTaskDescription.SetText(stringBuilder);
					string text = IntToStringCache.ToStringCached(taskinfo.progress) + "/" + ((taskUIInfo.targets.Count == 0) ? taskinfo.progress : taskUIInfo.targets.get_Item(0));
					_monoData.txtTaskNum.SetText(text);
				}
			}
			if (_isDrop)
			{
				for (int i = 0; i < 3; i++)
				{
					int num = i + 1;
					if (num >= tasks.Count)
					{
						continue;
					}
					_btnItemList.get_Item(i).gameObject.SetActive(value: true);
					if (_taskModel.TryGetTaskTBInfo(tasks.get_Item(num), out var taskUIInfo2) && _taskModel.TryGetTaskInfo(tasks.get_Item(num), out var taskinfo2))
					{
						stringBuilder.Clear();
						stringBuilder.Append(UIUtils.GetLanguageText((int)taskUIInfo2.content));
						stringBuilder.Append("(");
						stringBuilder.Append(IntToStringCache.ToStringCached(taskinfo2.progress));
						if (taskinfo2.state == ACTIVITY_TASK_STATE.AtsComplete)
						{
							stringBuilder.Append("/");
							int value = ((taskUIInfo2.targets.Count == 0) ? taskinfo2.progress : taskUIInfo2.targets.get_Item(0));
							stringBuilder.Append(IntToStringCache.ToStringCached(value));
						}
						else
						{
							stringBuilder.Append("<color=#bfbfbf>/");
							int value2 = ((taskUIInfo2.targets.Count == 0) ? taskinfo2.progress : taskUIInfo2.targets.get_Item(0));
							stringBuilder.Append(IntToStringCache.ToStringCached(value2));
							stringBuilder.Append("</color>");
						}
						stringBuilder.Append(")");
						_txtDescriptionList.get_Item(i).SetText(stringBuilder.ToString());
						if (taskinfo2.state == ACTIVITY_TASK_STATE.AtsComplete)
						{
							_imgLeftCompleteList.get_Item(i).gameObject.SetActive(value: true);
						}
						else
						{
							_imgLeftCompleteList.get_Item(i).gameObject.SetActive(value: false);
						}
					}
				}
			}
			_builderPool.Return(stringBuilder);
			UIUtils.SetActive(_monoData.transRedDot.gameObject, flag);
		}
		else
		{
			_monoData.aniTaskTips.gameObject.SetActive(value: false);
		}
	}

	private void OnLanguageSwitchSignal()
	{
		OnUpdateTipTasks(_taskModel.GetNeedTipTaskId());
	}

	private void OnFunctionOpenSignal()
	{
		OnUpdateTipTasks(_taskModel.GetNeedTipTaskId());
	}
}
