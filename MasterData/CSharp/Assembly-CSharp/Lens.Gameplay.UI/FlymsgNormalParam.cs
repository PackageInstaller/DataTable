namespace Lens.Gameplay.UI;

public class FlymsgNormalParam : FlymsgOptions
{
	public string str;

	public float duration;

	public override void OnReset()
	{
		base.OnReset();
		str = string.Empty;
		duration = 0f;
	}

	public override string ToString()
	{
		return str;
	}
}
