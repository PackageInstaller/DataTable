using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoSoulSlotInfo
{
	[CompilerGenerated]
	private int _0024lfA;

	[CompilerGenerated]
	private bool _0024LfA;

	[CompilerGenerated]
	private int _0024mfA;

	[CompilerGenerated]
	private int _0024MfA;

	[CompilerGenerated]
	private int _0024nfA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024lfA;
		}
		[CompilerGenerated]
		set
		{
			_0024lfA = value;
		}
	}

	public bool Unlock
	{
		[CompilerGenerated]
		get
		{
			return _0024LfA;
		}
		[CompilerGenerated]
		set
		{
			_0024LfA = value;
		}
	}

	public int PointLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024mfA;
		}
		[CompilerGenerated]
		set
		{
			_0024mfA = value;
		}
	}

	public int LinbaoHandBookId
	{
		[CompilerGenerated]
		get
		{
			return _0024MfA;
		}
		[CompilerGenerated]
		set
		{
			_0024MfA = value;
		}
	}

	public int LinbaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024nfA;
		}
		[CompilerGenerated]
		set
		{
			_0024nfA = value;
		}
	}

	public FaBaoSoulSlotInfo _0024Gib()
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

	public static FaBaoSoulSlotInfo _0024hib(int p1)
	{
		return new FaBaoSoulSlotInfo
		{
			SlotId = p1,
			Unlock = false,
			PointLevel = 0,
			LinbaoHandBookId = 0,
			LinbaoId = 0
		};
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is FaBaoSoulSlotInfo faBaoSoulSlotInfo))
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
