using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CustomizedCharacterDataContainerBase : ICustomizedCharacterDataContainerBase
{
	private CustomizedCharacterDataSectionBase _0024tsb;

	public virtual void _0024gFD(CustomizedCharacterDataSectionBase p1)
	{
		_0024tsb = p1;
	}

	public bool _0024nXe()
	{
		return _0024tsb.PVPInited;
	}

	public void _0024NXe()
	{
		_0024tsb.PVPInited = true;
		_0024tsb._0024wHd();
	}

	public void _0024oXe()
	{
		_0024tsb._0024kVc();
	}

	public int _0024OXe()
	{
		return _0024tsb._0024KVc();
	}

	public IEnumerable<CustomizedCharacterInfo> _0024pXe()
	{
		return _0024tsb._0024lVc();
	}

	public bool _0024PXe(int p1)
	{
		return _0024tsb._0024LVc(p1);
	}

	public void _0024qXe(CustomizedCharacterInfo p1)
	{
		if (p1 != null)
		{
			_0024tsb._0024nVc(p1);
		}
	}

	public CustomizedCharacterInfo _0024QXe(int p1)
	{
		return _0024tsb._0024mVc(p1);
	}

	public void _0024rXe(CustomizedCharacterInfo p1)
	{
		if (p1 != null)
		{
			_0024tsb._0024NVc(p1);
		}
	}

	public void _0024RXe(int p1, long p2)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024QXe(p1);
		if (customizedCharacterInfo == null)
		{
			return;
		}
		for (int i = 0; i < customizedCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (customizedCharacterInfo.SoulStoneInstanceIds[i] == p2)
			{
				customizedCharacterInfo.SoulStoneInstanceIds[i] = 0L;
				break;
			}
		}
		_0024tsb._0024wHd();
	}

	public void _0024sXe(int p1, long p2)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024QXe(p1);
		if (customizedCharacterInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in customizedCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value == p2)
			{
				customizedCharacterInfo.EquipInfos.set_Item(equipInfo.Key, 0L);
				break;
			}
		}
		_0024tsb._0024wHd();
	}

	public void _0024SXe(int p1, long p2, int p3)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024QXe(p1);
		if (customizedCharacterInfo != null && p3 >= 0 && p3 < customizedCharacterInfo.SoulStoneInstanceIds.Length)
		{
			customizedCharacterInfo.SoulStoneInstanceIds[p3] = p2;
			_0024tsb._0024wHd();
		}
	}

	public void _0024tXe(int p1, CharacterEquipType p2, long p3)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024QXe(p1);
		if (customizedCharacterInfo != null)
		{
			customizedCharacterInfo.EquipInfos.set_Item(p2, p3);
			_0024tsb._0024wHd();
		}
	}

	public void _0024TXe()
	{
		_0024tsb.PVPInited = false;
		_0024tsb._0024kVc();
	}
}
