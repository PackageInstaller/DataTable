using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class FaBaoLevelInfo
{
	[CompilerGenerated]
	private int _0024rEA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoForgeSlotInfo> _0024REA;

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024rEA;
		}
		[CompilerGenerated]
		set
		{
			_0024rEA = value;
		}
	}

	public Dictionary<int, FaBaoForgeSlotInfo> ForgeSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024REA;
		}
		[CompilerGenerated]
		set
		{
			_0024REA = value;
		}
	}

	public FaBaoLevelInfo _0024zhb()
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
				faBaoLevelInfo.ForgeSlotInfos.Add(forgeSlotInfo.Key, forgeSlotInfo.Value._0024Zhb());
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
