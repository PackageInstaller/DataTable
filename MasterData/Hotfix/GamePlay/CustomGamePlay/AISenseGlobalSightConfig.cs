using System;

namespace CustomGamePlay;

[Serializable]
public class AISenseGlobalSightConfig : AISenseConfig
{
	public AISenseGlobalSightConfig()
	{
		SourceType = PerceptionSourceType.kGlobalSenseSight;
		MaxAge = float.MaxValue;
	}

	public override bool CloneTo(AISenseConfig to)
	{
		base.CloneTo(to);
		return true;
	}
}
