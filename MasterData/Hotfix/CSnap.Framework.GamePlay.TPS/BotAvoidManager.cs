using CSnap.Core;
using UnityEngine;

public class BotAvoidManager : MonoSingleton<BotAvoidManager>
{
	public bool OpenRepulsion = true;

	public float repulsionDistance = 3f;

	public float repulsionForce = 8f;

	public float distanceInfluence = 0.5f;

	public float angleInfluence = 0.5f;

	public float smoothFactor = 0.4f;

	public float maxRepulsionWeight = 0.3f;

	protected override void Init()
	{
		BotAvoidConfig botAvoidConfig = Resources.Load<BotAvoidConfig>("AI/BotAvoidConfig");
		if (botAvoidConfig != null)
		{
			OpenRepulsion = botAvoidConfig.OpenRepulsion;
			repulsionDistance = botAvoidConfig.repulsionDistance;
			repulsionForce = botAvoidConfig.repulsionForce;
			distanceInfluence = botAvoidConfig.distanceInfluence;
			angleInfluence = botAvoidConfig.angleInfluence;
			smoothFactor = botAvoidConfig.smoothFactor;
			maxRepulsionWeight = botAvoidConfig.maxRepulsionWeight;
		}
	}

	protected override void Dispose()
	{
	}
}
