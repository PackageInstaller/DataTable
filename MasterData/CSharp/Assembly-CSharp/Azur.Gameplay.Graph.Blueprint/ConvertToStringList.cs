using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("组合成String List", 0)]
[Category("世界/通用/工具/集合")]
[Description("输出一个List<string>")]
public class ConvertToStringList : WorldFlowNode
{
	private ValueOutput<List<string>> output;

	[Name("数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(1)]
	private int m_count = 1;

	private List<ValueInput<string>> m_valueInputList = new List<ValueInput<string>>();

	protected override void RegisterPorts()
	{
		for (int i = 0; i < m_count; i++)
		{
			m_valueInputList.Add(AddValueInput<string>($"str[{i}]", $"[{i}]"));
		}
		output = AddValueOutput("Value", GetList);
	}

	public List<string> GetList()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < m_valueInputList.Count; i++)
		{
			list.Add(m_valueInputList.get_Item(i).value);
		}
		return list;
	}
}
