namespace GameLogic;

public enum SmoothType
{
	Still = 0,
	Slower = 90,
	Slow = 270,
	Fast = 360,
	Faster = 720,
	Fatest = 3600,
	Immediate = int.MaxValue
}
