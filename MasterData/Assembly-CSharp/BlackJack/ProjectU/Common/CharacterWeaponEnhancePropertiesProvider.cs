using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponEnhancePropertiesProvider : CommonPropertiesProvider
{
	public void _0024Ibb(int _1)
	{
		_0024Jbb(_1);
	}

	public void _0024jbb(int _1)
	{
		_0024Pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Jbb(_1);
	}

	private void _0024Jbb(int _1)
	{
		foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(_1).Properties)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = property.Id,
				Value = property.Value
			});
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
