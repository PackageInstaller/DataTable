using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建战场空气墙")]
[Name("创建战场空气墙", 0)]
public class CreateBattleFieldWall : ActionTask
{
	private EntityHandle m_battleFieldEntity;

	[Name("(set)空气墙", 0)]
	public BBParameter<GameObject> boradWallGo;

	[Name("(set)静态地块id", 0)]
	public BBParameter<int> boradStaticColliderId;

	protected override string info => "创建战场空气墙 同时会规整当前战场的地面状态";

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
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		if (battleFieldEntity.data.fieldRadius == 0f)
		{
			EndAction();
			return;
		}
		using (LeaveWallTransmitArgs leaveWallTransmitArgs = ClassManager.Get<LeaveWallTransmitArgs>())
		{
			leaveWallTransmitArgs.radius = battleFieldEntity.data.fieldRadius;
			leaveWallTransmitArgs.centerPos = battleFieldEntity.data.centerPos;
			leaveWallTransmitArgs.leaveWallType = ELeaveWallType.Circle;
			battleFieldEntity.Transmit(ETransmitType.CreateLeaveWall, leaveWallTransmitArgs);
		}
		battleFieldEntity.Transmit(ETransmitType.ReCheckPlayerInAirWall, null);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
