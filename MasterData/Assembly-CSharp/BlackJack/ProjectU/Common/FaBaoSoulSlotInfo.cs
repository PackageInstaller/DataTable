using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoSoulSlotInfo
{
	[CompilerGenerated]
	private int _0024tEA;

	[CompilerGenerated]
	private bool _0024TEA;

	[CompilerGenerated]
	private int _0024uEA;

	[CompilerGenerated]
	private int _0024UEA;

	[CompilerGenerated]
	private int _0024vEA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024tEA;
		}
		[CompilerGenerated]
		set
		{
			_0024tEA = value;
		}
	}

	public bool Unlock
	{
		[CompilerGenerated]
		get
		{
			return _0024TEA;
		}
		[CompilerGenerated]
		set
		{
			_0024TEA = value;
		}
	}

	public int PointLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024uEA;
		}
		[CompilerGenerated]
		set
		{
			_0024uEA = value;
		}
	}

	public int LinbaoHandBookId
	{
		[CompilerGenerated]
		get
		{
			return _0024UEA;
		}
		[CompilerGenerated]
		set
		{
			_0024UEA = value;
		}
	}

	public int LinbaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024vEA;
		}
		[CompilerGenerated]
		set
		{
			_0024vEA = value;
		}
	}

	public FaBaoSoulSlotInfo _0024AHb()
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

	public static FaBaoSoulSlotInfo _0024bHb(int _1)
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
