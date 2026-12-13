using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterInnerPowerPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024cW;

	public CharacterInnerPowerPropertiesProvider(int _1)
	{
		_0024cW = _1;
	}

	public void _0024WAb(Dictionary<InnerPowerBranch, int> _1)
	{
		_0024XAb(_1);
	}

	public void _0024xAb(Dictionary<InnerPowerBranch, int> _1)
	{
		_0024Pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024XAb(_1);
	}

	private void _0024XAb(Dictionary<InnerPowerBranch, int> _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024cW);
		if (configDataInnerPowerInfo == null)
		{
			DebugUtility._0024pdb("找不到五内信息CharId:" + _0024cW);
			return;
		}
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in configDataInnerPowerInfo.Branch2Units)
		{
			int num = _1.get_Item(branch2Unit.Key);
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.NeedCharLevel > num)
				{
					continue;
				}
				foreach (CommonPropertyInfo property in item.Properties)
				{
					if (dictionary.ContainsKey(property.Id))
					{
						dictionary.get_Item(property.Id) += property.Value;
					}
					else
					{
						dictionary.set_Item(property.Id, property.Value);
					}
				}
				if (item.UnitType != InnerPowerUnitType.InnerPowerUnitType_PropertyExt)
				{
					continue;
				}
				foreach (CommonPropertyInfo extensionProperty in item.ExtensionProperties)
				{
					if (dictionary.ContainsKey(extensionProperty.Id))
					{
						dictionary.get_Item(extensionProperty.Id) += extensionProperty.Value;
					}
					else
					{
						dictionary.set_Item(extensionProperty.Id, extensionProperty.Value);
					}
				}
			}
		}
		foreach (KeyValuePair<PropertiesId, int> item2 in dictionary)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = item2.Key,
				Value = item2.Value
			});
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
