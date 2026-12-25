using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterLevelPropertiesProvider : CommonPropertiesProvider
{
	private int _0024wW;

	public void _0024EBb(int p1)
	{
		_0024wW = p1;
		_0024FBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024fBb(int p1)
	{
		if (_0024wW != p1)
		{
			_0024wW = p1;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024FBb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	private void _0024FBb()
	{
		_0024wBb();
		_0024UBb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_Level,
			Value = _0024wW
		});
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo p1) =>
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = p1.Id,
				Value = p1.Value
			});
		});
		_0024uBb();
	}
}
