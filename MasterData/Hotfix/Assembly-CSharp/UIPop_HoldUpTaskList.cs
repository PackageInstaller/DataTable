using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

public class UIPop_HoldUpTaskList : UIBase
{
	public Transform trans_taskItem;

	public UIGrid grid_taskList;

	public UILabel label_refreshTime;

	public override void Init()
	{
		base.Init();
		UpdateRefreshTime();
		List<ProtoData_HoldUp_task> holdUpTaskList = Singleton<HoldUpManager>.Get().HoldUpTaskList;
		RefreshTaskList(holdUpTaskList);
	}

	public override void Term()
	{
		base.Term();
	}

	private void RefreshTaskList(List<ProtoData_HoldUp_task> taskList)
	{
		GLMisc.HideAllChild(grid_taskList.transform);
		if (taskList == null)
		{
			return;
		}
		for (int i = 0; i < taskList.Count; i++)
		{
			UINode_holdUpTask component = GLMisc.GetChildWithClone(grid_taskList.transform, i.ToString(), trans_taskItem).GetComponent<UINode_holdUpTask>();
			if (!(component == null))
			{
				component.RefreshData(taskList.get_Item(i));
			}
		}
	}

	private void UpdateRefreshTime()
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		TimeSpan timeSpan = TimeSpan.FromDays(1.0);
		TimeSpan endTime = timeSpan - serverTime_dt.TimeOfDay;
		ClearOnceDelayFunc();
		GLMisc.SetText(label_refreshTime, endTime.Hours + ":" + endTime.Minutes + ":" + endTime.Seconds);
		float y = (float)endTime.TotalSeconds;
		DelayInvokeOnce(math.max(1f, y), (float pass, float delta) =>
		{
			TimeSpan timeSpan2 = TimeSpan.FromSeconds(pass);
			TimeSpan timeSpan3 = endTime - timeSpan2;
			GLMisc.SetText(label_refreshTime, timeSpan3.Hours + ":" + timeSpan3.Minutes + ":" + timeSpan3.Seconds);
		}, UpdateRefreshTime);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
