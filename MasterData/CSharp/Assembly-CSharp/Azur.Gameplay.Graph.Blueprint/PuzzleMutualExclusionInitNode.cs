using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 关联开关解谜初始化", 0)]
[Category("世界/玩法")]
[Description("通用玩法 关联开关解谜初始化")]
public class PuzzleMutualExclusionInitNode : WorldFlowNode
{
	[Name("关联开关数量", 0)]
	public BBParameter<int> m_ValueMutualExclusionCount;

	[Name("关联开关子对象id List", 0)]
	public BBParameter<List<int>> m_ValueMutualExclusions;

	[Name("转换前-关联开关互斥参数Str", 0)]
	public BBParameter<string> m_ValueMutualExclusion;

	[Name("转换后-默认激活的的index参数Str", 0)]
	public BBParameter<string> m_DefaultActiveIndexStr;

	[Name("转换后-关联开关互斥参数", 0)]
	public BBParameter<Dictionary<int, List<int>>> m_MutualExclusionDict;

	[Name("转换后-关联开关已激活参数Dict", 0)]
	public BBParameter<Dictionary<string, int>> m_DefaultActiveIndexDict;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		ParseMutualExclusionData();
		ParseDefaultActiveIndexStr();
		m_FlowOutput.Call(flow);
	}

	private void ParseDefaultActiveIndexStr()
	{
		string value = m_DefaultActiveIndexStr.value;
		if (string.IsNullOrEmpty(value) || m_DefaultActiveIndexDict.value.Count > 0)
		{
			return;
		}
		if (m_ValueMutualExclusions?.value != null && m_ValueMutualExclusions.value.Count > 0)
		{
			foreach (int item in m_ValueMutualExclusions.value)
			{
				m_DefaultActiveIndexDict.value.set_Item(item.ToString(), 0);
			}
		}
		else
		{
			for (int i = 0; i < m_ValueMutualExclusionCount.value; i++)
			{
				m_DefaultActiveIndexDict.value.set_Item(i.ToString(), 0);
			}
		}
		string[] array = value.Split(',');
		if (array.Length == 0)
		{
			m_DefaultActiveIndexDict.value.set_Item(value, 1);
			return;
		}
		string[] array2 = array;
		foreach (string key in array2)
		{
			if (m_DefaultActiveIndexDict.value.ContainsKey(key))
			{
				m_DefaultActiveIndexDict.value.set_Item(key, 1);
			}
		}
	}

	private void ParseMutualExclusionData()
	{
		string value = m_ValueMutualExclusion.value;
		if (string.IsNullOrEmpty(value) || m_MutualExclusionDict.value.Count > 0)
		{
			return;
		}
		string[] array = value.Split('-');
		if (array.Length == 0)
		{
			array = new List<string>(array) { value }.ToArray();
		}
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(':');
			if (array3.Length != 2 || !int.TryParse(array3[0].Trim(), out var result))
			{
				continue;
			}
			string[] array4 = array3[1].Split(',');
			if (array4.Length == 0)
			{
				array4 = new List<string>(array4) { array3[1] }.ToArray();
			}
			List<int> list = new List<int>();
			string[] array5 = array4;
			for (int j = 0; j < array5.Length; j++)
			{
				if (int.TryParse(array5[j].Trim(), out var result2))
				{
					list.Add(result2);
				}
			}
			m_MutualExclusionDict.value.set_Item(result, list);
		}
	}
}
