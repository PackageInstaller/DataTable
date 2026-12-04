using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerBDDataComponent : BaseComponent, IClearOnStageChange
{
	[DontSerialize]
	private PlayerBDDataComponent_RoleBDGrooveList_OnRepNotify _OnRep_RoleBDGrooveList;

	[DontSerialize]
	private PlayerBDDataComponent_BDGrooveList_OnRepNotify _OnRep_BDGrooveList;

	[DontSerialize]
	public int TotalCommonBDSlotNum;

	[DontSerialize]
	public int UnlockNum;

	public int BDLevel;

	[ValueChangeNotify]
	public VersionList<int> RoleBDGrooveList = new VersionList<int>();

	[ValueChangeNotify]
	public VersionList<int> BDGrooveList = new VersionList<int>();

	[DontSerialize]
	public Dictionary<int, float> BDGrooveTimestampDic = new Dictionary<int, float>();

	[DontSerialize]
	public Dictionary<int, float> BDGrooveTimeDic = new Dictionary<int, float>();

	[DontSerialize]
	public Dictionary<int, List<int>> BDLibrary;

	public PlayerBDDataComponent_RoleBDGrooveList_OnRepNotify OnRep_RoleBDGrooveList
	{
		get
		{
			if (_OnRep_RoleBDGrooveList == null)
			{
				_OnRep_RoleBDGrooveList = new PlayerBDDataComponent_RoleBDGrooveList_OnRepNotify();
			}
			return _OnRep_RoleBDGrooveList;
		}
	}

	public bool Has_OnRep_RoleBDGrooveList => _OnRep_RoleBDGrooveList != null;

	public PlayerBDDataComponent_BDGrooveList_OnRepNotify OnRep_BDGrooveList
	{
		get
		{
			if (_OnRep_BDGrooveList == null)
			{
				_OnRep_BDGrooveList = new PlayerBDDataComponent_BDGrooveList_OnRepNotify();
			}
			return _OnRep_BDGrooveList;
		}
	}

	public bool Has_OnRep_BDGrooveList => _OnRep_BDGrooveList != null;

	public void SetAndSimulateOnRepRoleBDGrooveList(World world, VersionList<int> newValue)
	{
		OnRep_RoleBDGrooveList.SaveOldValueParam(RoleBDGrooveList);
		OnRep_RoleBDGrooveList.SaveNewValueParam(newValue);
		RoleBDGrooveList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_RoleBDGrooveList);
	}

	public void SetAndSimulateOnRepBDGrooveList(World world, VersionList<int> newValue)
	{
		OnRep_BDGrooveList.SaveOldValueParam(BDGrooveList);
		OnRep_BDGrooveList.SaveNewValueParam(newValue);
		BDGrooveList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_BDGrooveList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_RoleBDGrooveList?.Reset();
		_OnRep_BDGrooveList?.Reset();
	}

	public void ClearOnStageChange()
	{
	}

	public void ClearOnPOIChange()
	{
	}

	public override void OnReset()
	{
		UnlockNum = 0;
		BDLevel = 0;
		BDGrooveList?.Reset();
		RoleBDGrooveList?.Reset();
		BDGrooveTimestampDic.Clear();
		BDGrooveTimeDic.Clear();
		if (BDLibrary == null)
		{
			return;
		}
		foreach (List<int> value in BDLibrary.Values)
		{
			if (value != null)
			{
				CollectionPool<List<int>, int>.Release(value);
			}
		}
		BDLibrary.Clear();
	}
}
