namespace Lens.Gameplay.Modules.BigWorld.Args;

public class BattleSpecialIdleArgs : IFsmArgs
{
	public string stateName;

	public float duration;

	public void SetData(string stateName, float duration)
	{
		this.stateName = stateName;
		this.duration = duration;
	}

	public override void OnReset()
	{
		duration = 0f;
		stateName = null;
		base.OnReset();
	}
}
