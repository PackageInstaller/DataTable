using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterLevelPropertiesProvider : CommonPropertiesProvider
{
	private int _0024CW;

	public void _0024yAb(int _1)
	{
		_0024CW = _1;
		_0024zAb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024YAb(int _1)
	{
		if (_0024CW != _1)
		{
			_0024CW = _1;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024zAb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	private void _0024zAb()
	{
		_0024Pbb();
		_0024obb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_Level,
			Value = _0024CW
		});
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = commonPropertyInfo.Id,
				Value = commonPropertyInfo.Value
			});
		});
		_0024Nbb();
	}
}
