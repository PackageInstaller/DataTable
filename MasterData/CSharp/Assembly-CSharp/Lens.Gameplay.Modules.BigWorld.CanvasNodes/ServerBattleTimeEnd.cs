using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("告知服务器时间结束")]
[Name("告知服务器时间结束", 0)]
public class ServerBattleTimeEnd : ActionTask
{
	protected override string info => "告知服务器时间结束";

	protected override void OnExecute()
	{
		StoreManager.GetStore<BattleStore>().SendCSProtoFightOutTime(OnCallback);
	}

	private void OnCallback(int code, object data)
	{
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
