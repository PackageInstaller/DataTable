using System;
using System.Collections.Generic;
using BProto.V;
using BProto.V.Task;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class MessageManager : IDisposable
{
	private bool _firstLogin;

	private Dictionary<NotificationType, long> _dictNotificationRecord = new Dictionary<NotificationType, long>();

	private MessageManager()
	{
		Singleton<GameOnlineManager>.Get().SubscribeMsg<TaskInfoList>(Cmd.GateScTaskCondUpdate, Network_TaskInfoList);
		Singleton<GameOnlineManager>.Get().SubscribeMsg<SC_KICK>(Cmd.GateScKick, Network_SC_KICK);
		Singleton<GameOnlineManager>.Get().SubscribeMsg<SC_Notification>(Cmd.GateScNotification, Network_SC_Notification);
	}

	public void Dispose()
	{
		Singleton<GameOnlineManager>.Get().UnsubscribeMsg<TaskInfoList>(Cmd.GateScTaskCondUpdate, Network_TaskInfoList);
		Singleton<GameOnlineManager>.Get().UnsubscribeMsg<SC_KICK>(Cmd.GateScKick, Network_SC_KICK);
		Singleton<GameOnlineManager>.Get().UnsubscribeMsg<SC_Notification>(Cmd.GateScNotification, Network_SC_Notification);
	}

	public void Init()
	{
		if (!_firstLogin)
		{
			_firstLogin = true;
		}
	}

	private void Network_TaskInfoList(TaskInfoList msgBody)
	{
		if (msgBody == null || msgBody.List == null)
		{
			return;
		}
		for (int i = 0; i < msgBody.List.Count; i++)
		{
			TaskInfo taskInfo = msgBody.List.get_Item(i);
			if (taskInfo != null && Singleton<DataHub>.Get().GetData<GameData_Task>((int)taskInfo.TaskId) != null)
			{
				Singleton<TaskProgressManager>.Get().UpdateTaskProgress((int)taskInfo.TaskId, taskInfo.Status, taskInfo.CondList);
			}
		}
		string text = "任务进度更新 ";
		for (int j = 0; j < msgBody.List.Count; j++)
		{
			TaskInfo taskInfo2 = msgBody.List.get_Item(j);
			if (taskInfo2 == null)
			{
				continue;
			}
			GameData_Task data = Singleton<DataHub>.Get().GetData<GameData_Task>((int)taskInfo2.TaskId);
			if (data == null)
			{
				text = text + "TaskId Error: " + taskInfo2.TaskId;
			}
			else
			{
				string text2 = Localization.Get("CS_AutoExportText55");
				if (taskInfo2.Status == 10)
				{
					text2 = Localization.Get("CS_AutoExportText56");
				}
				if (taskInfo2.Status == 30)
				{
					text2 = Localization.Get("CS_AutoExportText57");
				}
				text = text + Localization.Get("CS_AutoExportText58") + data.name + "(" + taskInfo2.TaskId + ")更新 - " + text2 + " - ";
				int num = 0;
				foreach (TaskCond cond in taskInfo2.CondList)
				{
					if (num++ != 0)
					{
						text += " | ";
					}
					text = text + cond.Type + "_" + cond.Mark + "_" + cond.Value;
				}
			}
			text += "\r\n";
		}
		UnityEngine.Debug.LogWarning(text);
	}

	private void Network_SC_KICK(SC_KICK msgBody)
	{
	}

	private void Network_SC_Notification(SC_Notification msgBody)
	{
		if (msgBody == null)
		{
			return;
		}
		bool flag = false;
		if (_dictNotificationRecord != null)
		{
			NotificationType type = (NotificationType)msgBody.Type;
			if (!_dictNotificationRecord.ContainsKey(type))
			{
				_dictNotificationRecord.Add(type, 0L);
			}
			if (_dictNotificationRecord.get_Item(type) < msgBody.Timestamp)
			{
				_dictNotificationRecord.set_Item(type, msgBody.Timestamp);
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		if (msgBody.Type == 1)
		{
			Singleton<MailManager>.Get().Refresh(null);
		}
		else if (msgBody.Type == 100101)
		{
			Singleton<FriendManager>.Get().Proto_Friend_getFriendList(in_fromLogin: false, () =>
			{
				Singleton<RedManager>.Get().UpdateReceiveFriendGiftRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Friend>()?.Invoke();
			});
		}
		else if (msgBody.Type == 100102)
		{
			Singleton<FriendManager>.Get().Proto_Friend_getApplyList(() =>
			{
				Singleton<RedManager>.Get().UpdateApplyFriendRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Friend>()?.Invoke();
			});
		}
	}
}
