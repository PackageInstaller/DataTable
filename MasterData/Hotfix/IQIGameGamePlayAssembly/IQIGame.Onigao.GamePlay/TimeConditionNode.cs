using System;

namespace IQIGame.Onigao.GamePlay;

public class TimeConditionNode : BehaviorTreeNode
{
	private int _startHour;

	private int _endHour;

	private DateTime _startTime;

	private DateTime _endTime;

	private bool _useTimeRange;

	public TimeConditionNode(int startHour, int endHour)
	{
		_startHour = startHour;
		_endHour = endHour;
		_useTimeRange = true;
		nodeName = "TimeCondition";
	}

	public TimeConditionNode(DateTime startTime, DateTime endTime)
	{
		_startTime = startTime;
		_endTime = endTime;
		_useTimeRange = false;
		nodeName = "TimeCondition";
	}

	public override void Init(BehaviorTreeBlackboard blackboard)
	{
		base.Init(blackboard);
	}

	public override NodeState Execute()
	{
		DateTime now = DateTime.Now;
		if (_useTimeRange)
		{
			DateTime dateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
			DateTime dateTime2 = new DateTime(now.Year, now.Month, now.Day, _startHour, 0, 0);
			DateTime dateTime3 = new DateTime(now.Year, now.Month, now.Day, _endHour, 0, 0);
			if (dateTime2 <= dateTime && dateTime <= dateTime3)
			{
				return NodeState.Success;
			}
			return NodeState.Failure;
		}
		if (_startTime <= now && now <= _endTime)
		{
			return NodeState.Success;
		}
		return NodeState.Failure;
	}
}
