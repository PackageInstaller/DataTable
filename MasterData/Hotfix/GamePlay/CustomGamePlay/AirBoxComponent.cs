using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class AirBoxComponent : BaseComponent
{
	[DontSerialize]
	private AirBoxComponent_OpenedDynamicAirBoxGroups_OnRepNotify _OnRep_OpenedDynamicAirBoxGroups;

	public bool FixedAirBoxOpened;

	[ValueChangeNotify]
	public VersionList<int> OpenedDynamicAirBoxGroups = new VersionList<int>();

	public VersionList<ForceAirBoxData> ForceAirBoxDataList = new VersionList<ForceAirBoxData>();

	[DontSerialize]
	private HashSet<int> mOpendDynamicAirBoxSet = new HashSet<int>();

	public AirBoxComponent_OpenedDynamicAirBoxGroups_OnRepNotify OnRep_OpenedDynamicAirBoxGroups
	{
		get
		{
			if (_OnRep_OpenedDynamicAirBoxGroups == null)
			{
				_OnRep_OpenedDynamicAirBoxGroups = new AirBoxComponent_OpenedDynamicAirBoxGroups_OnRepNotify();
			}
			return _OnRep_OpenedDynamicAirBoxGroups;
		}
	}

	public bool Has_OnRep_OpenedDynamicAirBoxGroups => _OnRep_OpenedDynamicAirBoxGroups != null;

	public void SetAndSimulateOnRepOpenedDynamicAirBoxGroups(World world, VersionList<int> newValue)
	{
		OnRep_OpenedDynamicAirBoxGroups.SaveOldValueParam(OpenedDynamicAirBoxGroups);
		OnRep_OpenedDynamicAirBoxGroups.SaveNewValueParam(newValue);
		OpenedDynamicAirBoxGroups = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_OpenedDynamicAirBoxGroups);
	}

	protected override void OnPartialReset()
	{
		_OnRep_OpenedDynamicAirBoxGroups?.Reset();
	}

	public bool CheckFixedAirBoxOpened()
	{
		return FixedAirBoxOpened;
	}

	public bool TryOpenFixedAirBox()
	{
		if (FixedAirBoxOpened)
		{
			return false;
		}
		FixedAirBoxOpened = true;
		return true;
	}

	public bool TryCloseFixedAirBox()
	{
		if (!FixedAirBoxOpened)
		{
			return false;
		}
		FixedAirBoxOpened = false;
		return true;
	}

	public bool CheckDynamicAirBoxOpened(int _groupId)
	{
		return mOpendDynamicAirBoxSet.Contains(_groupId);
	}

	public bool TryOpenDynamicAirBox(int _groupId)
	{
		if (!mOpendDynamicAirBoxSet.Add(_groupId))
		{
			return false;
		}
		OpenedDynamicAirBoxGroups.Add(_groupId);
		return true;
	}

	public bool TryCloseDynamicAirBox(int _groupId)
	{
		if (!mOpendDynamicAirBoxSet.Remove(_groupId))
		{
			return false;
		}
		for (int i = 0; i < OpenedDynamicAirBoxGroups.Count; i++)
		{
			if (OpenedDynamicAirBoxGroups.get_Item(i) == _groupId)
			{
				OpenedDynamicAirBoxGroups.RemoveAt(i);
				return true;
			}
		}
		return true;
	}

	public bool TryOpenForceAirBox(int _groupId, List<AirBoxSingleConfig> _configList)
	{
		if (!mOpendDynamicAirBoxSet.Add(_groupId))
		{
			return false;
		}
		OpenedDynamicAirBoxGroups.Add(_groupId);
		foreach (AirBoxSingleConfig _config in _configList)
		{
			ForceAirBoxDataList.Add(CreateForceDataBySingleConfig(_config));
		}
		return true;
	}

	public bool TryOpenForceAirBox(ForceAirBoxData _forceData)
	{
		int groupId = _forceData.GroupId;
		if (!mOpendDynamicAirBoxSet.Add(groupId))
		{
			return false;
		}
		OpenedDynamicAirBoxGroups.Add(groupId);
		ForceAirBoxDataList.Add(_forceData);
		return true;
	}

	public ForceAirBoxData CreateForceDataBySingleConfig(AirBoxSingleConfig _singleConfig)
	{
		return new ForceAirBoxData
		{
			GroupId = _singleConfig.groupID,
			TeamId = _singleConfig.TeamId,
			Position = _singleConfig.position,
			Euler = _singleConfig.euler,
			Scale = _singleConfig.scale,
			DirCenterPos = _singleConfig.dirCenterPos,
			TillingScale = _singleConfig.TillingScale,
			TillingOffset = _singleConfig.TillingOffset,
			PlayerBlockType = _singleConfig.PlayerBlockType,
			MonsterBlockType = _singleConfig.MonsterBlockType,
			EnemyBlockType = _singleConfig.EnemyTeamBlockType,
			ShowEff = _singleConfig.ShowEffect
		};
	}

	public AirBoxSingleConfig CreateSingleConfigByForceData(in ForceAirBoxData _forceData)
	{
		return new AirBoxSingleConfig
		{
			groupID = _forceData.GroupId,
			TeamId = _forceData.TeamId,
			position = _forceData.Position,
			euler = _forceData.Euler,
			scale = _forceData.Scale,
			dirCenterPos = _forceData.DirCenterPos,
			TillingScale = _forceData.TillingScale,
			TillingOffset = _forceData.TillingOffset,
			PlayerBlockType = _forceData.PlayerBlockType,
			MonsterBlockType = _forceData.MonsterBlockType,
			EnemyTeamBlockType = _forceData.EnemyBlockType,
			ShowEffect = _forceData.ShowEff
		};
	}

	public override void OnReset()
	{
		FixedAirBoxOpened = false;
		OpenedDynamicAirBoxGroups.Clear();
		mOpendDynamicAirBoxSet.Clear();
		ForceAirBoxDataList.Clear();
	}
}
