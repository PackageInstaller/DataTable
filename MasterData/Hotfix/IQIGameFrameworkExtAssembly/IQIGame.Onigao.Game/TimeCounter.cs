namespace IQIGame.Onigao.Game;

internal class TimeCounter : Counter
{
	protected override void AddCount(float deltaTime, float unscaledDeltaTime)
	{
		_Counter += deltaTime;
	}
}
