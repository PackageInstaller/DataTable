using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class TimelineHandleComponent : BaseComponent
{
	public List<LogicTimeLineBase> AllLogicTimeLine = new List<LogicTimeLineBase>();

	public void Add(LogicTimeLineBase actionBase)
	{
		if (!AllLogicTimeLine.Contains(actionBase))
		{
			AllLogicTimeLine.Add(actionBase);
		}
	}

	public void Remove(LogicTimeLineBase actionBase)
	{
		if (AllLogicTimeLine.Contains(actionBase))
		{
			AllLogicTimeLine.Remove(actionBase);
		}
	}

	public override void OnReset()
	{
		AllLogicTimeLine.Clear();
	}
}
