using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class TimeScaleComponent : BaseComponent
{
	public float GameTime;

	public float TimeScale = 1f;

	public void SetTimeScale(float timeScale)
	{
		TimeScale = timeScale;
	}

	public override void OnReset()
	{
		TimeScale = 1f;
		GameTime = 0f;
	}
}
