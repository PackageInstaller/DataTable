using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("生成可脱战的空气墙 Entity", 0)]
[Category("世界/通用/战斗")]
[Description("输入空气墙 Entity")]
public class CreateAirWallEntity : WorldFlowNode
{
	private FlowOutput m_out;

	private ValueInput<int> m_airWallEntityId;

	private ValueInput<bool> m_showAirWallEffect;

	private ValueInput<float> m_airWallRadius;

	public override string name => "生成可脱战的空气墙 Entity";

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_out = AddFlowOutput("Out");
		m_airWallEntityId = AddValueInput<int>("AirWall Entity Id");
		m_showAirWallEffect = AddValueInput<bool>("Show AirWall Effect");
		m_airWallRadius = AddValueInput<float>("AirWall Radius");
		AddValueOutput("AirWall Entity", () => m_airWallEntityId.GetValue());
	}

	private void OnInput(Flow f)
	{
		int value = m_airWallEntityId.GetValue();
		EntityHandle entityHandle = EntityManager.GetEntity(value);
		if (entityHandle != null && entityHandle.entity != null)
		{
			AirWallSystem system = entityHandle.entity.GetSystem<AirWallSystem>();
			if (system == null)
			{
				system = ClassManager.Get<AirWallSystem>();
				entityHandle.entity.AddSystem(system);
			}
			using (LeaveWallTransmitArgs leaveWallTransmitArgs = ClassManager.Get<LeaveWallTransmitArgs>())
			{
				leaveWallTransmitArgs.radius = m_airWallRadius.value;
				leaveWallTransmitArgs.centerPos = entityHandle.entity.transform.position;
				leaveWallTransmitArgs.disableEffect = m_showAirWallEffect.value;
				leaveWallTransmitArgs.setParentToEntity = true;
				entityHandle.entity.Transmit(ETransmitType.CreateLeaveWall, leaveWallTransmitArgs);
			}
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit.node != null)
			{
				playableUnit.node.autoEnterBattleAfterAllEnemyCreated = true;
			}
		}
		else
		{
			MJLog.LogError(StringTool.Format("Entity {0} Not Found!", value));
		}
		m_out.Call(f);
	}
}
