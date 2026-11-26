using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.FunctionModuleForbid;

public class HideShowMountFlyBtnAction : ForbidAction
{
	public override bool allowMultiple => false;

	public override uint objIndex { get; set; }

	public override int version { get; set; }

	internal override void OnForbid()
	{
		AzurWorld.FunctionModuleForbidMgr.Dispatch(EFunctionModuleForbidEvent.LockMountFlyUIBtn, VarList.Get() < value: true);
	}

	internal override void OnForbidEnd()
	{
		AzurWorld.FunctionModuleForbidMgr.Dispatch(EFunctionModuleForbidEvent.LockMountFlyUIBtn, VarList.Get() < value: false);
	}

	public override void OnReset()
	{
	}
}
