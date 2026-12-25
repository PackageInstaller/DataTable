using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharInstanceGodDemonSlotInfo
{
	[CompilerGenerated]
	private int _0024RcA;

	[CompilerGenerated]
	private int _0024scA;

	[CompilerGenerated]
	private int _0024ScA;

	[CompilerGenerated]
	private int _0024tcA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024RcA;
		}
		[CompilerGenerated]
		set
		{
			_0024RcA = value;
		}
	}

	public int JoinCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024scA;
		}
		[CompilerGenerated]
		set
		{
			_0024scA = value;
		}
	}

	public int SlotRatioId
	{
		[CompilerGenerated]
		get
		{
			return _0024ScA;
		}
		[CompilerGenerated]
		set
		{
			_0024ScA = value;
		}
	}

	public int DisplayOrder
	{
		[CompilerGenerated]
		get
		{
			return _0024tcA;
		}
		[CompilerGenerated]
		set
		{
			_0024tcA = value;
		}
	}

	public CharInstanceGodDemonSlotInfo _0024GGb()
	{
		return new CharInstanceGodDemonSlotInfo
		{
			SlotId = SlotId,
			JoinCharId = JoinCharId,
			SlotRatioId = SlotRatioId,
			DisplayOrder = DisplayOrder
		};
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo))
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
