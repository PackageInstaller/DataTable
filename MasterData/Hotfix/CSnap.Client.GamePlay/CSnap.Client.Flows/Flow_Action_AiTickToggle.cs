using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("AI操作开关", 0)]
[Category("关卡Action/怪物")]
public class Flow_Action_AiTickToggle : Flow_Action_Base
{
	[Header("触发操作")]
	public FlowEnum_CommonOpenClose ToggleType = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == ToggleType)
			{
				return "开启AI";
			}
			return "关闭AI";
		}
	}
}
