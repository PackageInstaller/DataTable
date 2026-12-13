using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharInstanceGodDemonSlotInfo
{
	[CompilerGenerated]
	private int _0024ZBA;

	[CompilerGenerated]
	private int _0024acA;

	[CompilerGenerated]
	private int _0024AcA;

	[CompilerGenerated]
	private int _0024bcA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZBA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZBA = value;
		}
	}

	public int JoinCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024acA;
		}
		[CompilerGenerated]
		set
		{
			_0024acA = value;
		}
	}

	public int SlotRatioId
	{
		[CompilerGenerated]
		get
		{
			return _0024AcA;
		}
		[CompilerGenerated]
		set
		{
			_0024AcA = value;
		}
	}

	public int DisplayOrder
	{
		[CompilerGenerated]
		get
		{
			return _0024bcA;
		}
		[CompilerGenerated]
		set
		{
			_0024bcA = value;
		}
	}

	public CharInstanceGodDemonSlotInfo _0024Agb()
	{
		return new CharInstanceGodDemonSlotInfo
		{
			SlotId = SlotId,
			JoinCharId = JoinCharId,
			SlotRatioId = SlotRatioId,
			DisplayOrder = DisplayOrder
		};
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo))
		{
			return false;
		}
		if (SlotId != charInstanceGodDemonSlotInfo.SlotId)
		{
			return false;
		}
		if (JoinCharId != charInstanceGodDemonSlotInfo.JoinCharId)
		{
			return false;
		}
		if (SlotRatioId != charInstanceGodDemonSlotInfo.SlotRatioId)
		{
			return false;
		}
		if (DisplayOrder != charInstanceGodDemonSlotInfo.DisplayOrder)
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
