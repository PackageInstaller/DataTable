using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_ActivityTaskRogue : UIBase
{
	public UILabel uiLabel_time;

	public DEffect_Toggle dEffect_Toggle;

	public Transform[] toggles_select;

	public Transform[] toggles_unselect;

	[Header("奖励列表")]
	public NewCommonLoopScrollList loopScrollList;

	private List<TaskData> _showListData = new List<TaskData>();

	private List<TaskData> _allListData = new List<TaskData>();

	private CSV_Activity _dataActivity;

	private int _nowIndex;

	private List<int> _redList = new List<int>();

	public override void Init()
	{
		base.Init();
		uiLabel_time.text = "";
		loopScrollList.gameObject.SetActive(value: false);
		loopScrollList.refreshFunc = RefreshRewardItem;
		InitActivityTime();
		refresh_time();
		InitLoopList();
		PlayAnim("UI_ActivityTaskRogue_Loop", 1);
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_ActivityTaskRogue_title", PrefabName);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		refresh_time();
	}

	private void InitActivityTime()
	{
		_dataActivity = null;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Activity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && dataList.get_Item(i).subType == 3 && MonoSingleton<UIControllerMgr>.Valid() && MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>() != null && MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivityOpen(dataList.get_Item(i).ID))
			{
				CSV_Activity cSV_Activity = ClientCsvCacheSystem.Get_activity(dataList.get_Item(i).ID);
				if (cSV_Activity != null)
				{
					_dataActivity = cSV_Activity;
					break;
				}
			}
		}
	}

	private void refresh_time()
	{
		if (_dataActivity != null)
		{
			long.TryParse(_dataActivity.end_date, out var result);
			result /= 1000;
			if (result == 0L)
			{
				uiLabel_time.text = GLMisc.StringText("UI_Activity_Infinite");
			}
			else
			{
				uiLabel_time.text = GLMisc.StringText("Prefab_AutoExportText80") + GLMisc.ParseTimeStrDH(Misc.Timestamp2DateTime(result));
			}
		}
	}

	private void InitLoopList()
	{
		dEffect_Toggle.SwitchTo(0, null, noSlideAnim: true);
		_nowIndex = 1;
	}

	public void CallBack_OpenAnimEnd()
	{
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityTask, () =>
		{
			_allListData = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.Rogue);
			UpdateRed();
			RefreshLoopList();
		});
	}

	private void RefreshLoopList()
	{
		_showListData.Clear();
		for (int i = 0; i < _allListData.Count; i++)
		{
			string[] array = _allListData.get_Item(i).goal.Split(';');
			if (array.Length > 2 && array[1].ToInt() == _nowIndex)
			{
				_showListData.Add(_allListData.get_Item(i));
			}
		}
		_showListData.Sort((TaskData a, TaskData b) =>
		{
			int num = ((a.Status == 10) ? (-10) : a.Status);
			int num2 = ((b.Status == 10) ? (-10) : b.Status);
			return num - num2;
		});
		loopScrollList.RefreshList(_showListData.Count);
	}

	public void RefreshRewardItem(int dataIndex, Transform trans)
	{
		if (_showListData.Count > 0 && !loopScrollList.gameObject.activeSelf)
		{
			loopScrollList.gameObject.SetActive(value: true);
		}
		if (dataIndex >= _showListData.Count)
		{
			return;
		}
		UIComponent_ActivityTaskRogueDetail component = trans.GetComponent<UIComponent_ActivityTaskRogueDetail>();
		if (component == null)
		{
			return;
		}
		TaskData taskData = _showListData.get_Item(dataIndex);
		if (taskData == null)
		{
			return;
		}
		component.RefreshData(dataIndex, taskData, () =>
		{
			if (dataIndex < _showListData.Count)
			{
				TaskData taskData2 = _showListData.get_Item(dataIndex);
				if (taskData2 != null)
				{
					Singleton<TaskManager>.Get().Proto_task_completeActivityTask(taskData2.TaskId, (ProtoData_Item[] items) =>
					{
						RefreshLoopList();
						UpdateRed();
					});
				}
			}
		});
	}

	public void CallBack_ClickButton1()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			_nowIndex = 1;
			RefreshLoopList();
		});
	}

	public void CallBack_ClickButton2()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			_nowIndex = 2;
			RefreshLoopList();
		});
	}

	public void CallBack_ClickButton3()
	{
		dEffect_Toggle.SwitchTo(2, () =>
		{
			_nowIndex = 3;
			RefreshLoopList();
		});
	}

	public void CallBack_ClickButton4()
	{
		dEffect_Toggle.SwitchTo(3, () =>
		{
			_nowIndex = 4;
			RefreshLoopList();
		});
	}

	public void CB_goto()
	{
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>().OpenMainPanel();
	}

	private void UpdateRed()
	{
		_redList.Clear();
		if (_allListData != null)
		{
			for (int i = 0; i < _allListData.Count; i++)
			{
				if (_allListData.get_Item(i).Status == 10)
				{
					string[] array = _allListData.get_Item(i).goal.Split(';');
					if (array.Length > 2)
					{
						int item = array[1].ToInt();
						_redList.Add(item);
					}
				}
			}
		}
		ShowToggleRed();
	}

	private void ShowToggleRed()
	{
		for (int i = 0; i < 4; i++)
		{
			if (_redList.Contains(i + 1))
			{
				GLMisc.SetRedPoint(toggles_select[i], active: true, 150, 100);
				GLMisc.SetRedPoint(toggles_unselect[i], active: true, 138, 80);
			}
			else
			{
				GLMisc.SetRedPoint(toggles_select[i], active: false);
				GLMisc.SetRedPoint(toggles_unselect[i], active: false);
			}
		}
	}
}
