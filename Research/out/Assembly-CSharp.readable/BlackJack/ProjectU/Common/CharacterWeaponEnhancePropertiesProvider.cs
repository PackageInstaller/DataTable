using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponEnhancePropertiesProvider : CommonPropertiesProvider
{
	public void _0024pBb(int p1)
	{
		_0024qBb(p1);
	}

	public void _0024PBb(int p1)
	{
		_0024wBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024qBb(p1);
	}

	private void _0024qBb(int p1)
	{
		foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(p1).Properties)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = property.Id,
				Value = property.Value
			});
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
