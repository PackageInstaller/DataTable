using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenMissionNPCInfo
{
	[CompilerGenerated]
	private bool _0024QRA;

	[CompilerGenerated]
	private bool _0024rRA;

	[CompilerGenerated]
	private ConfigDataSouShenMissionRefinerInfo _0024RRA;

	public List<int> UnlockConditions => MissionRefinerConf.UnlockConds;

	public int ID => MissionRefinerConf.ID;

	public bool UnLocked
	{
		[CompilerGenerated]
		get
		{
			return _0024QRA;
		}
		[CompilerGenerated]
		set
		{
			_0024QRA = value;
		}
	}

	public bool Completed
	{
		[CompilerGenerated]
		get
		{
			return _0024rRA;
		}
		[CompilerGenerated]
		set
		{
			_0024rRA = value;
		}
	}

	public ConfigDataSouShenMissionRefinerInfo MissionRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024RRA;
		}
		[CompilerGenerated]
		set
		{
			_0024RRA = value;
		}
	}

	public SouShenMissionNPCInfo(int _1)
	{
		MissionRefinerConf = ConfigDataLoader.Instance.GetConfigDataSouShenMissionRefinerInfo(_1);
		UnLocked = false;
		Completed = false;
	}

	public bool _0024uLb(int _1)
	{
		if (MissionRefinerConf.UnlockConds.Count == 0)
		{
			return false;
		}
		return MissionRefinerConf.UnlockConds.Contains(_1);
	}
}
