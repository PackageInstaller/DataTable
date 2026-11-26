using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 寻找目标棋盘格子", 0)]
[Category("世界/玩法")]
[Description("按照一定查找规则，查找符合条件的棋盘格子")]
public class PuzzleChessboardFindSquareNode : WorldFlowNode
{
	[Name("关联棋盘定义", 0)]
	public BBParameter<List<List<int>>> rowColumnBoundaryList;

	[Name("关联已下在棋盘上的棋子key", 0)]
	public BBParameter<Dictionary<Vector2, List<int>>> piecesOnBoardDic;

	[Name("关联棋盘根transfrom", 0)]
	public BBParameter<Transform> rootTransform;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private ValueInput<Vector2> m_TargetSquare;

	private ValueInput<ESquareFindPiecePattern> m_PiecePattern;

	private ValueInput<int> m_ChessPieceKey;

	private ValueInput<ESquareFindDirectionPattern> m_DirectionPattern;

	private ValueInput<Vector3> m_Direction;

	private ValueInput<bool> m_IgnoreTargetSquare;

	private ValueInput<bool> m_StopAtFirstFail;

	private ValueOutput<bool> m_Found;

	private ValueOutput<Vector2> m_FoundSquare;

	private bool m_TempFound;

	private Vector2 m_TempSquare;

