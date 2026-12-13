using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEntryInfo
{
	[CompilerGenerated]
	private int _0024xWA;

	[CompilerGenerated]
	private int _0024XWA;

	[CompilerGenerated]
	private int _0024yWA;

	[CompilerGenerated]
	private int _0024YWA;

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
			return _0024xWA;
		}
		[CompilerGenerated]
		set
		{
			_0024xWA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024XWA;
		}
		[CompilerGenerated]
		set
		{
			_0024XWA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024yWA;
		}
		[CompilerGenerated]
		set
		{
			_0024yWA = value;
		}
	}

	public int InstanceGeneratorId
	{
		[CompilerGenerated]
		get
		{
			return _0024YWA;
		}
		[CompilerGenerated]
		set
		{
			_0024YWA = value;
		}
	}

	public void _0024unb()
	{
		foreach (YunShanActorInfo value2 in Actors.Values)
		{
			foreach (int item in value2._0024Vnb())
			{
				if (Guards.TryGetValue(item, out var value))
				{
					value.CharId = value2.CharId;
				}
			}
		}
	}

	public bool _0024Unb(int _1)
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
