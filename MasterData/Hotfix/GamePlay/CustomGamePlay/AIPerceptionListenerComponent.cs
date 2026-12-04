using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AIPerceptionListenerComponent : BaseComponent
{
	public PerceptionSourceType SourceType;

	public bool HasGlobalSense()
	{
		return (SourceType & PerceptionSourceType.kGlobalSenseSight) > PerceptionSourceType.kSenseNone;
	}

	public override void OnReset()
	{
		SourceType = PerceptionSourceType.kSenseNone;
	}
}
