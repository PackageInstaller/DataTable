using System;

namespace CustomGamePlay;

[Serializable]
public class AIDispatchConfig
{
	public float ThreatValue = 10f;

	public float AbsoluteFieldRadius = 5f;

	public void CloneTo(AIDispatchConfig dispatchConfig)
	{
		dispatchConfig.ThreatValue = ThreatValue;
		dispatchConfig.AbsoluteFieldRadius = AbsoluteFieldRadius;
	}
}
