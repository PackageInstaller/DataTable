using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterWeaponEnhancePropertiesProvider : CommonPropertiesProvider
{
	public void _0024kbb(int _1)
	{
		_0024lbb(_1);
	}

	public void _0024Kbb(int _1)
	{
		_0024rbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024lbb(_1);
	}

	private void _0024lbb(int _1)
	{
		foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(_1).Properties)
		{
			_0024Pbb(new CommonPropertyInfo
			{
				Id = property.Id,
				Value = property.Value
			});
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
