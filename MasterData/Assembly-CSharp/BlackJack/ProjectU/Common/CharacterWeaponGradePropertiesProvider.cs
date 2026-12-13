using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponGradePropertiesProvider : CommonPropertiesProvider
{
	public void _0024Ibb(ConfigDataWeaponGradeInfo _1)
	{
		_0024Jbb(_1);
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024jbb(ConfigDataWeaponGradeInfo _1)
	{
		_0024rbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Jbb(_1);
	}

	private void _0024Jbb(ConfigDataWeaponGradeInfo _1)
	{
		foreach (CommonPropertyInfo porperty in _1.Porperties)
		{
			_0024Pbb(new CommonPropertyInfo
			{
				Id = porperty.Id,
				Value = porperty.Value
			});
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
