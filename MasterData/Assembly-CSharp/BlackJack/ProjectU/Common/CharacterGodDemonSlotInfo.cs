using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterGodDemonSlotInfo
{
	[CompilerGenerated]
	private int _0024GdA;

	[CompilerGenerated]
	private int _0024hdA;

	[CompilerGenerated]
	private int _0024HdA;

	[CompilerGenerated]
	private int _0024idA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024GdA;
		}
		[CompilerGenerated]
		set
		{
			_0024GdA = value;
		}
	}

	public int JoinCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024hdA;
		}
		[CompilerGenerated]
		set
		{
			_0024hdA = value;
		}
	}

	public int SlotRatioId
	{
		[CompilerGenerated]
		get
		{
			return _0024HdA;
		}
		[CompilerGenerated]
		set
		{
			_0024HdA = value;
		}
	}

	public int DisplayOrder
	{
		[CompilerGenerated]
		get
		{
			return _0024idA;
		}
		[CompilerGenerated]
		set
		{
			_0024idA = value;
		}
	}

	public static CharacterGodDemonSlotInfo _0024CGb(CharInstanceGodDemonSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CharacterGodDemonSlotInfo(_1.SlotId)
		{
			JoinCharId = _1.JoinCharId,
			SlotRatioId = _1.SlotRatioId,
			DisplayOrder = _1.DisplayOrder
		};
	}

	public CharacterGodDemonSlotInfo(int _1)
	{
		SlotId = _1;
		JoinCharId = 0;
		DisplayOrder = 0;
	}

	public CharacterGodDemonSlotInfo _0024dGb()
	{
		return new CharacterGodDemonSlotInfo(SlotId)
		{
			JoinCharId = JoinCharId,
			SlotRatioId = SlotRatioId,
			DisplayOrder = DisplayOrder
		};
	}

	public override string ToString()
	{
		return $" SlotId:{SlotId} JoinCharId:{JoinCharId} SlotRatioId:{SlotRatioId} DisplayerOrder:{DisplayOrder}";
	}
}
