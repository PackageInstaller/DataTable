using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI.Scenario;

public interface IRaisingTrainReadyModule
{
	void OnTrainReady();

	void SetTrainPercent(TrainingData trainingData);
}
