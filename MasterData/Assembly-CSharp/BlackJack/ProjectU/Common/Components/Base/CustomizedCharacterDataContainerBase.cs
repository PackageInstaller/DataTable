using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CustomizedCharacterDataContainerBase : ICustomizedCharacterDataContainerBase
{
	private CustomizedCharacterDataSectionBase _0024apb;

	public virtual void _0024GZd(CustomizedCharacterDataSectionBase _1)
	{
		_0024apb = _1;
	}

	public bool _0024eqe()
	{
		return _0024apb.PVPInited;
	}

	public void _0024Eqe()
	{
		_0024apb.PVPInited = true;
		_0024apb._0024scd();
	}

	public void _0024fqe()
	{
		_0024apb._0024uqc();
	}

	public int _0024Fqe()
	{
		return _0024apb._0024Uqc();
	}

	public IEnumerable<CustomizedCharacterInfo> _0024gqe()
	{
		return _0024apb._0024vqc();
	}

	public bool _0024Gqe(int _1)
	{
		return _0024apb._0024Vqc(_1);
	}

	public void _0024hqe(CustomizedCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024apb._0024xqc(_1);
		}
	}

	public CustomizedCharacterInfo _0024Hqe(int _1)
	{
		return _0024apb._0024wqc(_1);
	}

	public void _0024iqe(CustomizedCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024apb._0024Xqc(_1);
		}
	}

	public void _0024Iqe(int _1, long _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024Hqe(_1);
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
		_0024apb._0024scd();
	}

	public void _0024jqe(int _1, long _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024Hqe(_1);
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
		_0024apb._0024scd();
	}

	public void _0024Jqe(int _1, long _1, int _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024Hqe(_1);
		if (customizedCharacterInfo != null && _1 >= 0 && _1 < customizedCharacterInfo.SoulStoneInstanceIds.Length)
		{
			customizedCharacterInfo.SoulStoneInstanceIds[_1] = _1;
			_0024apb._0024scd();
		}
	}

	public void _0024kqe(int _1, CharacterEquipType _1, long _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = _0024Hqe(_1);
		if (customizedCharacterInfo != null)
		{
			customizedCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024apb._0024scd();
		}
	}

	public void _0024Kqe()
	{
		_0024apb.PVPInited = false;
		_0024apb._0024uqc();
	}
}
