using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoSoulSlotInfo
{
	[CompilerGenerated]
	private int _0024qEA;

	[CompilerGenerated]
	private bool _0024QEA;

	[CompilerGenerated]
	private int _0024rEA;

	[CompilerGenerated]
	private int _0024REA;

	[CompilerGenerated]
	private int _0024sEA;

	public int SlotId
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

	public bool Unlock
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

	public int PointLevel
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

	public int LinbaoHandBookId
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

	public int LinbaoId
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

	public FaBaoSoulSlotInfo _0024yhb()
	{
		return new FaBaoSoulSlotInfo
		{
			SlotId = SlotId,
			Unlock = Unlock,
			PointLevel = PointLevel,
			LinbaoHandBookId = LinbaoHandBookId,
			LinbaoId = LinbaoId
		};
	}

	public static FaBaoSoulSlotInfo _0024Yhb(int _1)
	{
		return new FaBaoSoulSlotInfo
		{
			SlotId = _1,
			Unlock = false,
			PointLevel = 0,
			LinbaoHandBookId = 0,
			LinbaoId = 0
		};
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is FaBaoSoulSlotInfo faBaoSoulSlotInfo))
		{
			return false;
		}
		if (SlotId == faBaoSoulSlotInfo.SlotId && Unlock == faBaoSoulSlotInfo.Unlock && PointLevel == faBaoSoulSlotInfo.PointLevel && LinbaoHandBookId == faBaoSoulSlotInfo.LinbaoHandBookId)
		{
			return LinbaoId == faBaoSoulSlotInfo.LinbaoId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
