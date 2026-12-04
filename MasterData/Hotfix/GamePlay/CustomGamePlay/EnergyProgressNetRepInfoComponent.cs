using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class EnergyProgressNetRepInfoComponent : BaseComponent
{
	[DontSerialize]
	private EnergyProgressNetRepInfoComponent_NetRepInfos_OnRepNotify _OnRep_NetRepInfos;

	[ValueChangeNotify]
	public VersionList<FEnergyProgressNetRepInfo> NetRepInfos = new VersionList<FEnergyProgressNetRepInfo>();

	[DontSerialize]
	public VersionList<FEnergyProgressNetRepInfo> LastNetRepInfos = new VersionList<FEnergyProgressNetRepInfo>();

	public int Version;

	public EnergyProgressNetRepInfoComponent_NetRepInfos_OnRepNotify OnRep_NetRepInfos
	{
		get
		{
			if (_OnRep_NetRepInfos == null)
			{
				_OnRep_NetRepInfos = new EnergyProgressNetRepInfoComponent_NetRepInfos_OnRepNotify();
			}
			return _OnRep_NetRepInfos;
		}
	}

	public bool Has_OnRep_NetRepInfos => _OnRep_NetRepInfos != null;

	public void SetAndSimulateOnRepNetRepInfos(World world, VersionList<FEnergyProgressNetRepInfo> newValue)
	{
		OnRep_NetRepInfos.SaveOldValueParam(NetRepInfos);
		OnRep_NetRepInfos.SaveNewValueParam(newValue);
		NetRepInfos = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_NetRepInfos);
	}

	protected override void OnPartialReset()
	{
		_OnRep_NetRepInfos?.Reset();
	}

	public override void OnReset()
	{
		NetRepInfos.Clear();
		LastNetRepInfos.Clear();
	}
}
