namespace Lens.Gameplay.QTE;

internal interface IQTEModeHandler
{
	float InitialBarFill { get; }

	float CurrentBarFill { get; }

	void OnStart(QTERuntimeConfig config);

	float OnTick(float realDelta, float timeNormalized);

	bool OnInput();
}
