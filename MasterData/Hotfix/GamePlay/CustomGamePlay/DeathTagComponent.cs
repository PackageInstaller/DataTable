using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class DeathTagComponent : BaseComponent
{
	[DontSerialize]
	private DeathTagComponent_CurDead_OnRepNotify _OnRep_CurDead;

	[ValueChangeNotify]
	public int CurDead;

	public FKillNotifyInfo killInfo;

	public DeathTagComponent_CurDead_OnRepNotify OnRep_CurDead
	{
		get
		{
			if (_OnRep_CurDead == null)
			{
				_OnRep_CurDead = new DeathTagComponent_CurDead_OnRepNotify();
			}
			return _OnRep_CurDead;
		}
	}

	public bool Has_OnRep_CurDead => _OnRep_CurDead != null;

	public void SetAndSimulateOnRepCurDead(World world, int newValue)
	{
		OnRep_CurDead.SaveOldValueParam(CurDead);
		OnRep_CurDead.SaveNewValueParam(newValue);
		CurDead = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurDead);
	}

	protected override void OnPartialReset()
	{
		_OnRep_CurDead?.Reset();
	}

	public override void OnReset()
	{
		CurDead = 0;
	}
}
