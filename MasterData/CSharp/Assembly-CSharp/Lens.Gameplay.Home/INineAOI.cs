using UnityEngine;

namespace Lens.Gameplay.Home;

public interface INineAOI : IFrameUpdate
{
	int ObjectId { get; set; }

	Vector3 Position { get; }

	Vector2Int CellPosition { get; set; }

	bool IsInNineGrid { get; set; }

	int LastUpdateFrame { get; set; }

	INineGridHandler NineGridHandler { get; set; }

	void OnEnterNineGrid();

	void OnExitNineGrid();

	void OnCellChanged(Vector2Int oldCell, Vector2Int newCell);
}
