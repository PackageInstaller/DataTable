using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件开始节点", 0)]
[Category("世界/随机事件")]
[Description("随机事件的阶段控制")]
public class RandomEvtStepStart : WorldEventNode, IWorldRandomEvtBlueprintHandle
{
	[Name("随机事件ID", 0)]
	[ExposeField]
	private int m_RandomEvtID = 1;

	[Name("随机事件步骤数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	private int m_TotalStep;

	private List<FlowOutput> m_StepStartOutputList = new List<FlowOutput>();

	private List<FlowOutput> m_StepEndOutputList = new List<FlowOutput>();

	private RandomEvtEntity m_RandomEvtEntity;

	protected override void RegisterPorts()
	{
		for (int i = 0; i < m_TotalStep; i++)
		{
			m_StepStartOutputList.Add(AddFlowOutput($"开始第{i + 1}步"));
		}
		for (int j = 0; j < m_TotalStep; j++)
		{
			m_StepEndOutputList.Add(AddFlowOutput($"第{j + 1}步完成"));
		}
		string empty = string.Empty;
		if (null != graphAgent)
		{
			empty = graphAgent.name;
			string[] array = empty.Split('-');
			if (array.Length > 1)
			{
				Converter.TryParseInt(array[1], out m_RandomEvtID);
			}
		}
		if (Application.isPlaying)
		{
			RandomEventLog.Print($"KEYP:[{m_RandomEvtID}] [{empty}] RandomEvtStepStart RegisterPorts");
		}
		if (m_RandomEvtID > 0 && null != graphAgent && graphAgent.gameObject.name.Contains("RandomEvt-"))
		{
			AzurWorld.RandomEvtMgr.AddEvtBlueprintHandle(m_RandomEvtID, this);
		}
	}

	protected override void OnStart()
	{
		GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		_ = m_RandomEvtID;
	}

	public void StartStep(int step)
	{
		if (step > 0)
		{
			graphBlackboard.SetVariableValue("eventStep", step);
			m_StepStartOutputList.SafeGetDataSlient(step - 1)?.Call(Flow.New);
		}
	}

	public void StepEnd(int step)
	{
		if (step > 0)
		{
			RandomEventLog.Print($"KEYP:[{m_RandomEvtID}] blueprint StepEnd [{step}]");
			m_StepEndOutputList.SafeGetDataSlient(step - 1)?.Call(Flow.New);
		}
	}
}
