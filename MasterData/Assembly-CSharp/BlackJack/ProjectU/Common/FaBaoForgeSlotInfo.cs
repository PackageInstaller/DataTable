using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoForgeSlotInfo
{
	[CompilerGenerated]
	private int _0024pEA;

	[CompilerGenerated]
	private bool _0024PEA;

	public int SlotId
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

	public bool Actived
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

	public FaBaoForgeSlotInfo _0024xhb()
	{
		return new FaBaoForgeSlotInfo
		{
			SlotId = SlotId,
			Actived = Actived
		};
	}

	public static FaBaoForgeSlotInfo _0024Xhb(int _1)
	{
		return new FaBaoForgeSlotInfo
		{
			SlotId = _1,
			Actived = false
		};
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is FaBaoForgeSlotInfo faBaoForgeSlotInfo))
		{
			return false;
		}
		if (SlotId == faBaoForgeSlotInfo.SlotId)
		{
			return Actived == faBaoForgeSlotInfo.Actived;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
