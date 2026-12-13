using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoInfo
{
	[CompilerGenerated]
	private int _0024lEA;

	[CompilerGenerated]
	private bool _0024LEA;

	[CompilerGenerated]
	private FaBaoLevelInfo _0024mEA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoSoulSlotInfo> _0024MEA = new Dictionary<int, FaBaoSoulSlotInfo>();

	[CompilerGenerated]
	private int _0024nEA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024NEA;

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024lEA;
		}
		[CompilerGenerated]
		set
		{
			_0024lEA = value;
		}
	}

	public bool FaBaoUnLock
	{
		[CompilerGenerated]
		get
		{
			return _0024LEA;
		}
		[CompilerGenerated]
		set
		{
			_0024LEA = value;
		}
	}

	public int Level
	{
		get
		{
			if (CurLevel != null)
			{
				return CurLevel.Level;
			}
			return 0;
		}
	}

	public FaBaoLevelInfo CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024mEA;
		}
		[CompilerGenerated]
		set
		{
			_0024mEA = value;
		}
	}

	public Dictionary<int, FaBaoSoulSlotInfo> SoulSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024MEA;
		}
		[CompilerGenerated]
		set
		{
			_0024MEA = value;
		}
	}

	public int Points
	{
		[CompilerGenerated]
		get
		{
			return _0024nEA;
		}
		[CompilerGenerated]
		set
		{
			_0024nEA = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024NEA;
		}
		[CompilerGenerated]
		set
		{
			_0024NEA = value;
		}
	}

	public static FaBaoInfo _0024Vhb(int _1)
	{
		return new FaBaoInfo
		{
			FaBaoId = _1,
			FaBaoUnLock = false,
			Points = 0
		};
	}

	public FaBaoInfo _0024whb()
	{
		FaBaoInfo faBaoInfo = new FaBaoInfo
		{
			FaBaoId = FaBaoId,
			FaBaoUnLock = FaBaoUnLock,
			Points = Points
		};
		if (CurLevel != null)
		{
			faBaoInfo.CurLevel = CurLevel._0024Whb();
		}
		if (SoulSlotInfos != null)
		{
			faBaoInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
			foreach (KeyValuePair<int, FaBaoSoulSlotInfo> soulSlotInfo in SoulSlotInfos)
			{
				faBaoInfo.SoulSlotInfos.Add(soulSlotInfo.Key, soulSlotInfo.Value._0024yhb());
			}
		}
		if (EnchantSlotInfos != null)
		{
			faBaoInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
			foreach (KeyValuePair<int, FaBaoEnchantSlotInfo> enchantSlotInfo in EnchantSlotInfos)
			{
				faBaoInfo.EnchantSlotInfos.Add(enchantSlotInfo.Key, enchantSlotInfo.Value._0024zhb());
			}
		}
		return faBaoInfo;
	}
}
