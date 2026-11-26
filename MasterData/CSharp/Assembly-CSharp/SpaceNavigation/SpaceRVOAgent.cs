using SpaceNavigation.Algorithm.RVO2;
using UnityEngine;

namespace SpaceNavigation;

public class SpaceRVOAgent : MonoBehaviour
{
	public float maxSpeed = 1f;

	public float neighborDist = 10f;

	public int maxNeighbors = 10;

	public float timeHorizon = 2f;

	public float radius = 1f;

	public Agent Agent { get; private set; }

	public Vector3 Velocity => Agent.Velocity;

	public Vector3 Position => Agent.Position;

	private void UpdateAgent()
	{
		Agent.MaxSpeed = maxSpeed;
		Agent.NeighborDist = neighborDist;
		Agent.MaxNeighbors = maxNeighbors;
		Agent.TimeHorizon = timeHorizon;
		Agent.Radius = radius;
	}

	private void OnEnable()
	{
		Agent = SpaceRVO.Instance.AddAgent(transform.position, neighborDist, maxNeighbors, timeHorizon, radius, maxSpeed, Vector3.zero);
	}

	private void OnDisable()
	{
		SpaceRVO.Instance.RemoveAgent(Agent.Id);
	}

	public void SetTarget(Vector3 target, float speed, float maxSpeed)
	{
		Vector3 vector = target - transform.position;
		if (vector.magnitude < 0.1f)
		{
			Agent.PrefVelocity = Vector3.zero;
		}
		else
		{
			Agent.PrefVelocity = vector.normalized * speed;
		}
		this.maxSpeed = maxSpeed;
		UpdateAgent();
	}

	public void SetTargetByPrefVelocity(Vector3 prefVelocity)
	{
		Agent.PrefVelocity = prefVelocity;
		UpdateAgent();
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(transform.position, radius);
	}
}
