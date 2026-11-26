using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 初始化推箱子玩法物体", 0)]
[Category("世界/玩法")]
[Description("根据玩法物体初始化事件发送的配置string,初始化玩法物体")]
public class PuzzlePushBoxInitNode : WorldFlowNode
{
	[Name("关联棋盘定义", 0)]
	public BBParameter<List<List<int>>> rowColumnBoundaryList;

	[Name("关联箱子棋盘位置", 0)]
	public BBParameter<Dictionary<int, Vector2>> boxSquareDic;

	[Name("关联箱子终点key", 0)]
	public BBParameter<Dictionary<int, List<int>>> boxDestinationIndexesDic;

	[Name("关联终点棋盘位置", 0)]
	public BBParameter<Dictionary<int, Vector2>> destinationSquareDic;

	[Name("关联升降板棋盘位置", 0)]
	public BBParameter<Dictionary<int, Vector2>> trajectorySquareDic;

	[Name("关联乌咪终点key", 0)]
	public BBParameter<Dictionary<int, List<int>>> umiDesIndexesDic;

	[Name("关联乌咪起点棋盘位置", 0)]
	public BBParameter<Dictionary<int, Vector2>> umiSquareDic;

	[Name("关联箱子上的乌咪key", 0)]
	public BBParameter<Dictionary<int, List<int>>> onBoxUmiIndexesDic;

	[Name("关联到达终点的乌咪key", 0)]
	public BBParameter<Dictionary<int, List<int>>> reachedUmiIndexesDic;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private ValueInput<int> m_ObjectIndex;

	private ValueInput<string> m_ConfigString;

	private ValueInput<EPushBoxObjectType> m_PushBoxObjectType;

	private bool m_InitSuccess;

