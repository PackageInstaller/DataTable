public class AirBomberVirtualMoveState : AIVirtualMoveState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		_needFindTargetWhenMoveEnd = false;
	}
}
