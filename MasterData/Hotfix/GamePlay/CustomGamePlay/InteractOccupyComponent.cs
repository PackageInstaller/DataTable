using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class InteractOccupyComponent : BaseComponent
{
	public int OccupiedTeamId = -1;

	public int CurOccupyingTeam = -1;

	public VersionList<int> OccupyConfig = new VersionList<int>();

	public int RemainTeamId = -1;

	public int RemainValue;

	public float LastChangeTime = -1f;

	public int FrameChangeFix;

	[DontSerialize]
	public float RuntimeValue;

	public void SetConfig(List<int> _config)
	{
		OccupyConfig.Clear();
		if (_config != null)
		{
			OccupyConfig.AddRange(_config);
		}
	}

	public bool CheckConfigCanAutoBack()
	{
		if (OccupyConfig != null)
		{
			return 1 == OccupyConfig.get_Item(1);
		}
		return false;
	}

	public int GetConfigMaxCount()
	{
		if (OccupyConfig != null)
		{
			return OccupyConfig.get_Item(2);
		}
		return int.MaxValue;
	}

	public int GetConfigChangeSpd()
	{
		if (OccupyConfig != null)
		{
			return OccupyConfig.get_Item(3);
		}
		return 0;
	}

	public int GetConfigOccupiedStateId()
	{
		if (OccupyConfig != null)
		{
			return OccupyConfig.get_Item(4);
		}
		return 0;
	}

	public bool CheckOccupiedClear()
	{
		if (OccupyConfig != null)
		{
			return OccupyConfig.get_Item(5) == 1;
		}
		return true;
	}

	public void ClearRemainData()
	{
		RemainTeamId = -1;
		RemainValue = 0;
		LastChangeTime = -1f;
	}

	public override void OnReset()
	{
		CurOccupyingTeam = -1;
		OccupiedTeamId = -1;
		FrameChangeFix = 0;
		OccupyConfig.Clear();
		ClearRemainData();
		RuntimeValue = 0f;
	}
}
