using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterGodDemonSlotInfo
{
	[CompilerGenerated]
	private int _0024DdA;

	[CompilerGenerated]
	private int _0024edA;

	[CompilerGenerated]
	private int _0024EdA;

	[CompilerGenerated]
	private int _0024fdA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024DdA;
		}
		[CompilerGenerated]
		set
		{
			_0024DdA = value;
		}
	}

	public int JoinCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024edA;
		}
		[CompilerGenerated]
		set
		{
			_0024edA = value;
		}
	}

	public int SlotRatioId
	{
		[CompilerGenerated]
		get
		{
			return _0024EdA;
		}
		[CompilerGenerated]
		set
		{
			_0024EdA = value;
		}
	}

	public int DisplayOrder
	{
		[CompilerGenerated]
		get
		{
			return _0024fdA;
		}
		[CompilerGenerated]
		set
		{
			_0024fdA = value;
		}
	}

	public static CharacterGodDemonSlotInfo _0024aGb(CharInstanceGodDemonSlotInfo _1)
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

	public CharacterGodDemonSlotInfo _0024AGb()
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
