using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CharacterDivineWeaponPropertiesProvider : CommonPropertiesProvider
{
	private readonly List<CharacterDivineWeaponEnhanceUnitInfo> _0024rW = new List<CharacterDivineWeaponEnhanceUnitInfo>();

	public void _0024tbb(List<CharacterDivineWeaponEnhanceUnitInfo> p1)
	{
		_0024rW.Clear();
		for (int i = 0; i < p1.Count; i++)
		{
			_0024rW.Add(p1.get_Item(i).Copy());
		}
		_0024Tbb();
	}

	private void _0024Tbb()
	{
		_0024wBb();
		foreach (CharacterDivineWeaponEnhanceUnitInfo item in _0024rW)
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
				_0024UBb(new CommonPropertyInfo
				{
					Id = property.Id,
					Value = property.Value
				});
			}
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024ubb(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
		bool flag = false;
		for (int i = 0; i < _0024rW.Count; i++)
		{
			if (_0024rW.get_Item(i).UnitId == p1.UnitId)
			{
				_0024rW.get_Item(i).Level = p1.Level;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_0024rW.Add(p1.Copy());
		}
		_0024Tbb();
	}
}
