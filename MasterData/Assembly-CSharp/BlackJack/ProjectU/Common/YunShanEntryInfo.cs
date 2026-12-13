using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEntryInfo
{
	[CompilerGenerated]
	private int _0024gvA;

	[CompilerGenerated]
	private int _0024GvA;

	[CompilerGenerated]
	private int _0024hvA;

	[CompilerGenerated]
	private int _0024HvA;

	public HashSet<int> ReceivedRewardAreas = new HashSet<int>();

	public Dictionary<int, YunShanActorInfo> Actors = new Dictionary<int, YunShanActorInfo>();

	public Dictionary<int, YunShanGuardInfo> Guards = new Dictionary<int, YunShanGuardInfo>();

	public HashSet<int> FinishedEvents = new HashSet<int>();

	public HashSet<int> FinishedRepeats = new HashSet<int>();

	public YunShanRefineDemonInfo RefineDemonInfo = new YunShanRefineDemonInfo();

	public YunShanClientData ClientData = new YunShanClientData();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024gvA;
		}
		[CompilerGenerated]
		set
		{
			_0024gvA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024GvA;
		}
		[CompilerGenerated]
		set
		{
			_0024GvA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024hvA;
		}
		[CompilerGenerated]
		set
		{
			_0024hvA = value;
		}
	}

	public int InstanceGeneratorId
	{
		[CompilerGenerated]
		get
		{
			return _0024HvA;
		}
		[CompilerGenerated]
		set
		{
			_0024HvA = value;
		}
	}

	public void _0024Qnb()
	{
		foreach (YunShanActorInfo value2 in Actors.Values)
		{
			foreach (int item in value2._0024snb())
			{
				if (Guards.TryGetValue(item, out var value))
				{
					value.CharId = value2.CharId;
				}
			}
		}
	}

	public bool _0024rnb(int _1)
	{
		if (Guards.Count >= 2000)
		{
			return false;
		}
		InstanceGeneratorId++;
		YunShanGuardInfo yunShanGuardInfo = new YunShanGuardInfo();
		yunShanGuardInfo.InstanceId = InstanceGeneratorId;
		yunShanGuardInfo.ItemId = _1;
		Guards.Add(yunShanGuardInfo.InstanceId, yunShanGuardInfo);
		return true;
	}
}
