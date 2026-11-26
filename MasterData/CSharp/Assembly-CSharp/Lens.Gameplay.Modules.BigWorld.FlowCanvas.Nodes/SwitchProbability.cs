using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Flow Controllers/Switchers")]
[Description("Calls one output based on it's probability to be selected, in comparison to all other outputs. The probability of each output is respectively set by the same name float input.\nFor example, if all input values are the same (eg '1'), then all outputs have the same chance to be called.")]
[ContextDefinedInputs(new Type[]
{
	typeof(Flow),
	typeof(float)
})]
public class SwitchProbability : FlowControlNode
{
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(2)]
	[DelayedField]
	private int _portCount = 2;

	private List<ValueInput<float>> probabilityValues;

	private List<FlowOutput> probabilityOuts;

	private float[] cacheValues;

	private int current;

	protected override void RegisterPorts()
	{
		probabilityValues = new List<ValueInput<float>>();
		probabilityOuts = new List<FlowOutput>();
		cacheValues = new float[_portCount];
		for (int i = 0; i < _portCount; i++)
		{
			probabilityValues.Add(AddValueInput<float>(StringUtils.GetAlphabetLetter(i), i.ToString()).SetDefaultAndSerializedValue(1f));
			probabilityOuts.Add(AddFlowOutput(StringUtils.GetAlphabetLetter(i), i.ToString()));
		}
		AddValueOutput("Current", () => current);
		AddFlowInput("In", Enter);
	}

	private void Enter(Flow f)
	{
		float num = 0f;
		for (int i = 0; i < _portCount; i++)
		{
			cacheValues[i] = probabilityValues.get_Item(i).value;
			num += cacheValues[i];
		}
		float num2 = UnityEngine.Random.Range(0f, num);
		for (int j = 0; j < _portCount; j++)
		{
			if (num2 > cacheValues[j])
			{
				num2 -= cacheValues[j];
				continue;
			}
			current = j;
			probabilityOuts.get_Item(j).Call(f);
			break;
		}
	}
}
