using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorFabaoCache
{
	[CompilerGenerated]
	private int _0024THb;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024uHb;

	public int FabaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024THb;
		}
		[CompilerGenerated]
		private set
		{
			_0024THb = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024uHb;
		}
		[CompilerGenerated]
		private set
		{
			_0024uHb = value;
		}
	}

	public EquipSeparatorFabaoCache(int _1)
	{
		FabaoId = _1;
		EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
	}

	public FaBaoEnchantSlotInfo _0024QrB(int _1)
	{
		if (!EnchantSlotInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024rrB(int _1, int _1)
	{
		if (_0024QrB(_1) == null)
		{
			FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = new FaBaoEnchantSlotInfo();
			faBaoEnchantSlotInfo.CharacterId = _1;
			faBaoEnchantSlotInfo.SlotId = _1;
			EnchantSlotInfos.set_Item(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
		}
	}

	public void _0024RrB(int _1)
	{
		if (_0024QrB(_1) != null)
		{
			EnchantSlotInfos.Remove(_1);
		}
	}

	public bool _0024srB(int _1)
	{
		foreach (FaBaoEnchantSlotInfo value in EnchantSlotInfos.Values)
		{
			if (value.CharacterId == _1)
			{
				return true;
			}
		}
		return false;
	}
}
