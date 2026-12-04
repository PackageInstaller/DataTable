using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查前置阵营是否符合", 0)]
[Category("服务端/关卡trigger/玩家")]
public class Flow_Condition_CheckParamTeamId : Flow_Condition_Base
{
	[Header("检查的阵营")]
	public ETeam TeamId;

	[Header("检查的阵营EntityID")]
	public BBParameter<uint> CheckEntityId;
}
