using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 获取棋盘格子坐标", 0)]
[Category("世界/玩法")]
[Description("通用玩法 获取某个位置的棋盘格子空间坐标")]
public class PuzzleChessboardGetSquarePositionNode : WorldFlowNode
{
	[Name("关联棋盘根transform", 0)]
	public BBParameter<Transform> rootTransform;

	[Name("关联棋盘格子行大小", 0)]
	public BBParameter<float> squareRowSize;

	[Name("关联棋盘格子列大小", 0)]
	public BBParameter<float> squareColumnSize;

	private ValueInput<Vector2> m_TargetSquare;

	private ValueOutput<Vector3> m_SquarePosition;

	protected override void RegisterPorts()
	{
		m_TargetSquare = AddValueInput<Vector2>("Target Square");
		m_SquarePosition = AddValueOutput("Square Position", "Value", FindTargetSquarePosition);
	}

	private Vector3 FindTargetSquarePosition()
	{
		Vector2 value = m_TargetSquare.value;
		float value2 = squareRowSize.value;
		float value3 = squareColumnSize.value;
		if (rootTransform?.value == null)
		{
			MJLog.LogError("蓝图没有根transform，获取棋盘格子位置失败！");
			return Vector3.zero;
		}
		Transform value4 = rootTransform.value;
		Vector3 vector = new Vector3(value.y * value3, 0f, value.x * value2);
		return value4.position + value4.transform.localToWorldMatrix.MultiplyVector(vector);
	}
}
