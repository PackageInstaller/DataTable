using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.FunctionModuleForbid;

public class LeaveMountAction : ForbidAction
{
	public override bool allowMultiple => false;

	public override uint objIndex { get; set; }

	public override int version { get; set; }

	internal override void OnForbid()
	{
		AzurWorld.mountMgr.ForceLeaveMount();
	}

	public override void OnReset()
	{
	}
}
