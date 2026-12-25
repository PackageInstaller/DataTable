using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class FaBaoLevelInfo
{
	[CompilerGenerated]
	private int _0024jfA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoForgeSlotInfo> _0024JfA;

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024jfA;
		}
		[CompilerGenerated]
		set
		{
			_0024jfA = value;
		}
	}

	public Dictionary<int, FaBaoForgeSlotInfo> ForgeSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024JfA;
		}
		[CompilerGenerated]
		set
		{
			_0024JfA = value;
		}
	}

	public FaBaoLevelInfo _0024fib()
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
				faBaoLevelInfo.ForgeSlotInfos.Add(forgeSlotInfo.Key, forgeSlotInfo.Value._0024Fib());
			}
		}
		return faBaoLevelInfo;
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is FaBaoLevelInfo faBaoLevelInfo))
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
