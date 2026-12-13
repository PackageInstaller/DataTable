using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorFabaoCache
{
	[CompilerGenerated]
	private int _0024TJb;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024uJb;

	public int FabaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024TJb;
		}
		[CompilerGenerated]
		private set
		{
			_0024TJb = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024uJb;
		}
		[CompilerGenerated]
		private set
		{
			_0024uJb = value;
		}
	}

	public EquipSeparatorFabaoCache(int _1)
	{
		FabaoId = _1;
		EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
	}

	public FaBaoEnchantSlotInfo _0024LsB(int _1)
	{
		if (!EnchantSlotInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024msB(int _1, int _1)
	{
		if (_0024LsB(_1) == null)
		{
			FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = new FaBaoEnchantSlotInfo();
			faBaoEnchantSlotInfo.CharacterId = _1;
			faBaoEnchantSlotInfo.SlotId = _1;
			EnchantSlotInfos.set_Item(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
		}
	}

	public void _0024MsB(int _1)
	{
		if (_0024LsB(_1) != null)
		{
			EnchantSlotInfos.Remove(_1);
		}
	}

	public bool _0024nsB(int _1)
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
