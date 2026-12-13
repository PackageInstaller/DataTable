using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class FaBaoLevelInfo
{
	[CompilerGenerated]
	private int _0024oEA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoForgeSlotInfo> _0024OEA;

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024oEA;
		}
		[CompilerGenerated]
		set
		{
			_0024oEA = value;
		}
	}

	public Dictionary<int, FaBaoForgeSlotInfo> ForgeSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024OEA;
		}
		[CompilerGenerated]
		set
		{
			_0024OEA = value;
		}
	}

	public FaBaoLevelInfo _0024Whb()
	{
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo
		{
			Level = Level
		};
		if (ForgeSlotInfos != null)
		{
			faBaoLevelInfo.ForgeSlotInfos = new Dictionary<int, FaBaoForgeSlotInfo>();
			foreach (KeyValuePair<int, FaBaoForgeSlotInfo> forgeSlotInfo in ForgeSlotInfos)
			{
				faBaoLevelInfo.ForgeSlotInfos.Add(forgeSlotInfo.Key, forgeSlotInfo.Value._0024xhb());
			}
		}
		return faBaoLevelInfo;
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is FaBaoLevelInfo faBaoLevelInfo))
		{
			return false;
		}
		if (Level != faBaoLevelInfo.Level)
		{
			return false;
		}
		if (ForgeSlotInfos == null)
		{
			if (faBaoLevelInfo.ForgeSlotInfos != null && faBaoLevelInfo.ForgeSlotInfos.Count > 0)
			{
				return false;
			}
		}
		else if (!ForgeSlotInfos.DictionaryEquals(faBaoLevelInfo.ForgeSlotInfos))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
