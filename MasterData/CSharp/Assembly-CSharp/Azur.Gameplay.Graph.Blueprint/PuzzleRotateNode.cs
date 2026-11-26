using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 旋转节点解谜", 0)]
[Category("世界/玩法")]
[Description("通用玩法 旋转节点解谜")]
public class PuzzleRotateNode : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_FlowUpper;

	private FlowOutput m_FlowMiddle;

	private FlowOutput m_FlowUnder;

	private FlowOutput m_FlowComplete;

	[Name("当前交互的按钮Index", 0)]
	public BBParameter<int> m_CurClickIndex;

	[Name("旋转的方向", 0)]
	public BBParameter<int> m_RotationDir;

	[Name("单次旋转的角度", 0)]
	public BBParameter<int> m_OperateRotationAngle;

	[Name("初始化上层旋转值", 0)]
	public BBParameter<int> m_RinitValue0;

	[Name("初始化中层旋转值", 0)]
	public BBParameter<int> m_RinitValue1;

	[Name("初始化下层旋转值", 0)]
	public BBParameter<int> m_RinitValue2;

	[Name("各层完成状态的角度", 0)]
	public BBParameter<string> m_CompleteRotationAngleStr;

	[Name("各层联动关系", 0)]
	public BBParameter<string> m_LinkageRelationshipStr;

	private Dictionary<int, int> m_InitRotationAngleDict = new Dictionary<int, int>();

	private Dictionary<int, int> m_CompleteRotationAngleDict = new Dictionary<int, int>();

	private Dictionary<int, List<int>> m_LinkageRelationshipDict = new Dictionary<int, List<int>>();

	private int m_FinalRotationAngle;

	private bool m_InitData;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowUpper = AddFlowOutput("上层旋转");
		m_FlowMiddle = AddFlowOutput("中层旋转");
		m_FlowUnder = AddFlowOutput("下层旋转");
		m_FlowComplete = AddFlowOutput("解谜完成");
		AddValueOutput("最终旋转的角度", () => m_FinalRotationAngle);
	}

	private void OnFlowInput(Flow flow)
	{
		InitData();
		if (m_CompleteRotationAngleDict.Count == 0 || m_LinkageRelationshipDict.Count == 0)
		{
			return;
		}
		m_FinalRotationAngle = m_OperateRotationAngle.value * m_RotationDir.value;
		foreach (int item in m_LinkageRelationshipDict.get_Item(m_CurClickIndex.value))
		{
			switch (item)
			{
			case 0:
				m_FlowUpper.Call(flow);
				break;
			case 1:
				m_FlowMiddle.Call(flow);
				break;
			case 2:
				m_FlowUnder.Call(flow);
				break;
			}
			m_InitRotationAngleDict.get_Item(item) += m_FinalRotationAngle;
		}
		if (CheckComplete())
		{
			m_FlowComplete.Call(flow);
		}
	}

	private bool CheckComplete()
	{
		foreach (KeyValuePair<int, int> item in m_CompleteRotationAngleDict)
		{
			int num = m_InitRotationAngleDict.get_Item(item.Key);
			num %= 360;
			if (item.Value != num)
			{
				return false;
			}
		}
		return true;
	}

	private void ParseIntData(string srcData, string desc, ref Dictionary<int, int> destData)
	{
		if (!string.IsNullOrEmpty(srcData))
		{
			destData.Clear();
			string[] array = srcData.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				destData.set_Item(int.Parse(array2[0]), int.Parse(array2[1]));
			}
		}
	}

	private void ParseListData(string srcData, string desc, ref Dictionary<int, List<int>> destData)
	{
		if (string.IsNullOrEmpty(srcData))
		{
			return;
		}
		destData.Clear();
		string[] array = srcData.Split('-');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			int key = int.Parse(array2[0]);
			destData.set_Item(key, new List<int>());
			string[] array3 = array2[1].Split(',');
			if (array3.Length != 0)
			{
				string[] array4 = array3;
				foreach (string text in array4)
				{
					if (!string.IsNullOrEmpty(text))
					{
						destData.get_Item(key).Add(int.Parse(text));
					}
				}
			}
			else
			{
				destData.get_Item(key).Add(int.Parse(array2[1]));
			}
		}
	}

	private void InitData()
	{
		if (m_InitData)
		{
			return;
		}
		m_InitRotationAngleDict.Clear();
		m_InitRotationAngleDict.set_Item(0, m_RinitValue0.value);
		m_InitRotationAngleDict.set_Item(1, m_RinitValue1.value);
		m_InitRotationAngleDict.set_Item(2, m_RinitValue2.value);
		ParseIntData(m_CompleteRotationAngleStr.value, "各层完成状态的角度", ref m_CompleteRotationAngleDict);
		if (m_CompleteRotationAngleDict.Count < 3)
		{
			for (int i = 0; i < 3; i++)
			{
				if (!m_CompleteRotationAngleDict.ContainsKey(i))
				{
					m_CompleteRotationAngleDict.set_Item(i, 0);
				}
			}
		}
		ParseListData(m_LinkageRelationshipStr.value, "联动关系", ref m_LinkageRelationshipDict);
		if (m_LinkageRelationshipDict.Count < 3)
		{
			for (int j = 0; j < 3; j++)
			{
				if (!m_CompleteRotationAngleDict.ContainsKey(j))
				{
					m_CompleteRotationAngleDict.set_Item(j, j);
				}
			}
		}
		m_InitData = true;
	}
}
