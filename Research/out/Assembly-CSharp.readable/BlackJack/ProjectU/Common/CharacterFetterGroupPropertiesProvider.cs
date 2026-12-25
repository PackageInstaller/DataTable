using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterFetterGroupPropertiesProvider : CommonPropertiesProvider
{
	private List<CharacterFetterInfo> _0024UW = new List<CharacterFetterInfo>();

	public void _0024Zbb(List<CharacterFetterInfo> p1)
	{
		_0024UW.Clear();
		foreach (CharacterFetterInfo item in p1)
		{
			_0024UW.Add(item._0024YGb());
		}
		_0024ABb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024aBb(int p1, FettersConditionType p2, int p3)
	{
		_0024wBb();
		CharacterFetterInfo characterFetterInfo = _0024UW.Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == p1);
		if (characterFetterInfo == null)
		{
			ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(p1);
			characterFetterInfo = new CharacterFetterInfo
			{
				FetterGroupId = p1
			};
			_0024UW.Add(characterFetterInfo);
		}
		switch (p2)
		{
		case FettersConditionType.FettersConditionType_Star:
			if (characterFetterInfo.StarIndex == p3)
			{
				return;
			}
			characterFetterInfo.StarIndex = p3;
			break;
		case FettersConditionType.FettersConditionType_StargazingLevel:
			if (characterFetterInfo.StargazingIndex == p3)
			{
				return;
			}
			characterFetterInfo.StargazingIndex = p3;
			break;
		}
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024ABb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024ABb()
	{
		_0024wBb();
		foreach (CharacterFetterInfo item in _0024UW)
		{
			int fetterGroupId = item.FetterGroupId;
			ConfigDataCharacterFettersGroupInfo configDataCharacterFettersGroupInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(fetterGroupId);
			if (item.StarIndex >= 0)
			{
				FettersConditionInfo fettersConditionInfo = configDataCharacterFettersGroupInfo.ConditionInfo.get_Item(item.StarIndex);
				foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetConfigDataCommonPropertyGroupInfo(fettersConditionInfo.PropertyGroupId).Properties)
				{
					_0024UBb(new CommonPropertyInfo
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
				_0024UBb(new CommonPropertyInfo
				{
					Id = property2.Id,
					Value = property2.Value
				});
			}
		}
		_0024uBb();
	}
}
