using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("显示/隐藏 脱战空气墙", 0)]
[Category("世界/通用/战斗")]
[Description("输入空气墙 Entity")]
public class SetAirWallActive : WorldFlowNode
{
	private FlowOutput m_Show;

	private FlowOutput m_Hide;

	private FlowOutput m_OnForceOut;

	private ValueInput<int> m_airWallEntityId;

	private ValueOutput<bool> m_IsActiveOutput;

	private bool isActive;

	public override string name => "显示/隐藏 脱战空气墙";

	protected override void RegisterPorts()
	{
		AddFlowInput("Show AirWall", ShowAirWall);
		AddFlowInput("Hide AirWall", HideAirWall);
		m_Show = AddFlowOutput("Show");
		m_Hide = AddFlowOutput("Hide");
		m_airWallEntityId = AddValueInput<int>("AirWall Entity Id");
		m_IsActiveOutput = AddValueOutput("是否显示中", () => isActive);
		AddValueOutput("显示/隐藏", () => isActive);
		m_OnForceOut = AddFlowOutput("空气墙脱战时");
	}

	protected override void OnStop()
	{
		isActive = false;
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.BattleStateChange, OnBattleStateChange);
	}

	private void ShowAirWall(Flow f)
	{
		SetAirWall(active: true);
		m_Show.Call(f);
	}

	private void HideAirWall(Flow f)
	{
		SetAirWall(active: false);
		m_Hide.Call(f);
	}

	private void SetAirWall(bool active)
	{
		int value = m_airWallEntityId.GetValue();
		EntityHandle entityHandle = EntityManager.GetEntity(value);
		if (entityHandle == null || entityHandle.entity == null)
		{
			return;
		}
		AzurWorld.visbleMgr.SetEntityVisible(active, value, EEntityHideSource.Common);
		if (active)
		{
			entityHandle.entity.Transmit(ETransmitType.StartCheckLeaveWall, null);
			if (!isActive)
			{
				EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.BattleStateChange, OnBattleStateChange);
			}
		}
		else
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit.node != null)
			{
				playableUnit.node.CancelAutoEnterBattle();
			}
			else
			{
				MJLog.LogError("playableUnit is null!");
			}
			if (isActive)
			{
				EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.BattleStateChange, OnBattleStateChange);
			}
		}
		isActive = active;
	}

	private void OnBattleStateChange(EBattleEvents battleEvent, VarList args)
	{
		if (isActive && args.GetInt(1) == 3)
		{
			SetAirWall(active: false);
			m_OnForceOut.Call(default);
		}
	}
}
