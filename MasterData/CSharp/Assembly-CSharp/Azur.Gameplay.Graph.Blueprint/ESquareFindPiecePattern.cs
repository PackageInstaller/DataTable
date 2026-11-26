using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

public enum ESquareFindPiecePattern
{
	[Name("无棋子要求", 0)]
	None,
	[Name("寻找空格子", 0)]
	NoPieces,
	[Name("寻找有特定key棋子的格子", 0)]
	SpecificKey,
	[Name("寻找不含特定key棋子的格子", 0)]
	NoSpecificKey
}
