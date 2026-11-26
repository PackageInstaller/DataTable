namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public struct AnimatorStateInfo
{
	public string name { get; set; }

	public bool isLooping { get; set; }

	public float length { get; set; }

	public double normalizedTime { get; set; }

	public float speed { get; set; }

	public AnimatorStateInfo(string name, bool isLooping, float length, double normalizedTime, float speed)
	{
		this.name = name;
		this.isLooping = isLooping;
		this.length = length;
		this.normalizedTime = normalizedTime;
		this.speed = speed;
	}
}
