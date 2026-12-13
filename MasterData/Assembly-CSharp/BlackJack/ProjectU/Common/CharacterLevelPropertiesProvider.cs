using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterLevelPropertiesProvider : CommonPropertiesProvider
{
	private int _0024FW;

	public void _0024ZAb(int _1)
	{
		_0024FW = _1;
		_0024Abb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024abb(int _1)
	{
		if (_0024FW != _1)
		{
			_0024FW = _1;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024Abb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	private void _0024Abb()
	{
		_0024rbb();
		_0024Pbb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_Level,
			Value = _0024FW
		});
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			_0024Pbb(new CommonPropertyInfo
			{
				Id = commonPropertyInfo.Id,
				Value = commonPropertyInfo.Value
			});
		});
		_0024pbb();
	}
}
