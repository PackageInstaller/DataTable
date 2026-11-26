using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Color("87CEEB")]
[Name("修改交互状态", 0)]
[Category("世界/玩法流程")]
[Description("修改指定玩法子对象的交互状态")]
public class ChangeInteractStateNode : BaseChangeStateNode
{
	[SerializeField]
	protected int m_InteractID;

	[SerializeField]
	protected string m_InteractOverrideParams;

	[SerializeField]
	protected int m_StoryID;

	[SerializeField]
	protected List<TalkInteractOptionInfo> m_TalkInteractOptionInfos = new List<TalkInteractOptionInfo>();

	[SerializeField]
	protected ECommonUnitStateType m_StateType;

	[SerializeField]
	protected bool m_PlayAnimation;

	[SerializeField]
	protected int m_GoodsId;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	private List<FlowOutput> m_FlowInteractOutputList = new List<FlowOutput>();

	private Flow m_Flow;

	public InteractStateComponent InteractStateComponent => SubObject?.GetComponent<InteractStateComponent>();

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
		if (m_TalkInteractOptionInfos == null)
		{
			return;
		}
		m_FlowInteractOutputList.Clear();
		foreach (TalkInteractOptionInfo talkInteractOptionInfo in m_TalkInteractOptionInfos)
		{
			m_FlowInteractOutputList.Add(AddFlowOutput(talkInteractOptionInfo.text));
		}
	}

	private void OnFlowInput(Flow flow)
	{
		m_Flow = flow;
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(m_InteractID);
		if (data.interactAction == 1)
		{
			InteractStateComponent.AddTalkInteract(m_InteractID, m_StoryID.ToString(), m_TalkInteractOptionInfos, OnSelectOptional);
		}
		else if (data.interactAction == 77)
		{
			InteractStateComponent.AddChangeStateInteract(m_InteractID, $"{(int)m_StateType},{(m_PlayAnimation ? 1 : 0)},{m_GoodsId}");
		}
		else if (data.interactAction == 100)
		{
			InteractStateComponent.AddBlueprintStepInteract(m_InteractID, OnBlueprintStepEnd);
		}
		m_FlowOutput.Call(flow);
	}

	private void OnSelectOptional(int interactTag)
	{
		for (int i = 0; i < m_TalkInteractOptionInfos.Count; i++)
		{
			if (m_TalkInteractOptionInfos.get_Item(i).tag == interactTag)
			{
				m_FlowInteractOutputList.get_Item(i).Call(default);
			}
		}
		m_FlowComplete.Call(default);
	}

	private void OnChangeStateEnd()
	{
		m_FlowComplete.Call(m_Flow);
	}

	private void OnBlueprintStepEnd()
	{
		m_FlowComplete.Call(m_Flow);
	}
}
