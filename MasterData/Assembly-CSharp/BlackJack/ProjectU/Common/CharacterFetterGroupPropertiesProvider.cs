using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterFetterGroupPropertiesProvider : CommonPropertiesProvider
{
	private List<CharacterFetterInfo> _0024bW = new List<CharacterFetterInfo>();

	public void _0024tAb(List<CharacterFetterInfo> _1)
	{
		_0024bW.Clear();
		foreach (CharacterFetterInfo item in _1)
		{
			_0024bW.Add(item._0024qgb());
		}
		_0024uAb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024TAb(int _1, FettersConditionType _1, int _1)
	{
		_0024Pbb();
		CharacterFetterInfo characterFetterInfo = _0024bW.Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == _1);
		if (characterFetterInfo == null)
		{
			ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(_1);
			characterFetterInfo = new CharacterFetterInfo
			{
				FetterGroupId = _1
			};
			_0024bW.Add(characterFetterInfo);
		}
		switch (_1)
		{
		case FettersConditionType.FettersConditionType_Star:
			if (characterFetterInfo.StarIndex == _1)
			{
				return;
			}
			characterFetterInfo.StarIndex = _1;
			break;
		case FettersConditionType.FettersConditionType_StargazingLevel:
			if (characterFetterInfo.StargazingIndex == _1)
			{
				return;
			}
			characterFetterInfo.StargazingIndex = _1;
			break;
		}
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024uAb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024uAb()
	{
		_0024Pbb();
		foreach (CharacterFetterInfo item in _0024bW)
		{
			int fetterGroupId = item.FetterGroupId;
			ConfigDataCharacterFettersGroupInfo configDataCharacterFettersGroupInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(fetterGroupId);
			if (item.StarIndex >= 0)
			{
				FettersConditionInfo fettersConditionInfo = configDataCharacterFettersGroupInfo.ConditionInfo.get_Item(item.StarIndex);
				foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetConfigDataCommonPropertyGroupInfo(fettersConditionInfo.PropertyGroupId).Properties)
				{
					_0024obb(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
			if (item.StargazingIndex < 0)
			{
				continue;
			}
			FettersConditionInfo fettersConditionInfo2 = configDataCharacterFettersGroupInfo.ConditionInfo.get_Item(item.StargazingIndex);
			foreach (CommonPropertyInfo property2 in ConfigDataLoader.Instance.GetConfigDataCommonPropertyGroupInfo(fettersConditionInfo2.PropertyGroupId).Properties)
			{
				_0024obb(new CommonPropertyInfo
				{
					Id = property2.Id,
					Value = property2.Value
				});
			}
		}
		_0024Nbb();
	}
}
