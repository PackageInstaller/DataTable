using System.Collections.Generic;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

[Name("引导触发行军线", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_ShowGuideLine : Flow_Guide_Action_UIBase
{
	[ParadoxNotion.Design.Header("行军线Uid")]
	public int uid;

	[ParadoxNotion.Design.Header("行军线路径点")]
	public List<Vector3> posList;

	[ParadoxNotion.Design.Header("是否关闭行军线(如果你之前开启了个行军线，那需要再来一个对应逻辑去关掉行军线)")]
	public bool isClose;

	public override string name
	{
		get
		{
			if (isClose)
			{
				return $"引导行军路线<color=red>【关闭】</color>！\n Uid:{uid}";
			}
			return $"引导行军路线<color=cyan>【开启】</color>！\n Uid:{uid}";
		}
	}

	public override void Invoke()
	{
		if (!isClose)
		{
			GuideLine.Spawn(posList.ToArray(), (uint)uid);
		}
		else
		{
			GuideLine.DeSpawn((uint)uid);
		}
	}
}
