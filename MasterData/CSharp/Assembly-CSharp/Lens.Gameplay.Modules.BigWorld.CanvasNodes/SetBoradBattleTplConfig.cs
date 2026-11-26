using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("获取战场的配置数据")]
[Name("获取战场的配置数据", 0)]
public class SetBoradBattleTplConfig : ActionTask
{
	[Name("(set)进战坐骑状态", 0)]
	public BBParameter<int> boardMountStatus;

	[Name("(set)进战离场状态", 0)]
	public BBParameter<bool> boardLeaveWall;

	protected override string info => "获取战场的配置数据";

	protected override void OnExecute()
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
