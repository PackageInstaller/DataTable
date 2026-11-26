using System;

namespace Azur.Gameplay.FunctionModuleForbid;

public class BlueprintCustomAction : ForbidAction
{
	public Action onReqRefuseAction;

	public override bool allowMultiple => false;

	public override uint objIndex { get; set; }

	public override int version { get; set; }

	internal override void OnReqRefuseWhenForbid()
	{
		onReqRefuseAction?.Invoke();
	}

	public override void OnReset()
	{
		onReqRefuseAction = null;
	}
}
