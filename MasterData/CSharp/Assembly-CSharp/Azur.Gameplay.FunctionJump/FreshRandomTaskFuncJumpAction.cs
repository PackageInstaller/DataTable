namespace Azur.Gameplay.FunctionJump;

public class FreshRandomTaskFuncJumpAction : FunctionJumpAction
{
	public override bool IsResumable => false;

	public override void InvokeResume()
	{
	}

	public override void OnBlockedHandle(BlockedReason reason)
	{
		_ = reason.Type;
		_ = 1;
	}
}
