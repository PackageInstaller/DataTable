using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoEnchantSlotInfo
{
	[CompilerGenerated]
	private int _0024SEA;

	[CompilerGenerated]
	private int _0024tEA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024SEA;
		}
		[CompilerGenerated]
		set
		{
			_0024SEA = value;
		}
	}

	public int CharacterId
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

	public FaBaoEnchantSlotInfo _0024zhb()
	{
		return new FaBaoEnchantSlotInfo
		{
			SlotId = SlotId,
			CharacterId = CharacterId
		};
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is FaBaoEnchantSlotInfo faBaoEnchantSlotInfo))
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
