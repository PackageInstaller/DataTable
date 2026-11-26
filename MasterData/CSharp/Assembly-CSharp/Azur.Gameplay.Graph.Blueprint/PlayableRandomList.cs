using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 获取不重复随机值", 0)]
[Category("世界/玩法")]
[Description("获取不重复随机值")]
public class PlayableRandomList : WorldFlowNode
{
	[Name("是否初始化列表", 0)]
	[GatherPortsCallback]
	public bool initList;

	[Name("当前随机范围", 0)]
	public BBParameter<int> curRandomLength;

	[Name("随机列表", 0)]
	public BBParameter<List<int>> randomList;

	private ValueInput<int> m_ListCount;

	private ValueInput<int> m_RandomValue;

	private ValueOutput<int> m_GetRandomValue;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		if (initList)
		{
			AddFlowInput("初始化列表", InitList);
			m_ListCount = AddValueInput<int>("列表长度");
			m_RandomValue = AddValueInput<int>("待恢复随机值");
		}
		AddFlowInput("恢复一个随机值", OnRestoreRandomValue);
		m_FlowOutput = AddFlowOutput("Out");
		AddValueOutput("获取一个随机值", GetRandomValue);
	}

	private void InitList(Flow flow)
	{
		if (initList)
		{
			randomList.value.Clear();
			for (int i = 0; i < m_ListCount.value; i++)
			{
				randomList.value.Add(i);
			}
			curRandomLength.value = m_ListCount.value;
		}
		m_FlowOutput.Call(flow);
	}

	private void OnRestoreRandomValue(Flow flow)
	{
		RestoreRandomValue(m_RandomValue.value);
		m_FlowOutput.Call(flow);
	}

	private int GetRandomValue()
	{
		if (curRandomLength.value <= 0 || randomList.value == null || randomList.value.Count == 0)
		{
			return -1;
		}
		List<int> value = randomList.value;
		int num = math.min(value.Count, curRandomLength.value);
		int index = UnityEngine.Random.Range(0, num);
		curRandomLength.value = num - 1;
		int num2 = value.get_Item(index);
		value.set_Item(index, value.get_Item(num - 1));
		value.set_Item(num - 1, num2);
		return num2;
	}

	private void RestoreRandomValue(int value)
	{
		if (randomList.value == null || randomList.value.Count == 0)
		{
			return;
		}
		List<int> value2 = randomList.value;
		int count = value2.Count;
		if (curRandomLength.value >= count)
		{
			MJLog.LogError("随即列表是满的，不需要恢复随机值！");
			return;
		}
		int num = value2.IndexOf(value, curRandomLength.value);
		if (num < 0)
		{
			MJLog.LogError("待恢复随机值不在需要恢复的范围内！");
			return;
		}
		List<int> list = value2;
		int index = num;
		List<int> list2 = value2;
		int value3 = curRandomLength.value;
		int num2 = value2.get_Item(curRandomLength.value);
		int num3 = value2.get_Item(num);
		int num4;
		list.set_Item(index, num4 = num2);
		list2.set_Item(value3, num4 = num3);
		curRandomLength.value++;
	}
}
