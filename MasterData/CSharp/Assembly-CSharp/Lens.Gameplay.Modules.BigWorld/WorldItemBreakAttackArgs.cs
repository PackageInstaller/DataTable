namespace Lens.Gameplay.Modules.BigWorld;

public class WorldItemBreakAttackArgs : BaseTransmitArgs
{
	public bool isShow;

	public int maxHp;

	public int nowHp;

	public int reduceHp;

	public int step;

	public override void OnReset()
	{
		isShow = false;
		maxHp = 0;
		nowHp = 0;
		reduceHp = 0;
		step = 0;
		base.OnReset();
	}
}
