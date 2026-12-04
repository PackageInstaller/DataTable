using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导操作空气墙", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_AirWall : Flow_Guide_Action_UIBase
{
	[Header("空气墙id")]
	public int groupId;

	[Header("是否激活")]
	public bool active;

	[Header("是否激活特效")]
	public bool activeEffect = true;

	[Header("空气墙坐标")]
	public float3 Position;

	[Header("空气墙旋转")]
	public float3 Rotation;

	[Header("空气墙大小")]
	public float3 Scale;

	public override string name
	{
		get
		{
			if (active)
			{
				return "引导空气墙激活";
			}
			return "引导空气墙关闭";
		}
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			(world.GetService<IAirBoxService>("AirBoxService") as ClientAirBoxService)?.DeSpawnSingleAirBoxByFlow(world, groupId);
		}
	}

	public override void Invoke()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!(world.GetService<IAirBoxService>("AirBoxService") is ClientAirBoxService clientAirBoxService))
		{
			LogError("[引导][GuideFlowLog] AirBoxService empty");
		}
		else if (active)
		{
			AirBoxSingleConfig singleConfig = new AirBoxSingleConfig
			{
				name = "StandLone_Box",
				position = Position,
				euler = Rotation,
				scale = Scale,
				PlayerBlockType = AirBoxBlockType.BothBlock,
				MonsterBlockType = AirBoxBlockType.BothBlock,
				EnemyTeamBlockType = AirBoxBlockType.BothBlock,
				ShowEffect = activeEffect,
				TillingScale = new float2(Scale.x, Scale.z),
				TeamId = -1,
				groupID = groupId
			};
			clientAirBoxService.SpawnSingleAirBoxByFlow(world, singleConfig);
		}
		else
		{
			clientAirBoxService.DeSpawnSingleAirBoxByFlow(world, groupId);
		}
	}
}
