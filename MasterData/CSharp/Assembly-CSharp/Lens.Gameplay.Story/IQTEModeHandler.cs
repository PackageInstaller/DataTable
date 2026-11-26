namespace Lens.Gameplay.Story;

internal interface IQTEModeHandler
{
	float InitialBarFill { get; }

	float CurrentBarFill { get; }

	void OnStart(QTEClipConfig config);

	float OnTick(float realDelta, float timeNormalized);

	bool OnInput();
}
