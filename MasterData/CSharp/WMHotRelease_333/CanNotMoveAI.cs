public class CanNotMoveAI : BaseAI
{
	public override void ShowSelectGrid()
	{
		_unit.ShowMainAttackRange();
	}
}
