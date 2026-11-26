using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件步骤完成", 0)]
[Category("世界/随机事件")]
[Description("随机事件的步骤完成")]
public class RandomEvtComplete : WorldEventNode
{
	[Name("默认向前推进一步", 0)]
	public bool addStep = true;

	private ValueInput<int> m_evtStep;

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", OnFlowInput);
		m_evtStep = AddValueInput<int>("随机事件步骤");
	}

	private void OnFlowInput(Flow f)
	{
		status = Status.Running;
		Variable variable = graphBlackboard.GetVariable("eventId");
		if (variable != null)
		{
			int num = m_evtStep.value;
			if (addStep)
			{
				num++;
			}
			CSWorldEventStep cSWorldEventStep = ProtoFactory.Get<CSWorldEventStep>();
			cSWorldEventStep.cfgId = (uint)(int)variable.value;
			cSWorldEventStep.step = (uint)num;
			cSWorldEventStep.eventType = (uint)AzurWorld.RandomEvtMgr.ShouldReport((int)variable.value);
			Vector3 evtPos = AzurWorld.RandomEvtMgr.GetEvtPos((int)variable.value);
			cSWorldEventStep.pos = ProtoFactory.Get<Position3f>();
			cSWorldEventStep.pos.x = evtPos.x;
			cSWorldEventStep.pos.y = evtPos.y;
			cSWorldEventStep.pos.z = evtPos.z;
			RandomEventLog.Print($"KEYP:evtId [{variable.value}] step [{num - 1}] [{cSWorldEventStep.eventType}] [{evtPos.x}] [{evtPos.y}] [{evtPos.z}] try to complete!");
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldEventStep, cSWorldEventStep, null, isMask: false);
			status = Status.Success;
		}
	}
}
