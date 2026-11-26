using System;

namespace Lens.Gameplay.UI;

public interface ICountCloud
{
	void Start(int maxWave, float totalDuration, Action onClose, Action onRestart = null);

	void SetTravelElapsedDuration(float elapsedDuration);

	void SetWave(int wave);

	void ExecMark(int entityId, bool success);

	void ClearMark();

	void StartSettle(Action onComplete);

	void ExecSettleMark(int entityId);

	void FinishSettle();

	void Reset();
}
