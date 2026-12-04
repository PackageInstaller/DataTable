using CSnap.Core;

namespace CustomGamePlay;

[DontSerialize]
public class BaseCombatActorComponent : BaseComponent
{
	[DontSerialize]
	public CombatActor BaseCombatActor;

	public override void OnReset()
	{
		BaseCombatActor = null;
	}
}
