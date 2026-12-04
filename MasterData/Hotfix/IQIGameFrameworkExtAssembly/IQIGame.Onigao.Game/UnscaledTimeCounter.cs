namespace IQIGame.Onigao.Game;

internal class UnscaledTimeCounter : Counter
{
	protected override void AddCount(float deltaTime, float unscaledDeltaTime)
	{
		_Counter += unscaledDeltaTime;
	}
}
