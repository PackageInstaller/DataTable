namespace IQIGame.Onigao.Game;

internal class FrameCounter : Counter
{
	protected override void AddCount(float deltaTime, float unscaledDeltaTime)
	{
		_Counter++;
	}
}