	public static bool IsChessboardHasSquare(List<List<int>> boundaries, Vector2 targetSquare)
	{
		if (boundaries == null)
		{
			return false;
		}
		if (targetSquare.x < 0f || targetSquare.y < 0f || targetSquare.x >= (float)boundaries.Count)
		{
			return false;
		}
		List<int> list = boundaries.get_Item((int)targetSquare.x);
		if (list == null || list.Count <= 1)
		{
			return false;
		}
		int num = (int)targetSquare.y;
		if (num < list.get_Item(0) || num > list.get_Item(list.Count - 1))
		{
			return false;
		}
		for (int i = 0; i < list.Count - 1; i++)
		{
			if (num > list.get_Item(i) && num < list.get_Item(i + 1) && i % 2 != 0)
			{
				return false;
			}
		}
		return true;
	}

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_TargetSquare = AddValueInput<Vector2>("Target Square");
		m_PiecePattern = AddValueInput<ESquareFindPiecePattern>("Piece Pattern");
		m_ChessPieceKey = AddValueInput<int>("Chess Piece Key");
		m_DirectionPattern = AddValueInput<ESquareFindDirectionPattern>("Direction Pattern");
		m_Direction = AddValueInput<Vector3>("Transform direction");
		m_IgnoreTargetSquare = AddValueInput<bool>("Ignore Target Square");
		m_StopAtFirstFail = AddValueInput<bool>("Stop at first fail");
		m_Found = AddValueOutput("Found", "Found", () => m_TempFound);
		m_FoundSquare = AddValueOutput("Square", "Square", () => m_TempSquare);
	}

	private void OnFlowInput(Flow flow)
	{
		m_TempFound = false;
		m_TempSquare = Vector2.zero;
		if (piecesOnBoardDic == null || rowColumnBoundaryList == null)
		{
			m_FlowOutput.Call(flow);
			MJLog.LogError("棋盘关联blackboard参数未配置，检查蓝图！", ELogModule.Playable);
			return;
		}
		List<List<int>> value = rowColumnBoundaryList.value;
		if (value == null || value.Count == 0)
		{
			m_FlowOutput.Call(flow);
			return;
		}
		if (m_DirectionPattern.value == ESquareFindDirectionPattern.None)
		{
			if (m_PiecePattern.value == ESquareFindPiecePattern.SpecificKey)
			{
				foreach (KeyValuePair<Vector2, List<int>> item in piecesOnBoardDic.value)
				{
					if (item.Value.Contains(m_ChessPieceKey.value))
					{
						m_TempFound = true;
						m_TempSquare = item.Key;
						break;
					}
				}
			}
			m_FlowOutput.Call(flow);
			return;
		}
		Vector2 value2 = m_TargetSquare.value;
		if (!IsChessboardHasSquare(value, value2))
		{
			m_FlowOutput.Call(flow);
			return;
		}
		if ((m_DirectionPattern.value == ESquareFindDirectionPattern.NoDirection || !m_IgnoreTargetSquare.value) && CheckSquareMatchesPiecePattern(value2))
		{
			m_TempFound = true;
			m_TempSquare = value2;
			m_FlowOutput.Call(flow);
			return;
		}
		switch (m_DirectionPattern.value)
		{
		case ESquareFindDirectionPattern.RowPositive:
			FindOnRowPositive();
			break;
		case ESquareFindDirectionPattern.RowNegative:
			FindOnRowNegative();
			break;
		case ESquareFindDirectionPattern.ColumnPositive:
			FindOnColumnPositive();
			break;
		case ESquareFindDirectionPattern.ColumnNegative:
			FindOnColumnNegative();
			break;
		case ESquareFindDirectionPattern.TransformVector:
		{
			if (m_Direction.value == Vector3.zero)
			{
				break;
			}
			Transform value3 = rootTransform.value;
			if (null == value3)
			{
				MJLog.LogError("棋盘没有根transform,寻找棋盘格子失败！", ELogModule.Playable);
				break;
			}
			float num = Vector3.Dot(m_Direction.value, value3.right);
			float num2 = Vector3.Dot(m_Direction.value, value3.forward);
			if (Mathf.Abs(num) > Mathf.Abs(num2))
			{
				if (num > 0f)
				{
					FindOnRowPositive();
				}
				else
				{
					FindOnRowNegative();
				}
			}
			else if (num2 > 0f)
			{
				FindOnColumnPositive();
			}
			else
			{
				FindOnColumnNegative();
			}
			break;
		}
		}
		m_FlowOutput.Call(flow);
	}

	private void FindOnRowPositive()
	{
		Vector2 value = m_TargetSquare.value;
		List<int> list = rowColumnBoundaryList.value.get_Item((int)value.x);
		int num = -1;
		for (int i = 1; i < list.Count; i += 2)
		{
			if ((float)list.get_Item(i) >= value.y)
			{
				num = list.get_Item(i);
				break;
			}
		}
		for (float num2 = value.y + 1f; num2 <= (float)num; num2++)
		{
			Vector2 vector = new Vector2(value.x, num2);
			if (CheckSquareMatchesPiecePattern(vector))
			{
				m_TempFound = true;
				m_TempSquare = vector;
				break;
			}
			if (m_StopAtFirstFail.value)
			{
				break;
			}
		}
	}

	private void FindOnRowNegative()
	{
		Vector2 value = m_TargetSquare.value;
		List<int> list = rowColumnBoundaryList.value.get_Item((int)value.x);
		int num = list.Count;
		for (int i = 1; i < list.Count; i += 2)
		{
			if ((float)list.get_Item(i) >= value.y)
			{
				num = list.get_Item(i - 1);
				break;
			}
		}
		for (float num2 = value.y - 1f; num2 >= (float)num; num2--)
		{
			Vector2 vector = new Vector2(value.x, num2);
			if (CheckSquareMatchesPiecePattern(vector))
			{
				m_TempFound = true;
				m_TempSquare = vector;
				break;
			}
			if (m_StopAtFirstFail.value)
			{
				break;
			}
		}
	}

	private void FindOnColumnPositive()
	{
		Vector2 value = m_TargetSquare.value;
		List<List<int>> value2 = rowColumnBoundaryList.value;
		for (float num = value.x + 1f; num < (float)value2.Count; num++)
		{
			Vector2 vector = new Vector2(num, value.y);
			if (IsChessboardHasSquare(value2, vector) && CheckSquareMatchesPiecePattern(vector))
			{
				m_TempFound = true;
				m_TempSquare = vector;
				break;
			}
			if (m_StopAtFirstFail.value)
			{
				break;
			}
		}
	}

	private void FindOnColumnNegative()
	{
		Vector2 value = m_TargetSquare.value;
		List<List<int>> value2 = rowColumnBoundaryList.value;
		for (float num = value.x - 1f; num >= 0f; num--)
		{
			Vector2 vector = new Vector2(num, value.y);
			if (IsChessboardHasSquare(value2, vector) && CheckSquareMatchesPiecePattern(vector))
			{
				m_TempFound = true;
				m_TempSquare = vector;
				break;
			}
			if (m_StopAtFirstFail.value)
			{
				break;
			}
		}
	}

	private bool CheckSquareMatchesPiecePattern(Vector2 square)
	{
		if (m_PiecePattern.value == ESquareFindPiecePattern.None)
		{
			return true;
		}
		List<int> value = null;
		if (piecesOnBoardDic.value == null)
		{
			if (m_PiecePattern.value != ESquareFindPiecePattern.NoPieces)
			{
				return m_PiecePattern.value == ESquareFindPiecePattern.NoSpecificKey;
			}
			return true;
		}
		piecesOnBoardDic.value.TryGetValue(square, out value);
		switch (m_PiecePattern.value)
		{
		case ESquareFindPiecePattern.SpecificKey:
			return value?.Contains(m_ChessPieceKey.value) ?? false;
		case ESquareFindPiecePattern.NoSpecificKey:
			if (value != null)
			{
				return !value.Contains(m_ChessPieceKey.value);
			}
			return true;
		case ESquareFindPiecePattern.NoPieces:
			if (value != null)
			{
				return value.Count == 0;
			}
			return true;
		default:
			return false;
		}
	}
}