	private Vector2 m_AddedSquare;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_ObjectIndex = AddValueInput<int>("Object Index");
		m_ConfigString = AddValueInput<string>("Config String");
		m_PushBoxObjectType = AddValueInput<EPushBoxObjectType>("Object Type");
		AddValueOutput("Success", "Success", () => m_InitSuccess);
		AddValueOutput("Square", "Square", () => m_AddedSquare);
	}

	private void OnFlowInput(Flow flow)
	{
		ParseConfig();
		m_FlowOutput.Call(flow);
	}

	private void ParseConfig()
	{
		m_InitSuccess = false;
		m_AddedSquare = Vector2.zero;
		if (rowColumnBoundaryList == null)
		{
			MJLog.LogError("棋盘关联blackboard参数未配置，检查蓝图！graph owner:{0}", entity);
			return;
		}
		EPushBoxObjectType value = m_PushBoxObjectType.value;
		switch (value)
		{
		case EPushBoxObjectType.Box:
		{
			if (boxDestinationIndexesDic == null || boxSquareDic == null)
			{
				MJLog.LogError("推箱子关联blackboard参数未配置，检查蓝图！graph owner:{0}", entity);
				return;
			}
			BBParameter<Dictionary<int, List<int>>> bBParameter = boxDestinationIndexesDic;
			if (bBParameter.value == null)
			{
				Dictionary<int, List<int>> dictionary = (bBParameter.value = new Dictionary<int, List<int>>());
			}
			BBParameter<Dictionary<int, Vector2>> bBParameter2 = boxSquareDic;
			if (bBParameter2.value == null)
			{
				Dictionary<int, Vector2> dictionary3 = (bBParameter2.value = new Dictionary<int, Vector2>());
			}
			if (onBoxUmiIndexesDic != null)
			{
				bBParameter = onBoxUmiIndexesDic;
				if (bBParameter.value == null)
				{
					Dictionary<int, List<int>> dictionary = (bBParameter.value = new Dictionary<int, List<int>>());
				}
			}
			break;
		}
		case EPushBoxObjectType.Destination:
		{
			if (destinationSquareDic == null)
			{
				MJLog.LogError("推箱子关联blackboard参数未配置，检查蓝图！graph owner:{0}", entity);
				return;
			}
			BBParameter<Dictionary<int, Vector2>> bBParameter2 = destinationSquareDic;
			if (bBParameter2.value == null)
			{
				Dictionary<int, Vector2> dictionary3 = (bBParameter2.value = new Dictionary<int, Vector2>());
			}
			if (reachedUmiIndexesDic != null)
			{
				BBParameter<Dictionary<int, List<int>>> bBParameter = reachedUmiIndexesDic;
				if (bBParameter.value == null)
				{
					Dictionary<int, List<int>> dictionary = (bBParameter.value = new Dictionary<int, List<int>>());
				}
			}
			break;
		}
		case EPushBoxObjectType.Trajectory:
		{
			if (trajectorySquareDic == null)
			{
				MJLog.LogError("推箱子关联blackboard参数未配置，检查蓝图！graph owner:{0}", entity);
				return;
			}
			BBParameter<Dictionary<int, Vector2>> bBParameter2 = trajectorySquareDic;
			if (bBParameter2.value == null)
			{
				Dictionary<int, Vector2> dictionary3 = (bBParameter2.value = new Dictionary<int, Vector2>());
			}
			break;
		}
		case EPushBoxObjectType.Umi:
		{
			if (umiSquareDic == null)
			{
				MJLog.LogError("推箱子关联blackboard参数未配置，检查蓝图！graph owner:{0}", graphTarget);
				return;
			}
			BBParameter<Dictionary<int, List<int>>> bBParameter = umiDesIndexesDic;
			if (bBParameter.value == null)
			{
				Dictionary<int, List<int>> dictionary = (bBParameter.value = new Dictionary<int, List<int>>());
			}
			BBParameter<Dictionary<int, Vector2>> bBParameter2 = umiSquareDic;
			if (bBParameter2.value == null)
			{
				Dictionary<int, Vector2> dictionary3 = (bBParameter2.value = new Dictionary<int, Vector2>());
			}
			break;
		}
		}
		if (m_ConfigString == null || string.IsNullOrEmpty(m_ConfigString.value))
		{
			return;
		}
		string[] array = m_ConfigString.value.Split('|');
		if (array.Length == 0)
		{
			return;
		}
		string[] array2 = array[0].Split('#');
		if (array2.Length >= 2)
		{
			string[] array3 = array2[1].Split(',');
			if (array3.Length >= 2 && int.TryParse(array3[0], out var result) && int.TryParse(array3[1], out var result2))
			{
				m_AddedSquare = new Vector2(result, result2);
				if (PuzzleChessboardFindSquareNode.IsChessboardHasSquare(rowColumnBoundaryList.value, m_AddedSquare))
				{
					switch (value)
					{
					case EPushBoxObjectType.Box:
						boxSquareDic.value.set_Item(m_ObjectIndex.value, m_AddedSquare);
						if (onBoxUmiIndexesDic != null)
						{
							onBoxUmiIndexesDic.value.set_Item(m_ObjectIndex.value, new List<int>());
						}
						break;
					case EPushBoxObjectType.Destination:
						destinationSquareDic.value.set_Item(m_ObjectIndex.value, m_AddedSquare);
						if (reachedUmiIndexesDic != null)
						{
							reachedUmiIndexesDic.value.set_Item(m_ObjectIndex.value, new List<int>());
						}
						break;
					case EPushBoxObjectType.Trajectory:
						trajectorySquareDic.value.set_Item(m_ObjectIndex.value, m_AddedSquare);
						break;
					case EPushBoxObjectType.Umi:
						umiSquareDic.value.set_Item(m_ObjectIndex.value, m_AddedSquare);
						break;
					}
					m_InitSuccess = true;
				}
				else
				{
					MJLog.LogError("棋盘配置不存在指定的格子，检查棋盘配置，试图配置的格子位置：{0}", m_AddedSquare);
				}
			}
		}
		if (!m_InitSuccess)
		{
			MJLog.LogError("推箱子玩法子模块蓝图配置有误，读取配置失败！子模块index:{0}", m_ObjectIndex.value);
		}
		else
		{
			if ((value != EPushBoxObjectType.Box && value != EPushBoxObjectType.Umi) || array.Length < 2)
			{
				return;
			}
			string[] array4 = array[1].Split('#');
			if (array4.Length < 2)
			{
				return;
			}
			string[] array5 = array4[1].Split(',');
			List<int> list = new List<int>();
			string[] array6 = array5;
			for (int i = 0; i < array6.Length; i++)
			{
				if (int.TryParse(array6[i], out var result3))
				{
					list.Add(result3);
				}
			}
			switch (value)
			{
			case EPushBoxObjectType.Box:
				boxDestinationIndexesDic.value.set_Item(m_ObjectIndex.value, list);
				break;
			case EPushBoxObjectType.Umi:
				umiDesIndexesDic.value.set_Item(m_ObjectIndex.value, list);
				break;
			}
		}
	}
}
