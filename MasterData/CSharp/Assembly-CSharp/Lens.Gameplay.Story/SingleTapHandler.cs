namespace Lens.Gameplay.Story;

internal class SingleTapHandler : IQTEModeHandler
{
	public float InitialBarFill => 1f;

	public float CurrentBarFill => 1f;

	public void OnStart(QTEClipConfig config)
	{
	}

	public float OnTick(float realDelta, float timeNormalized)
	{
		return timeNormalized;
	}

	public bool OnInput()
	{
		return true;
	}
}
