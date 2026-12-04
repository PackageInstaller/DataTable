using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("服务端触发客户端引导", 0)]
[Category("服务端/关卡")]
public class Flow_Action_ActiveGuide : Flow_Action_Base
{
	[Header("阵营id")]
	public ETeam teamGroupId;

	[Header("引导组id")]
	public int guideGroupId;

	[Header("引导步骤id")]
	public int guideStepId;

	[Header("发送玩家id，如果配置了，会忽略跟阵营相关的逻辑")]
	public BBParameter<int> Param;

	public override string name => $"触发客户端引导 引导组id：{guideGroupId} 引导步骤id:{guideStepId} 阵营id：{teamGroupId}";
}
