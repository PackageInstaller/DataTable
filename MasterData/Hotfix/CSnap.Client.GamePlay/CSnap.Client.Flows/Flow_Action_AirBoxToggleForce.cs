using System.Collections.Generic;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("服务器强制拉起空气墙", 0)]
[Category("关卡Action/空气墙")]
public class Flow_Action_AirBoxToggleForce : Flow_Action_Base
{
	[Header("空气墙组ID")]
	public BBParameter<List<int>> groupIDs = new BBParameter<List<int>>();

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
			return $"服务器强制拉起空气墙组,数量:{value.Count}";
		}
	}
}
