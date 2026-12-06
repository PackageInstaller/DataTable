using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_ActivityTaskTower : UIBase
{
	public UILabel uiLabel_time;

	public UILabel uiLabel_floor;

	[Header("\ufffd\ufffd\ufffd\ufffd\ufffdб\ufffd")]
	public NewCommonLoopScrollList loopScrollList;

	private CommonActivityData _activityData;

	private List<TaskData> _listData = new List<TaskData>();

	public override void Init()
	{
		base.Init();
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		_activityData = controller.GetActivatedData(EnumActivitySubType.Tower);
		if (_activityData == null)
		{
			CB_BottomBack();
			return;
		}
		loopScrollList.refreshFunc = RefreshRewardItem;
		PushUI();
	}

	public void RefreshRewardItem(int dataIndex, Transform trans)
	{
		if (_listData.Count > 0 && !loopScrollList.gameObject.activeSelf)
		{
			loopScrollList.gameObject.SetActive(value: true);
		}
		if (dataIndex >= _listData.Count)
		{
			return;
		}
		UIComponent_ActivityTaskTowerDetail component = trans.GetComponent<UIComponent_ActivityTaskTowerDetail>();
		if (component == null)
		{
			return;
		}
		TaskData taskData = _listData.get_Item(dataIndex);
		if (taskData == null)
		{
			return;
		}
		component.RefreshData(dataIndex, taskData, () =>
		{
			if (dataIndex < _listData.Count)
			{
				TaskData taskData2 = _listData.get_Item(dataIndex);
				if (taskData2 != null)
				{
					Singleton<TaskManager>.Get().Proto_task_completeActivityTask(taskData2.TaskId, (ProtoData_Item[] items) =>
					{
						PushUI();
					});
				}
			}
		});
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_ActivityTaskTower_title", PrefabName);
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

	protected override void UIUpdate()
	{
		base.UIUpdate();
		refresh_time();
	}

	public void PushUI()
	{
		refresh_time();
		refresh_floor();
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.ActivityTask, () =>
		{
			_listData = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.Tower);
			loopScrollList.RefreshList(_listData.Count);
		});
	}

	public void CB_goto()
	{
		HelperGotoUI.Go(7 + ";" + 3);
	}

	private void refresh_time()
	{
		if (_activityData != null)
		{
			long.TryParse(_activityData.csvData.end_date, out var result);
			result /= 1000;
			if (result == 0L)
			{
				GLMisc.SetText(uiLabel_time, GLMisc.StringText("UI_Activity_Infinite"));
			}
			else
			{
				GLMisc.SetText(uiLabel_time, Localization.Format("UI_PassportText9", GLMisc.ParseTimeStrDH(Misc.Timestamp2DateTime(result))));
			}
		}
	}

	private void refresh_floor()
	{
		int num = 0;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TowerFloor> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null && Singleton<DungeonDataManager>.Get().IsDungeonPassed(dataList.get_Item(i).ID))
			{
				num++;
			}
		}
		GLMisc.SetText(uiLabel_floor, num.ToString());
	}
}
