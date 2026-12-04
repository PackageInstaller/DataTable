using System.Collections.Generic;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查怪物出生", 0)]
[Category("服务端/关卡trigger/怪物")]
public class Flow_Condition_CheckAiBorn : Flow_Condition_Base
{
	[Header("检查条件列表")]
	public List<Flow_CheckAiData> CheckList;

	public override string name => "检查怪物出生 EventName : " + CheckEventName;
}
