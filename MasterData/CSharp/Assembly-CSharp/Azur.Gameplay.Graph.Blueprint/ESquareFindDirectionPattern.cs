using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

public enum ESquareFindDirectionPattern
{
	[Name("只验证目标格子", 0)]
	NoDirection,
	[Name("沿行正方向", 0)]
	RowPositive,
	[Name("沿行负方向", 0)]
	RowNegative,
	[Name("沿列正方向", 0)]
	ColumnPositive,
	[Name("沿列负方向", 0)]
	ColumnNegative,
	[Name("沿给定的空间向量", 0)]
	TransformVector,
	[Name("无起始目标格子，只适用于找有特定key棋子的格子", 0)]
	None
}
