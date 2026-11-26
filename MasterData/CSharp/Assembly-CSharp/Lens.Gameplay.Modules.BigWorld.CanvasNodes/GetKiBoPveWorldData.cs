using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("获取PVE相关副本数据")]
[Name("获取PVE相关副本数据", 0)]
public class GetKiBoPveWorldData : ActionTask
{
	[Name("几波关卡数据", 0)]
	public BBParameter<object> jiBoMapData;

	[Name("敌方JIboAI数据", 0)]
	public BBParameter<string> enemyAIPath;

	[Name("我方塔entityId", 0)]
	public BBParameter<int> selfTowerId;

	[Name("敌方塔entityId", 0)]
	public BBParameter<int> enemyTowerId;

	[Name("限制时长", 0)]
	public BBParameter<int> limiteTime;

	protected override string info => "获取PVE相关副本数据";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		jiBoMapData.value = KiboDuelAPI.GetMapData();
		enemyAIPath.value = KiboDuelAPI.GetMapData().GetBehaviorTree()[0];
		if (Macro.IsKiboDuelSimulator)
		{
			enemyAIPath.value = KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData.GetBehaviourPath();
		}
		selfTowerId.value = KiboDuelAPI.GetSelfTowerId();
		enemyTowerId.value = KiboDuelAPI.GetEnemyTowerId();
		if (selfTowerId.value == 0)
		{
			MJLog.LogError("我方kibo塔的id无法获取");
		}
		if (enemyTowerId.value == 0)
		{
			MJLog.LogError("敌方kibo塔的id无法获取");
		}
		limiteTime.value = KiboDuelAPI.GetMapData().GetTime();
		EndAction();
	}
}
