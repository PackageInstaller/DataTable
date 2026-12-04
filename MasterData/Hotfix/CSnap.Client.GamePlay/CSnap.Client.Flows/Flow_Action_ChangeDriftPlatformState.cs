using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("移动平台开关", 0)]
[Category("服务端/关卡/关卡Action/交互物")]
public class Flow_Action_ChangeDriftPlatformState : Flow_Action_Base
{
	[Header("DriftPlatformInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("目标状态")]
	public FlowEnum_CommonOpenClose ToggleType = FlowEnum_CommonOpenClose.Open;

	[Header("是否指定路点")]
	[HideIfCondition("CheckFunc_IsOpen")]
	public bool SpecifyRoadPoint;

	[Header("起始路点编号")]
	[ShowIfCondition("CheckFunc")]
	public BBParameter<int> StartRoadPoint;

	[Header("目标路点编号")]
	[ShowIfCondition("CheckFunc")]
	public BBParameter<int> TargetRoadPoint;

	[Header("需要依次经过中间路点")]
	[ShowIfCondition("CheckFunc")]
	public bool SequenceMove = true;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == ToggleType)
			{
				return $"开启移动平台:{TargetEventName} id{InstanceId}";
			}
			return $"关闭移动平台:{TargetEventName} id{InstanceId}";
		}
	}

	private bool CheckFunc_IsOpen()
	{
		return FlowEnum_CommonOpenClose.Open != ToggleType;
	}

	private bool CheckFunc()
	{
		if (SpecifyRoadPoint)
		{
			return FlowEnum_CommonOpenClose.Open == ToggleType;
		}
		return false;
	}
}
