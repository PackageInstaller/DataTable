using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharInstanceGodDemonSlotInfo
{
	[CompilerGenerated]
	private int _0024WBA;

	[CompilerGenerated]
	private int _0024xBA;

	[CompilerGenerated]
	private int _0024XBA;

	[CompilerGenerated]
	private int _0024yBA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024WBA;
		}
		[CompilerGenerated]
		set
		{
			_0024WBA = value;
		}
	}

	public int JoinCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024xBA;
		}
		[CompilerGenerated]
		set
		{
			_0024xBA = value;
		}
	}

	public int SlotRatioId
	{
		[CompilerGenerated]
		get
		{
			return _0024XBA;
		}
		[CompilerGenerated]
		set
		{
			_0024XBA = value;
		}
	}

	public int DisplayOrder
	{
		[CompilerGenerated]
		get
		{
			return _0024yBA;
		}
		[CompilerGenerated]
		set
		{
			_0024yBA = value;
		}
	}

	public CharInstanceGodDemonSlotInfo _0024yFb()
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
