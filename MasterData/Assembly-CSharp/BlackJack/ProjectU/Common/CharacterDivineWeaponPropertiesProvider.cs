using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CharacterDivineWeaponPropertiesProvider : CommonPropertiesProvider
{
	private readonly List<CharacterDivineWeaponEnhanceUnitInfo> _0024AW = new List<CharacterDivineWeaponEnhanceUnitInfo>();

	public void _0024oAb(List<CharacterDivineWeaponEnhanceUnitInfo> _1)
	{
		_0024AW.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			_0024AW.Add(_1.get_Item(i).Copy());
		}
		_0024OAb();
	}

	private void _0024OAb()
	{
		_0024rbb();
		foreach (CharacterDivineWeaponEnhanceUnitInfo item in _0024AW)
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
				_0024Pbb(new CommonPropertyInfo
				{
					Id = property.Id,
					Value = property.Value
				});
			}
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024pAb(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		bool flag = false;
		for (int i = 0; i < _0024AW.Count; i++)
		{
			if (_0024AW.get_Item(i).UnitId == _1.UnitId)
			{
				_0024AW.get_Item(i).Level = _1.Level;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_0024AW.Add(_1.Copy());
		}
		_0024OAb();
	}
}
