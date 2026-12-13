using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CharacterDivineWeaponPropertiesProvider : CommonPropertiesProvider
{
	private readonly List<CharacterDivineWeaponEnhanceUnitInfo> _0024Xw = new List<CharacterDivineWeaponEnhanceUnitInfo>();

	public void _0024MAb(List<CharacterDivineWeaponEnhanceUnitInfo> _1)
	{
		_0024Xw.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			_0024Xw.Add(_1.get_Item(i).Copy());
		}
		_0024nAb();
	}

	private void _0024nAb()
	{
		_0024Pbb();
		foreach (CharacterDivineWeaponEnhanceUnitInfo item in _0024Xw)
		{
			if (item.Config == null || item.Level <= 0 || item.Level > item.Config.UnitLevelInfos.Count)
			{
				continue;
			}
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = item.Config.UnitLevelInfos.get_Item(item.Level - 1);
			if (configDataDivineWeaponEnhanceUnitLevelInfo.Properties.Count <= 0)
			{
				continue;
			}
			foreach (CommonPropertyInfo property in configDataDivineWeaponEnhanceUnitLevelInfo.Properties)
			{
				_0024obb(new CommonPropertyInfo
				{
					Id = property.Id,
					Value = property.Value
				});
			}
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024NAb(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		bool flag = false;
		for (int i = 0; i < _0024Xw.Count; i++)
		{
			if (_0024Xw.get_Item(i).UnitId == _1.UnitId)
			{
				_0024Xw.get_Item(i).Level = _1.Level;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_0024Xw.Add(_1.Copy());
		}
		_0024nAb();
	}
}
