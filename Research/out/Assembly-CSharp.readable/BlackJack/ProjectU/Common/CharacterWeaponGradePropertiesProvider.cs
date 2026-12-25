using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponGradePropertiesProvider : CommonPropertiesProvider
{
	public void _0024NBb(ConfigDataWeaponGradeInfo p1)
	{
		_0024OBb(p1);
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024oBb(ConfigDataWeaponGradeInfo p1)
	{
		_0024wBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024OBb(p1);
	}

	private void _0024OBb(ConfigDataWeaponGradeInfo p1)
	{
		foreach (CommonPropertyInfo porperty in p1.Porperties)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = porperty.Id,
				Value = porperty.Value
			});
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
