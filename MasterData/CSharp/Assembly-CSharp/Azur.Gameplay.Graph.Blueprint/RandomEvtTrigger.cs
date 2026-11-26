using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("策划通过行为树等方式主动触发", 0)]
[Category("世界/随机事件")]
[Description("策划通过行为树等方式主动触发")]
public class RandomEvtTrigger : WorldEventNode
{
	[Name("是否检查cond", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	private bool m_CheckCond;

	protected override void RegisterPorts()
	{
		AddFlowInput("触发", OnFlowInput);
	}

	private void OnFlowInput(Flow f)
	{
		status = Status.Running;
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		TDWorldEvent data = TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetData(blackBoardValue);
		if (!(null == data) && (!m_CheckCond || AzurWorld.ConditionMgr.CheckCond(data.GetCondList())))
		{
			RandomEventLog.Print($"KEYP:[{blackBoardValue}] [{graphAgent}] CSProtoWorldEventTrigger!");
			CSWorldEventTrigger cSWorldEventTrigger = new CSWorldEventTrigger();
			cSWorldEventTrigger.cfgId = (uint)blackBoardValue;
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldEventTrigger, cSWorldEventTrigger, null, isMask: false);
			status = Status.Success;
		}
	}
}
