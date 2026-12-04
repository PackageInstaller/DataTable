using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导单机创建怪物", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_SpawnMonster : Flow_Guide_Action_UIBase
{
	[Header("怪物静态配置Id")]
	public int monsterId;

	[Header("怪物创建坐标")]
	public float3 monsterPos;

	[Header("怪物朝向")]
	public float3 monsterRotation;

	[Header("怪物感官")]
	public PerceptionSourceType type;

	[Header("怪物巡逻线")]
	public int patrolSplineIndex;

	public override string name
	{
		get
		{
			if (string.IsNullOrEmpty(TargetEventName))
			{
				return $"引导单机创建怪物 \n 怪物id{monsterId} 怪物坐标{monsterPos}";
			}
			return $"引导单机创建怪物 \n 怪物id{monsterId} 怪物坐标{monsterPos}\nEventName:{TargetEventName}";
		}
	}

	public override void Invoke()
	{
		EntitySpawnUtil.SpawnStandaloneMonsterEntity(MonoSingleton<UIViewManager>.Instance.GetWorld(), new MonsterSpawnInfo
		{
			SpawnEventName = TargetEventName,
			PatrolSplineIndex = patrolSplineIndex,
			MonsterInstanceId = monsterId,
			SpawnPos = monsterPos,
			SpawnRot = monsterRotation,
			isStandaloneMonster = true,
			PerceptionType = type
		});
	}
}
