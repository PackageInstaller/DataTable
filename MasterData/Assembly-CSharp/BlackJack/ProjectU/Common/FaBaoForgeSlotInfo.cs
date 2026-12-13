using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoForgeSlotInfo
{
	[CompilerGenerated]
	private int _0024sEA;

	[CompilerGenerated]
	private bool _0024SEA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024sEA;
		}
		[CompilerGenerated]
		set
		{
			_0024sEA = value;
		}
	}

	public bool Actived
	{
		[CompilerGenerated]
		get
		{
			return _0024SEA;
		}
		[CompilerGenerated]
		set
		{
			_0024SEA = value;
		}
	}

	public FaBaoForgeSlotInfo _0024Zhb()
	{
		return new FaBaoForgeSlotInfo
		{
			SlotId = SlotId,
			Actived = Actived
		};
	}

	public static FaBaoForgeSlotInfo _0024aHb(int _1)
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
