using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Entitas.Utils;
using Google.Protobuf;
using ProtoCsmsg;

namespace Model;

public class ModelSideTip : ModelBase
{
	private List<SideTipData> _listSideTipsData = new List<SideTipData>();

	private int _mailCount = -1;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_FriendViewListNew), On_SC_FriendViewListNew);
		BindServerMessage(typeof(SC_New_Mail_Notify), On_SC_New_Mail_Notify);
		Signals.Get<SideTipTaskSignal>().AddListener(OnSideTipTaskSignal);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_FriendViewListNew), On_SC_FriendViewListNew);
		UnbindServerMessage(typeof(SC_New_Mail_Notify), On_SC_New_Mail_Notify);
		Signals.Get<SideTipTaskSignal>().RemoveListener(OnSideTipTaskSignal);
	}

	protected override void OnReset()
	{
		_listSideTipsData.Clear();
		_mailCount = -1;
	}

	public void PushAllSideTips()
	{
		if (_listSideTipsData.Count <= 0)
		{
			return;
		}
		foreach (SideTipData listSideTipsDatum in _listSideTipsData)
		{
			OpenSideTip(listSideTipsDatum, isForce: true);
		}
		_listSideTipsData.Clear();
	}

	public void PushSideTips(SideTipType type)
	{
		if (_listSideTipsData.Count <= 0)
		{
			return;
		}
		List<SideTipData> list = _listSideTipsData.Where((SideTipData item) => item.Type == (int)type || type == SideTipType.All).ToList();
		foreach (SideTipData item in list)
		{
			OpenSideTip(item, isForce: true);
		}
		_listSideTipsData = _listSideTipsData.Except(list).ToList();
	}

	private void On_SC_FriendViewListNew(IMessage obj)
	{
		if (!(obj is SC_FriendViewListNew sC_FriendViewListNew))
		{
			return;
		}
		foreach (int item in sC_FriendViewListNew.ViewType)
		{
			if (item == 3)
			{
				OpenSideTip(SideTipData.NewFriend);
				break;
			}
		}
	}

	private void On_SC_New_Mail_Notify(IMessage iMsg)
	{
		SC_New_Mail_Notify sC_New_Mail_Notify = (SC_New_Mail_Notify)iMsg;
		if (_mailCount < 0)
		{
			_mailCount = 0;
			{
				foreach (KeyValuePair<int, int> datum in sC_New_Mail_Notify.Data)
				{
					_mailCount += datum.Value;
				}
				return;
			}
		}
		int num = 0;
		foreach (KeyValuePair<int, int> datum2 in sC_New_Mail_Notify.Data)
		{
			num += datum2.Value;
		}
		if (num > _mailCount)
		{
			OpenSideTip(SideTipData.NewMail);
		}
		_mailCount = num;
	}

	private void OnSideTipTaskSignal(int id)
	{
		ModelFacade4All.GetModel<ModelMission>().GetActivityTaskMissionData(id);
		SideTipData data = (SideTipData)SideTipData.UpdateTask.PublicMemberClone();
		data.iParam1 = id;
		OpenSideTip(data);
	}

	private void OpenSideTip(SideTipData data, bool isForce = false)
	{
		if (isForce || MonoSingleton<UIViewManager>.Instance.IsUIScreenShow("LobbyMainWindowController"))
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SideTipsPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("SideTipsPanelController");
			}
			Signals.Get<SideTipSignal>().Dispatch(data);
		}
		else
		{
			_listSideTipsData.Add(data);
		}
	}
}
