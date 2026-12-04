using System.Collections.Generic;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("添加全局被动", 0)]
[Category("服务端/关卡/关卡Action")]
public class Flow_Action_AddGlobalPassive : Flow_Action_Base
{
	public List<int> PassiveList = new List<int>();

	public Flow_AddGlobalPassiveTeamEnum AddTeam = Flow_AddGlobalPassiveTeamEnum.Monster;

	public int SpecificTeamId = -1;

	public override string name => "添加全局被动";
}
