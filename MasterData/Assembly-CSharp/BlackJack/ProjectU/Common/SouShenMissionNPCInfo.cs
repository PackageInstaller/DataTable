using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenMissionNPCInfo
{
	[CompilerGenerated]
	private bool _0024grA;

	[CompilerGenerated]
	private bool _0024GrA;

	[CompilerGenerated]
	private ConfigDataSouShenMissionRefinerInfo _0024hrA;

	public List<int> UnlockConditions => MissionRefinerConf.UnlockConds;

	public int ID => MissionRefinerConf.ID;

	public bool UnLocked
	{
		[CompilerGenerated]
		get
		{
			return _0024grA;
		}
		[CompilerGenerated]
		set
		{
			_0024grA = value;
		}
	}

	public bool Completed
	{
		[CompilerGenerated]
		get
		{
			return _0024GrA;
		}
		[CompilerGenerated]
		set
		{
			_0024GrA = value;
		}
	}

	public ConfigDataSouShenMissionRefinerInfo MissionRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024hrA;
		}
		[CompilerGenerated]
		set
		{
			_0024hrA = value;
		}
	}

	public SouShenMissionNPCInfo(int _1)
	{
		MissionRefinerConf = ConfigDataLoader.Instance.GetConfigDataSouShenMissionRefinerInfo(_1);
		UnLocked = false;
		Completed = false;
	}

	public bool _0024QLb(int _1)
	{
		if (MissionRefinerConf.UnlockConds.Count == 0)
		{
			return false;
		}
		return MissionRefinerConf.UnlockConds.Contains(_1);
	}
}
