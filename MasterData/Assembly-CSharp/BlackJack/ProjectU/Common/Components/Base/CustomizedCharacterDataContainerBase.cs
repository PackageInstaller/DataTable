using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CustomizedCharacterDataContainerBase : ICustomizedCharacterDataContainerBase
{
	private CustomizedCharacterDataSectionBase _0024WRb;

	public virtual void _0024eED(CustomizedCharacterDataSectionBase _1)
	{
		_0024WRb = _1;
	}

	public bool _0024ywe()
	{
		return _0024WRb.PVPInited;
	}

	public void _0024Ywe()
	{
		_0024WRb.PVPInited = true;
		_0024WRb._0024uGd();
	}

	public void _0024zwe()
	{
		_0024WRb._0024pUc();
	}

	public int _0024Zwe()
	{
		return _0024WRb._0024PUc();
	}

	public IEnumerable<CustomizedCharacterInfo> _0024aWe()
	{
		return _0024WRb._0024qUc();
	}

	public bool _0024AWe(int _1)
	{
		return _0024WRb._0024QUc(_1);
	}

	public void _0024bWe(CustomizedCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024WRb._0024sUc(_1);
		}
	}

	public CustomizedCharacterInfo _0024BWe(int _1)
	{
		return _0024WRb._0024rUc(_1);
	}

	public void _0024cWe(CustomizedCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024WRb._0024SUc(_1);
		}
	}

	public void _0024CWe(int _1, long _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024BWe(_1);
		if (customizedCharacterInfo == null)
		{
			return;
		}
		for (int i = 0; i < customizedCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (customizedCharacterInfo.SoulStoneInstanceIds[i] == _1)
			{
				customizedCharacterInfo.SoulStoneInstanceIds[i] = 0L;
				break;
			}
		}
		_0024WRb._0024uGd();
	}

	public void _0024dWe(int _1, long _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024BWe(_1);
		if (customizedCharacterInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in customizedCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value == _1)
			{
				customizedCharacterInfo.EquipInfos.set_Item(equipInfo.Key, 0L);
				break;
			}
		}
		_0024WRb._0024uGd();
	}

	public void _0024DWe(int _1, long _1, int _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024BWe(_1);
		if (customizedCharacterInfo != null && _1 >= 0 && _1 < customizedCharacterInfo.SoulStoneInstanceIds.Length)
		{
			customizedCharacterInfo.SoulStoneInstanceIds[_1] = _1;
			_0024WRb._0024uGd();
		}
	}

	public void _0024eWe(int _1, CharacterEquipType _1, long _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024BWe(_1);
		if (customizedCharacterInfo != null)
		{
			customizedCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024WRb._0024uGd();
		}
	}

	public void _0024EWe()
	{
		_0024WRb.PVPInited = false;
		_0024WRb._0024pUc();
	}
}
