using System.Collections.Generic;
using CSnap.Core;

namespace GamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class DropItemShowDataComponent : BaseComponent
{
	[DontSerialize]
	private DropItemShowDataComponent_ShowInHUDEntities_OnRepNotify _OnRep_ShowInHUDEntities;

	[DontSerialize]
	private DropItemShowDataComponent_FollowEntityID_OnRepNotify _OnRep_FollowEntityID;

	public DropItemChangeData DropItemChangeData;

	[ValueChangeNotify]
	public VersionList<uint> ShowInHUDEntities = new VersionList<uint>();

	[ValueChangeNotify]
	public uint FollowEntityID;

	[DontSerialize]
	public HashSet<uint> curNeedToShow = new HashSet<uint>();

	[DontSerialize]
	public List<int> pickUpParam = new List<int>();

	public int DropItemID;

	public DropItemShowDataComponent_ShowInHUDEntities_OnRepNotify OnRep_ShowInHUDEntities
	{
		get
		{
			if (_OnRep_ShowInHUDEntities == null)
			{
				_OnRep_ShowInHUDEntities = new DropItemShowDataComponent_ShowInHUDEntities_OnRepNotify();
			}
			return _OnRep_ShowInHUDEntities;
		}
	}

	public bool Has_OnRep_ShowInHUDEntities => _OnRep_ShowInHUDEntities != null;

	public DropItemShowDataComponent_FollowEntityID_OnRepNotify OnRep_FollowEntityID
	{
		get
		{
			if (_OnRep_FollowEntityID == null)
			{
				_OnRep_FollowEntityID = new DropItemShowDataComponent_FollowEntityID_OnRepNotify();
			}
			return _OnRep_FollowEntityID;
		}
	}

	public bool Has_OnRep_FollowEntityID => _OnRep_FollowEntityID != null;

	public void SetAndSimulateOnRepShowInHUDEntities(World world, VersionList<uint> newValue)
	{
		OnRep_ShowInHUDEntities.SaveOldValueParam(ShowInHUDEntities);
		OnRep_ShowInHUDEntities.SaveNewValueParam(newValue);
		ShowInHUDEntities = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_ShowInHUDEntities);
	}

	public void SetAndSimulateOnRepFollowEntityID(World world, uint newValue)
	{
		OnRep_FollowEntityID.SaveOldValueParam(FollowEntityID);
		OnRep_FollowEntityID.SaveNewValueParam(newValue);
		FollowEntityID = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_FollowEntityID);
	}

	protected override void OnPartialReset()
	{
		_OnRep_ShowInHUDEntities?.Reset();
		_OnRep_FollowEntityID?.Reset();
	}

	public override void OnReset()
	{
		DropItemChangeData = default;
		ShowInHUDEntities.Clear();
		curNeedToShow.Clear();
		pickUpParam.Clear();
		FollowEntityID = 0u;
		DropItemID = 0;
	}
}
