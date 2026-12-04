using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerCurrencyComponent : BaseComponent
{
	public int LastAddCurrencyNum;

	public int TotalCurrencyNum;

	public override void OnReset()
	{
		LastAddCurrencyNum = 0;
		TotalCurrencyNum = 0;
	}
}
