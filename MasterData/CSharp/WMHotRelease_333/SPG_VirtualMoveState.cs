public class SPG_VirtualMoveState : AIVirtualMoveState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		_needFindTargetWhenMoveEnd = false;
	}
}
