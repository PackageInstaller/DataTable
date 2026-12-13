using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoInfo
{
	[CompilerGenerated]
	private int _0024oEA;

	[CompilerGenerated]
	private bool _0024OEA;

	[CompilerGenerated]
	private FaBaoLevelInfo _0024pEA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoSoulSlotInfo> _0024PEA = new Dictionary<int, FaBaoSoulSlotInfo>();

	[CompilerGenerated]
	private int _0024qEA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024QEA;

	public int FaBaoId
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

	public bool FaBaoUnLock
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
			return _0024pEA;
		}
		[CompilerGenerated]
		set
		{
			_0024pEA = value;
		}
	}

	public Dictionary<int, FaBaoSoulSlotInfo> SoulSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024PEA;
		}
		[CompilerGenerated]
		set
		{
			_0024PEA = value;
		}
	}

	public int Points
	{
		[CompilerGenerated]
		get
		{
			return _0024qEA;
		}
		[CompilerGenerated]
		set
		{
			_0024qEA = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024QEA;
		}
		[CompilerGenerated]
		set
		{
			_0024QEA = value;
		}
	}

	public static FaBaoInfo _0024yhb(int _1)
	{
		return new FaBaoInfo
		{
			FaBaoId = _1,
			FaBaoUnLock = false,
			Points = 0
		};
	}

	public FaBaoInfo _0024Yhb()
	{
		FaBaoInfo faBaoInfo = new FaBaoInfo
		{
			FaBaoId = FaBaoId,
			FaBaoUnLock = FaBaoUnLock,
			Points = Points
		};
		if (CurLevel != null)
		{
			faBaoInfo.CurLevel = CurLevel._0024zhb();
		}
		if (SoulSlotInfos != null)
		{
			faBaoInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
			foreach (KeyValuePair<int, FaBaoSoulSlotInfo> soulSlotInfo in SoulSlotInfos)
			{
				faBaoInfo.SoulSlotInfos.Add(soulSlotInfo.Key, soulSlotInfo.Value._0024AHb());
			}
		}
		if (EnchantSlotInfos != null)
		{
			faBaoInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
			foreach (KeyValuePair<int, FaBaoEnchantSlotInfo> enchantSlotInfo in EnchantSlotInfos)
			{
				faBaoInfo.EnchantSlotInfos.Add(enchantSlotInfo.Key, enchantSlotInfo.Value._0024BHb());
			}
		}
		return faBaoInfo;
	}
}
