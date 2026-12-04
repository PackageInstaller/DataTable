using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AIPerceptionSourceComponent : BaseComponent
{
	public PerceptionSourceType SourceType;

	public override void OnReset()
	{
		SourceType = PerceptionSourceType.kSenseNone;
		_ = AIUtility.OpenAISensesDebug;
	}
}
