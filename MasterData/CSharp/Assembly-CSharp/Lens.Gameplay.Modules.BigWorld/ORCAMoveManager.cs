using System.Collections.Generic;
using Lens.Framework.Core;
using RVOFix;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ORCAMoveManager : Singleton<ORCAMoveManager>
{
	private List<EntityHandle> agents = new List<EntityHandle>(300);

	private Simulator _simulator;

	public override void Initialize(Options options = null)
	{
	}

	public override void Start()
	{
		_simulator = Simulator.Instance;
		Simulator.Instance.setAgentDefaults(10, 10, 1, 1, MyFloat.Half, 40, new RVOFix.Vector2(0, 0));
	}

	public override void ExitGame()
	{
		base.ExitGame();
		ClearAgents();
		ClearObstacles();
	}

	public override void Update()
	{
		if (!Macro.openRVO)
		{
			return;
		}
		Simulator.Instance.setTimeStep(TimeManager.globalDeltaTime);
		for (int i = 0; i < agents.Count; i++)
		{
			Entity entity = agents.get_Item(i).entity;
			if (entity.data.active)
			{
				entity.handler.checkMoveTarget?.Invoke();
			}
		}
		for (int j = 0; j < agents.Count; j++)
		{
			Entity entity2 = agents.get_Item(j).entity;
			if (entity2.data.active)
			{
				entity2.handler.setPreVelocityHandler?.Invoke();
			}
		}
		Simulator.Instance.doStep();
		for (int k = 0; k < agents.Count; k++)
		{
			Entity entity3 = agents.get_Item(k).entity;
			if (entity3.data.active)
			{
				entity3.handler.moveHandler?.Invoke();
			}
		}
	}

	public static void AddAirWallObstacle(List<Vector3> blueVertices, List<Vector3> redVertices, Vector3 blueEndPoint, Vector3 redEndPoint)
	{
	}

	public static void AddAgent(EntityHandle agent)
	{
		if (!Singleton<ORCAMoveManager>.p_instance.agents.Contains(agent))
		{
			RVOFix.Vector2 position = new RVOFix.Vector2(agent.entity.data.transform.position.x, agent.entity.data.transform.position.z);
			int num = Simulator.Instance.addAgent(position);
			agent.entity.data.SetRvoId(num);
			AliveEntity entity = agent.GetEntity<AliveEntity>();
			float num2 = entity.characterMovement.radius + 0.1415926f;
			if (agent.entity.data.entityType != EEntityType.Hero && agent.entity.data.entityType != EEntityType.Mount)
			{
				Simulator.Instance.setAgentRadius(num, num2);
				float runBattleSpeed = entity.data.aliveProperty.runBattleSpeed;
				Simulator.Instance.setAgentMaxSpeed(num, (runBattleSpeed < 0f) ? 1f : runBattleSpeed);
				Singleton<ORCAMoveManager>.p_instance.agents.Add(agent);
				Simulator.Instance.setAgentMass(num, 1);
				SetAgentEnable(num, enable: true);
			}
		}
	}

	public static void SetAgentRadius(EntityHandle agent, MyFloat radius)
	{
		Simulator.Instance.setAgentRadius(agent.entity.data.rvoId, radius);
	}

	public static MyFloat GetAgentRadius(EntityHandle agent)
	{
		return Simulator.Instance.getAgentRadius(agent.entity.data.rvoId);
	}

	public static void SetAgentEnable(EntityHandle agent, bool enable)
	{
		Simulator.Instance.SetAgentEnable(agent.entity.data.rvoId, enable);
	}

	public static void SetAgentEnable(int rvoId, bool enable)
	{
		if (rvoId >= 0)
		{
			Simulator.Instance.SetAgentEnable(rvoId, enable);
		}
	}

	public static void AddAgent(EntityHandle agent, bool useRadius)
	{
		Singleton<ORCAMoveManager>.p_instance.agents.Add(agent);
		Simulator.Instance.setAgentRadius(agent.entity.data.rvoId, agent.entity.data.collisionProperty.rvoRadius);
		agent.entity.data.SetIsOpenORCA(value: true);
	}

	public static void RemoveAgent(EntityHandle agent)
	{
		Singleton<ORCAMoveManager>.p_instance.agents.Remove(agent);
		Simulator.Instance.RemoveAgent(agent.entity.data.rvoId);
		agent.entity.data.SetIsOpenORCA(value: false);
	}

	public static void ClearAgents()
	{
		Singleton<ORCAMoveManager>.p_instance.agents.Clear();
		Simulator.Instance.ClearAllAgents();
	}

	public static void ClearObstacles()
	{
		Simulator.Instance.ClearAllObstacles();
	}

	public override void Dispose()
	{
		Simulator.Instance.Dispose();
		_simulator = null;
		base.Dispose();
	}
}
