using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class GameFaceTipsDataComponent : BaseComponent
{
	[DontSerialize]
	private GameFaceTipsDataComponent_TipsList_OnRepNotify _OnRep_TipsList;

	[ValueChangeNotify]
	public VersionList<uint> TipsList = new VersionList<uint>();

	public GameFaceTipsDataComponent_TipsList_OnRepNotify OnRep_TipsList
	{
		get
		{
			if (_OnRep_TipsList == null)
			{
				_OnRep_TipsList = new GameFaceTipsDataComponent_TipsList_OnRepNotify();
			}
			return _OnRep_TipsList;
		}
	}

	public bool Has_OnRep_TipsList => _OnRep_TipsList != null;

	public void SetAndSimulateOnRepTipsList(World world, VersionList<uint> newValue)
	{
		OnRep_TipsList.SaveOldValueParam(TipsList);
		OnRep_TipsList.SaveNewValueParam(newValue);
		TipsList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_TipsList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_TipsList?.Reset();
	}

	public override void OnReset()
	{
		TipsList.Clear();
	}
}
