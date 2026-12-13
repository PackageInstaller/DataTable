using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponGradePropertiesProvider : CommonPropertiesProvider
{
	public void _0024hbb(ConfigDataWeaponGradeInfo _1)
	{
		_0024ibb(_1);
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024Hbb(ConfigDataWeaponGradeInfo _1)
	{
		_0024Pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024ibb(_1);
	}

	private void _0024ibb(ConfigDataWeaponGradeInfo _1)
	{
		foreach (CommonPropertyInfo porperty in _1.Porperties)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = porperty.Id,
				Value = porperty.Value
			});
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
