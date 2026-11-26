namespace Lens.Gameplay.Modules.BigWorld;

public class LiteTimer
{
	public float deltaTime;

	public double timeAsDouble { get; private set; }

	public void Update(float _time)
	{
		Update((double)_time);
	}

	public void Update(double _time)
	{
		deltaTime = ((timeAsDouble == 0.0) ? 0f : ((float)(_time - timeAsDouble)));
		timeAsDouble = _time;
	}

	public void OnReset()
	{
		timeAsDouble = 0.0;
		deltaTime = 0f;
	}
}
