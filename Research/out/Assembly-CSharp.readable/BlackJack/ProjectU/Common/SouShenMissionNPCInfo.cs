using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenMissionNPCInfo
{
	[CompilerGenerated]
	private bool _0024JsA;

	[CompilerGenerated]
	private bool _0024ksA;

	[CompilerGenerated]
	private ConfigDataSouShenMissionRefinerInfo _0024KsA;

	public List<int> UnlockConditions => MissionRefinerConf.UnlockConds;

	public int ID => MissionRefinerConf.ID;

	public bool UnLocked
	{
		[CompilerGenerated]
		get
		{
			return _0024JsA;
		}
		[CompilerGenerated]
		set
		{
			_0024JsA = value;
		}
	}

	public bool Completed
	{
		[CompilerGenerated]
		get
		{
			return _0024ksA;
		}
		[CompilerGenerated]
		set
		{
			_0024ksA = value;
		}
	}

	public ConfigDataSouShenMissionRefinerInfo MissionRefinerConf
	{
		[CompilerGenerated]
		get
		{
			return _0024KsA;
		}
		[CompilerGenerated]
		set
		{
			_0024KsA = value;
		}
	}

	public SouShenMissionNPCInfo(int p1)
	{
		MissionRefinerConf = ConfigDataLoader.Instance.GetConfigDataSouShenMissionRefinerInfo(p1);
		UnLocked = false;
		Completed = false;
	}

	public bool _0024aMb(int p1)
	{
		if (MissionRefinerConf.UnlockConds.Count == 0)
		{
			return false;
		}
		return MissionRefinerConf.UnlockConds.Contains(p1);
	}
}
