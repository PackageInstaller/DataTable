using UnityEngine;

namespace Lens.Gameplay.Home;

public interface INineGridHandler
{
	bool ShouldEnterNineGrid(INineAOI obj);

	bool ShouldExitNineGrid(INineAOI obj);

	void HandleEnterNineGrid(INineAOI obj);

	void HandleExitNineGrid(INineAOI obj);

	void HandleNineGridChange(INineAOI obj);

	Vector2Int GetPlayerNineGrid();

	Vector2Int GetNineGrid(Vector3 worldPosition);
}
