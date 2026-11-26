using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 操作棋盘棋子", 0)]
[Category("世界/玩法")]
[Description("通用玩法 在棋盘的某个格子落子，如果棋子已经在棋盘上，改为移动至目标格子，或按照Key移除某个棋子")]
public class PuzzleChessboardPieceOperateNode : WorldFlowNode
{
	[Name("关联棋盘定义", 0)]
	public BBParameter<List<List<int>>> rowColumnBoundaryList;

	[Name("关联已下在棋盘上的棋子key", 0)]
	public BBParameter<Dictionary<Vector2, List<int>>> piecesOnBoardDic;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private ValueInput<Vector2> m_TargetSquare;

	private ValueInput<int> m_ChessPieceKey;

	private ValueInput<EPieceOperateType> m_PieceOperateType;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_TargetSquare = AddValueInput<Vector2>("target Square");
		m_ChessPieceKey = AddValueInput<int>("chess Key");
		m_PieceOperateType = AddValueInput<EPieceOperateType>("Operate Type");
	}

	private void OnFlowInput(Flow flow)
	{
		if (piecesOnBoardDic == null || rowColumnBoundaryList == null)
		{
			m_FlowOutput.Call(flow);
			MJLog.LogError("棋盘关联blackboard参数未配置，检查蓝图！", ELogModule.Playable);
			return;
		}
		if (PuzzleChessboardFindSquareNode.IsChessboardHasSquare(rowColumnBoundaryList.value, m_TargetSquare.value))
		{
			Dictionary<Vector2, List<int>> value = piecesOnBoardDic.value;
			foreach (List<int> value3 in value.Values)
			{
				int num = value3.IndexOf(m_ChessPieceKey.value);
				if (num != -1)
				{
					value3.RemoveAt(num);
					break;
				}
			}
			if (m_PieceOperateType.value == EPieceOperateType.Place)
			{
				if (!value.TryGetValue(m_TargetSquare.value, out var value2))
				{
					value2 = new List<int>();
					value.set_Item(m_TargetSquare.value, value2);
				}
				if (!value2.Contains(m_ChessPieceKey.value))
				{
					value2.Add(m_ChessPieceKey.value);
				}
			}
		}
		else
		{
			MJLog.LogError("目标棋盘格子位置 {0} 不在棋盘上，检查蓝图配置！", m_TargetSquare.value, ELogModule.Playable);
		}
		m_FlowOutput.Call(flow);
	}
}
