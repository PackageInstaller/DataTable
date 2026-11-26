using System;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改玩法子对象AI黑板值", 0)]
[Color("87ebc1")]
[Category("世界/玩法流程")]
[Description("修改玩法子对象AI黑板值")]
[Obsolete("请使用 OverridePlayableObjBevTreeParamNode，通过tag或玩法子对象id覆写行为树参数。")]
public class ChangeAIBlackboardNode : BaseChangeStateNode
{
	[SerializeField]
	protected string m_ParamName;

	[SerializeField]
	protected int m_ParamValue;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	public PlayableObjectGraphComponent playableObjectGraphComponent => SubObject?.GetComponent<PlayableObjectGraphComponent>();

	public AzurUnitGraphComponent graphComponent
	{
		get
		{
			if (PlayableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit })
			{
				return sealedUnit?.GetComponent<AzurUnitGraphComponent>();
			}
			return null;
		}
	}

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		if (Playable.useNewPlayableFramework)
		{
			graphComponent?.SetAIIntParam(m_ParamName, m_ParamValue);
		}
		playableObjectGraphComponent?.SetAIIntParam(m_ParamName, m_ParamValue);
		flow.Call(m_FlowOutput);
	}
}
