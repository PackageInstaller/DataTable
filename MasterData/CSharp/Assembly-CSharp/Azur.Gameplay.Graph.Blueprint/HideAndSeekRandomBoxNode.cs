using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("躲猫猫随机箱子", 0)]
[Category("世界/玩法")]
[Description("随机选择隐藏的箱子并生成箱子移动序列")]
public class HideAndSeekRandomBoxNode : WorldFlowNode
{
	private ValueInput<List<int>> m_BoxIdList;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	private int m_HidBoxId;

	private List<Vector2Int> m_MoveBoxIndexList = new List<Vector2Int>();

	protected override void RegisterPorts()
	{
		m_SuccessOutput = AddFlowOutput("成功");
		m_FailOutput = AddFlowOutput("失败");
		m_BoxIdList = AddValueInput<List<int>>("箱子ID列表");
		AddValueOutput("隐藏的箱子ID", () => m_HidBoxId);
		AddValueOutput("箱子移动序列", () => m_MoveBoxIndexList);
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_BoxIdList.value == null || m_BoxIdList.value.Count == 0)
		{
			m_FailOutput.Call(flow);
			return;
		}
		RandomBoxMove(m_BoxIdList.value.Count, ref m_MoveBoxIndexList);
		int index = RandomBoxIndex(m_BoxIdList.value.Count);
		m_HidBoxId = m_BoxIdList.value.get_Item(index);
		m_SuccessOutput.Call(flow);
	}

	private int RandomBoxIndex(int count)
	{
		return Random.Range(0, count);
	}

	private void RandomBoxMove(int count, ref List<Vector2Int> value)
	{
		value.Clear();
		for (int i = 0; i < count; i++)
		{
			for (int j = i + 1; j < count; j++)
			{
				value.Add(new Vector2Int(i, j));
			}
		}
		for (int k = 0; k < value.Count; k++)
		{
			int num = Random.Range(k, value.Count);
			List<Vector2Int> obj = value;
			int index = k;
			List<Vector2Int> list = value;
			int index2 = num;
			Vector2Int vector2Int = value.get_Item(num);
			Vector2Int vector2Int2 = value.get_Item(k);
			Vector2Int vector2Int3;
			obj.set_Item(index, vector2Int3 = vector2Int);
			list.set_Item(index2, vector2Int3 = vector2Int2);
		}
	}
}
