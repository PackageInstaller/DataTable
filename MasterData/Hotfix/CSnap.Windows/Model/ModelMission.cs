using System.Collections.Generic;
using CSnap.Client;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public class ModelMission : ModelBase
{
	private Dictionary<int, MissionData> _dcActivityTaskMission;

	private Dictionary<int, MissionData> _dcFunctionOpenMission;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyAllMission), On_SC_NotifyAllMission);
		BindServerMessage(typeof(SC_NotifyMissions), On_SC_NotifyMissions);
		_dcActivityTaskMission = new Dictionary<int, MissionData>();
		_dcFunctionOpenMission = new Dictionary<int, MissionData>();
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_NotifyAllMission), On_SC_NotifyAllMission);
		UnbindServerMessage(typeof(SC_NotifyMissions), On_SC_NotifyMissions);
		ClearMissionData();
	}

	protected override void OnReset()
	{
		ClearMissionData();
	}

	private void ClearMissionData()
	{
		_dcActivityTaskMission.Clear();
		_dcFunctionOpenMission.Clear();
	}

	private void UpdateActivityTaskMission(MissionClient missionClient)
	{
		MissionData value = new MissionData(missionClient.CfgId, missionClient.SystemType, (int)missionClient.Status);
		foreach (ConditionClient condition in missionClient.Conditions)
		{
			MissionConditionData item = new MissionConditionData(condition.ConditionId, condition.IsCompleted, (int)condition.Value);
			value.lstCondition.Add(item);
		}
		if (_dcActivityTaskMission.ContainsKey(value.id))
		{
			int activityTaskValue = GetActivityTaskValue(value.id);
			int num = ((value.lstCondition.Count > 0) ? value.lstCondition.get_Item(0).value : 0);
			if (activityTaskValue < num)
			{
				Signals.Get<SideTipTaskSignal>().Dispatch(value.id);
			}
			_dcActivityTaskMission.set_Item(value.id, value);
		}
		else
		{
			_dcActivityTaskMission.Add(value.id, value);
		}
		Signals.Get<UpdatTaskSignal>().Dispatch(value.id);
	}

	private void UpdateFunctionOpenMission(MissionClient missionClient)
	{
		MissionData value = new MissionData(missionClient.CfgId, missionClient.SystemType, (int)missionClient.Status);
		foreach (ConditionClient condition in missionClient.Conditions)
		{
			MissionConditionData item = new MissionConditionData(condition.ConditionId, condition.IsCompleted, (int)condition.Value);
			value.lstCondition.Add(item);
		}
		if (_dcFunctionOpenMission.ContainsKey(value.id))
		{
			_dcFunctionOpenMission.set_Item(value.id, value);
		}
		else
		{
			_dcFunctionOpenMission.Add(value.id, value);
		}
	}

	private void UpdateBPMission(MissionClient missionClient)
	{
		MissionData value = new MissionData(missionClient.CfgId, missionClient.SystemType, (int)missionClient.Status);
		foreach (ConditionClient condition in missionClient.Conditions)
		{
			MissionConditionData item = new MissionConditionData(condition.ConditionId, condition.IsCompleted, (int)condition.Value);
			value.lstCondition.Add(item);
		}
		if (_dcActivityTaskMission.ContainsKey(value.id))
		{
			_dcActivityTaskMission.set_Item(value.id, value);
		}
		else
		{
			_dcActivityTaskMission.Add(value.id, value);
		}
		Signals.Get<BPMissionChange>().Dispatch(value.id);
	}

	public int GetActivityTaskValue(int taskId)
	{
		if (_dcActivityTaskMission.TryGetValue(taskId, out var value) && value.lstCondition.Count > 0)
		{
			return value.lstCondition.get_Item(0).value;
		}
		return 0;
	}

	public List<int> GetActivityTaskValueList(int taskId)
	{
		List<int> list = new List<int>();
		if (_dcActivityTaskMission.TryGetValue(taskId, out var value))
		{
			for (int i = 0; i < value.lstCondition.Count; i++)
			{
				list.Add(value.lstCondition.get_Item(i).value);
			}
		}
		return list;
	}

	public MissionData GetActivityTaskMissionData(int taskId)
	{
		if (_dcActivityTaskMission.TryGetValue(taskId, out var value))
		{
			return value;
		}
		return default;
	}

	public MISSION_STATE GetBPStatus(int bpId)
	{
		if (_dcActivityTaskMission.TryGetValue(bpId, out var value) && value.lstCondition.Count > 0)
		{
			return value.state;
		}
		return (MISSION_STATE)0;
	}

	private void On_SC_NotifyAllMission(IMessage message)
	{
		ClearMissionData();
		foreach (MissionClient mission in ((SC_NotifyAllMission)message).Missions)
		{
			switch (mission.SystemType)
			{
			case 13:
				UpdateActivityTaskMission(mission);
				break;
			case 14:
				UpdateFunctionOpenMission(mission);
				break;
			case 15:
				UpdateBPMission(mission);
				break;
			}
		}
	}

	private void On_SC_NotifyMissions(IMessage message)
	{
		foreach (MissionClient mission in ((SC_NotifyMissions)message).Missions)
		{
			switch (mission.SystemType)
			{
			case 13:
				UpdateActivityTaskMission(mission);
				break;
			case 14:
				UpdateFunctionOpenMission(mission);
				break;
			case 15:
				UpdateBPMission(mission);
				break;
			}
		}
	}
}
