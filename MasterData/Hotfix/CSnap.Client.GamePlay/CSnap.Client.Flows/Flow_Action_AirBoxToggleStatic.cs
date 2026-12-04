using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("静态空气墙开关", 0)]
[Category("服务端/关卡/关卡Action/空气墙")]
public class Flow_Action_AirBoxToggleStatic : Flow_Action_Base
{
	[Header("触发操作")]
	public FlowEnum_CommonOpenClose ToggleType = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == ToggleType)
			{
				return "开启静态空气墙";
			}
			return "关闭静态空气墙";
		}
	}
}
