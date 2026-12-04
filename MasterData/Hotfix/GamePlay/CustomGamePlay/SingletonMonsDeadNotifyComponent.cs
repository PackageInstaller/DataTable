using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.AutoResetAfterSend)]
public class SingletonMonsDeadNotifyComponent : BaseComponent
{
	[DontSerialize]
	private SingletonMonsDeadNotifyComponent_KillNotifyInfos_OnRepNotify _OnRep_KillNotifyInfos;

	[ValueChangeNotify]
	public VersionList<FKillNotifyInfo> KillNotifyInfos = new VersionList<FKillNotifyInfo>();

	public SingletonMonsDeadNotifyComponent_KillNotifyInfos_OnRepNotify OnRep_KillNotifyInfos
	{
		get
		{
			if (_OnRep_KillNotifyInfos == null)
			{
				_OnRep_KillNotifyInfos = new SingletonMonsDeadNotifyComponent_KillNotifyInfos_OnRepNotify();
			}
			return _OnRep_KillNotifyInfos;
		}
	}

	public bool Has_OnRep_KillNotifyInfos => _OnRep_KillNotifyInfos != null;

	public void SetAndSimulateOnRepKillNotifyInfos(World world, VersionList<FKillNotifyInfo> newValue)
	{
		OnRep_KillNotifyInfos.SaveOldValueParam(KillNotifyInfos);
		OnRep_KillNotifyInfos.SaveNewValueParam(newValue);
		KillNotifyInfos = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_KillNotifyInfos);
	}

	protected override void OnPartialReset()
	{
		_OnRep_KillNotifyInfos?.Reset();
	}

	public override void OnReset()
	{
		KillNotifyInfos.Clear();
	}
}
