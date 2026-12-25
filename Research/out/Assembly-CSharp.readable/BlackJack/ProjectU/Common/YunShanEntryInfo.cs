using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEntryInfo
{
	[CompilerGenerated]
	private int _0024SxA;

	[CompilerGenerated]
	private int _0024txA;

	[CompilerGenerated]
	private int _0024TxA;

	[CompilerGenerated]
	private int _0024uxA;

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
			return _0024SxA;
		}
		[CompilerGenerated]
		set
		{
			_0024SxA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024txA;
		}
		[CompilerGenerated]
		set
		{
			_0024txA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024TxA;
		}
		[CompilerGenerated]
		set
		{
			_0024TxA = value;
		}
	}

	public int InstanceGeneratorId
	{
		[CompilerGenerated]
		get
		{
			return _0024uxA;
		}
		[CompilerGenerated]
		set
		{
			_0024uxA = value;
		}
	}

	public void _0024aob()
	{
		foreach (YunShanActorInfo value2 in Actors.Values)
		{
			foreach (int item in value2._0024Bob())
			{
				if (Guards.TryGetValue(item, out var value))
				{
					value.CharId = value2.CharId;
				}
			}
		}
	}

	public bool _0024Aob(int p1)
	{
		if (Guards.Count >= 2000)
		{
			return false;
		}
		InstanceGeneratorId++;
		YunShanGuardInfo yunShanGuardInfo = new YunShanGuardInfo();
		yunShanGuardInfo.InstanceId = InstanceGeneratorId;
		yunShanGuardInfo.ItemId = p1;
		Guards.Add(yunShanGuardInfo.InstanceId, yunShanGuardInfo);
		return true;
	}
}
