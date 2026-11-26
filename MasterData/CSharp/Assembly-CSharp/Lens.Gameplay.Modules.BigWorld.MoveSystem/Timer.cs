using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class Timer : IClass
{
	public float countDown;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Update(float deltaTime)
	{
		countDown -= deltaTime;
	}

	public bool IsTimeUp()
	{
		return countDown <= 0f;
	}

	public void OnReset()
	{
		countDown = 0f;
	}
}
