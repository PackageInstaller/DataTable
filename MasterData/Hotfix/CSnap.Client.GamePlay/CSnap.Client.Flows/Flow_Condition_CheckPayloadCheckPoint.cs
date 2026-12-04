using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("监听推车检查点", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckPayloadCheckPoint : Flow_Condition_Base
{
	[Header("队伍ID")]
	public int TeamGroupId = 1;

	[Header("监听激活或关闭")]
	public FlowEnum_CommonOpenClose OpenClose = FlowEnum_CommonOpenClose.Open;

	public override string name
	{
		get
		{
			if (FlowEnum_CommonOpenClose.Open == OpenClose)
			{
				return $"监听队伍【{TeamGroupId}】检查点被激活";
			}
			return $"监听队伍【{TeamGroupId}】检查点被关闭";
		}
	}
}
