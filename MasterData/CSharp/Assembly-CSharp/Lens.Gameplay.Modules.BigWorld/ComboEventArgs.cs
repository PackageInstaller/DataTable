namespace Lens.Gameplay.Modules.BigWorld;

public class ComboEventArgs : BaseEventArgs
{
	public int comboCount;

	public float totalDamange;

	public override void OnReset()
	{
		comboCount = 0;
		totalDamange = 0f;
		base.OnReset();
	}
}
