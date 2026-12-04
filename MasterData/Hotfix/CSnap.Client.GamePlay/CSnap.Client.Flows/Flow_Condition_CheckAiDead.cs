using System.Collections.Generic;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查怪物死亡", 0)]
[Category("服务端/关卡trigger/怪物")]
public class Flow_Condition_CheckAiDead : Flow_Condition_Base
{
	[Header("检查条件列表")]
	public List<Flow_CheckAiData> CheckList;

	[Header("击杀者EntityID")]
	public BBParameter<int> KillEntityId;

	public override string name => "检查怪物死亡 EventName : " + CheckEventName;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
