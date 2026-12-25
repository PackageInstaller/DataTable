using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorFabaoCache
{
	[CompilerGenerated]
	private int _0024rkb;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024Rkb;

	public int FabaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024rkb;
		}
		[CompilerGenerated]
		private set
		{
			_0024rkb = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024Rkb;
		}
		[CompilerGenerated]
		private set
		{
			_0024Rkb = value;
		}
	}

	public EquipSeparatorFabaoCache(int p1)
	{
		FabaoId = p1;
		EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
	}

	public FaBaoEnchantSlotInfo _0024uSB(int p1)
	{
		if (!EnchantSlotInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024USB(int p1, int p2)
	{
		if (_0024uSB(p2) == null)
		{
			FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = new FaBaoEnchantSlotInfo();
			faBaoEnchantSlotInfo.CharacterId = p1;
			faBaoEnchantSlotInfo.SlotId = p2;
			EnchantSlotInfos.set_Item(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
		}
	}

	public void _0024vSB(int p1)
	{
		if (_0024uSB(p1) != null)
		{
			EnchantSlotInfos.Remove(p1);
		}
	}

	public bool _0024VSB(int p1)
	{
		foreach (FaBaoEnchantSlotInfo value in EnchantSlotInfos.Values)
		{
			if (value.CharacterId == p1)
			{
				return true;
			}
		}
		return false;
	}
}
