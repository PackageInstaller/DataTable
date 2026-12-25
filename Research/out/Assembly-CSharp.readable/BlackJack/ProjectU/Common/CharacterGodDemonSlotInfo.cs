using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterGodDemonSlotInfo
{
	[CompilerGenerated]
	private int _0024YdA;

	[CompilerGenerated]
	private int _0024zdA;

	[CompilerGenerated]
	private int _0024ZdA;

	[CompilerGenerated]
	private int _0024aDA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024YdA;
		}
		[CompilerGenerated]
		set
		{
			_0024YdA = value;
		}
	}

	public int JoinCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024zdA;
		}
		[CompilerGenerated]
		set
		{
			_0024zdA = value;
		}
	}

	public int SlotRatioId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZdA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZdA = value;
		}
	}

	public int DisplayOrder
	{
		[CompilerGenerated]
		get
		{
			return _0024aDA;
		}
		[CompilerGenerated]
		set
		{
			_0024aDA = value;
		}
	}

	public static CharacterGodDemonSlotInfo _0024Ihb(CharInstanceGodDemonSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CharacterGodDemonSlotInfo(p1.SlotId)
		{
			JoinCharId = p1.JoinCharId,
			SlotRatioId = p1.SlotRatioId,
			DisplayOrder = p1.DisplayOrder
		};
	}

	public CharacterGodDemonSlotInfo(int p1)
	{
		SlotId = p1;
		JoinCharId = 0;
		DisplayOrder = 0;
	}

	public CharacterGodDemonSlotInfo _0024jhb()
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
