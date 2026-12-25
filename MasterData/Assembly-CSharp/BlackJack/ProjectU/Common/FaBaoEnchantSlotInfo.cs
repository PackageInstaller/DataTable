using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoEnchantSlotInfo
{
	[CompilerGenerated]
	private int _0024NfA;

	[CompilerGenerated]
	private int _0024ofA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024NfA;
		}
		[CompilerGenerated]
		set
		{
			_0024NfA = value;
		}
	}

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024ofA;
		}
		[CompilerGenerated]
		set
		{
			_0024ofA = value;
		}
	}

	public FaBaoEnchantSlotInfo _0024Hib()
	{
		return new FaBaoEnchantSlotInfo
		{
			SlotId = SlotId,
			CharacterId = CharacterId
		};
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is FaBaoEnchantSlotInfo faBaoEnchantSlotInfo))
		{
			return false;
		}
		if (SlotId == faBaoEnchantSlotInfo.SlotId)
		{
			return CharacterId == faBaoEnchantSlotInfo.CharacterId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
