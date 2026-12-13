using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FaBaoEnchantSlotInfo
{
	[CompilerGenerated]
	private int _0024VEA;

	[CompilerGenerated]
	private int _0024wEA;

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024VEA;
		}
		[CompilerGenerated]
		set
		{
			_0024VEA = value;
		}
	}

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024wEA;
		}
		[CompilerGenerated]
		set
		{
			_0024wEA = value;
		}
	}

	public FaBaoEnchantSlotInfo _0024BHb()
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
