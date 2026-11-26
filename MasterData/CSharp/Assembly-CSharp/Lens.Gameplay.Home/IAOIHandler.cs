using UnityEngine;

namespace Lens.Gameplay.Home;

public interface IAOIHandler
{
	bool ShouldEnterAOIRange(IHomeAOI obj);

	bool ShouldExitAOIRange(IHomeAOI obj);

	void HandleEnterAOIRange(IHomeAOI obj);

	void HandleExitAOIRange(IHomeAOI obj);

	Vector2Int GetPlayerCellPosition();

	Vector2Int GetCellPosition(Vector3 worldPosition);

	int GetCurrentAOIRange();
}
