using System.Collections.Generic;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("动态空气墙开关", 0)]
[Category("服务端/关卡/关卡Action/空气墙")]
public class Flow_Action_AirBoxToggleDynamic : Flow_Action_Base
{
	[Header("空气墙组ID")]
	public BBParameter<List<int>> groupIDs = new BBParameter<List<int>>();

	[Header("触发操作")]
	public FlowEnum_CommonOpenClose ToggleType = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			List<int> value = groupIDs.GetValue();
			if (value == null)
			{
				return "请配置对应groupIDs List";
			}
			if (value.Count == 0)
			{
				return "请配置对应groupIDs List 内容";
			}
			if (FlowEnum_CommonOpenClose.Open == ToggleType)
			{
				return $"开启动态空气墙组,数量:{value.Count}";
			}
			return $"关闭动态空气墙组,数量:{value.Count}";
		}
	}
}
