using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoInfo
{
	[CompilerGenerated]
	private int _0024gfA;

	[CompilerGenerated]
	private bool _0024GfA;

	[CompilerGenerated]
	private FaBaoLevelInfo _0024hfA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoSoulSlotInfo> _0024HfA = new Dictionary<int, FaBaoSoulSlotInfo>();

	[CompilerGenerated]
	private int _0024ifA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024IfA;

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024gfA;
		}
		[CompilerGenerated]
		set
		{
			_0024gfA = value;
		}
	}

	public bool FaBaoUnLock
	{
		[CompilerGenerated]
		get
		{
			return _0024GfA;
		}
		[CompilerGenerated]
		set
		{
			_0024GfA = value;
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
			return _0024hfA;
		}
		[CompilerGenerated]
		set
		{
			_0024hfA = value;
		}
	}

	public Dictionary<int, FaBaoSoulSlotInfo> SoulSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024HfA;
		}
		[CompilerGenerated]
		set
		{
			_0024HfA = value;
		}
	}

	public int Points
	{
		[CompilerGenerated]
		get
		{
			return _0024ifA;
		}
		[CompilerGenerated]
		set
		{
			_0024ifA = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024IfA;
		}
		[CompilerGenerated]
		set
		{
			_0024IfA = value;
		}
	}

	public static FaBaoInfo _0024eib(int p1)
	{
		return new FaBaoInfo
		{
			FaBaoId = p1,
			FaBaoUnLock = false,
			Points = 0
		};
	}

	public FaBaoInfo _0024Eib()
	{
		FaBaoInfo faBaoInfo = new FaBaoInfo
		{
			FaBaoId = FaBaoId,
			FaBaoUnLock = FaBaoUnLock,
			Points = Points
		};
		if (CurLevel != null)
		{
			faBaoInfo.CurLevel = CurLevel._0024fib();
		}
		if (SoulSlotInfos != null)
		{
			faBaoInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
			foreach (KeyValuePair<int, FaBaoSoulSlotInfo> soulSlotInfo in SoulSlotInfos)
			{
				faBaoInfo.SoulSlotInfos.Add(soulSlotInfo.Key, soulSlotInfo.Value._0024Gib());
			}
		}
		if (EnchantSlotInfos != null)
		{
			faBaoInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
			foreach (KeyValuePair<int, FaBaoEnchantSlotInfo> enchantSlotInfo in EnchantSlotInfos)
			{
				faBaoInfo.EnchantSlotInfos.Add(enchantSlotInfo.Key, enchantSlotInfo.Value._0024Hib());
			}
		}
		return faBaoInfo;
	}
}
