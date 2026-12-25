using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoForgeSlotInfo
{
	[CompilerGenerated]
	private int _0024kfA;

	[CompilerGenerated]
	private bool _0024KfA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024kfA;
		}
		[CompilerGenerated]
		set
		{
			_0024kfA = value;
		}
	}

	public bool Actived
	{
		[CompilerGenerated]
		get
		{
			return _0024KfA;
		}
		[CompilerGenerated]
		set
		{
			_0024KfA = value;
		}
	}

	public FaBaoForgeSlotInfo _0024Fib()
	{
		return new FaBaoForgeSlotInfo
		{
			SlotId = SlotId,
			Actived = Actived
		};
	}

	public static FaBaoForgeSlotInfo _0024gib(int p1)
	{
		return new FaBaoForgeSlotInfo
		{
			SlotId = p1,
			Actived = false
		};
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is FaBaoForgeSlotInfo faBaoForgeSlotInfo))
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
