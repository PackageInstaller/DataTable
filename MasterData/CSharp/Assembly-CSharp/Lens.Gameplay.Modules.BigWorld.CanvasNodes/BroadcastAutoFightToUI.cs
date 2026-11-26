using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("World")]
[Description("通知系统是否在自动挂机")]
[Name("通知系统是否在自动挂机", 0)]
[Icon("", false, "")]
public class BroadcastAutoFightToUI : ActionTask
{
	protected override void OnExecute()
	{
		base.OnExecute();
		bool flag = EntityManager.MainPlayer.GetData<PlayerData>()?.isAFK ?? false;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.BroadcastAutoFightToUI, VarList.Get() < flag);
		EndAction(success: true);
	}
}
