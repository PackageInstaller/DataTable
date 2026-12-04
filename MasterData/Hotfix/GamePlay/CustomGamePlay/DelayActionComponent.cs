using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class DelayActionComponent : BaseComponent
{
	public Dictionary<uint, List<DelayAction>> delayActionList = new Dictionary<uint, List<DelayAction>>();

	public Dictionary<uint, List<RealExcuteInfor>> realExcuteList = new Dictionary<uint, List<RealExcuteInfor>>();

	public void AddDelayActionList(uint targetCommandFrame, DelayAction delayAction)
	{
		if (!delayActionList.ContainsKey(targetCommandFrame))
		{
			delayActionList.Add(targetCommandFrame, new List<DelayAction>());
		}
		delayActionList[targetCommandFrame].Add(delayAction);
	}

	public void RemoveDelayActionList(uint targetCommandFrame, DelayAction delayAction)
	{
		if (!delayActionList.ContainsKey(targetCommandFrame) && delayActionList[targetCommandFrame] != null)
		{
			delayActionList[targetCommandFrame].Remove(delayAction);
		}
	}

	public void AddRealExcuteList(uint targetCommandFrame, RealExcuteInfor realExcute)
	{
		if (!realExcuteList.ContainsKey(targetCommandFrame))
		{
			realExcuteList.Add(targetCommandFrame, new List<RealExcuteInfor>());
		}
		realExcuteList[targetCommandFrame].Add(realExcute);
	}

	public void RemoveRealExcuteList(uint targetCommandFrame, RealExcuteInfor realExcute)
	{
		if (!realExcuteList.ContainsKey(targetCommandFrame) && realExcuteList[targetCommandFrame] != null)
		{
			realExcuteList[targetCommandFrame].Remove(realExcute);
		}
	}

	public override void OnReset()
	{
		delayActionList = null;
		realExcuteList = null;
	}
}
