using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterBigStarStepPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024zw;

	private CharacterStargazingStepInfo _0024Zw;

	private int _0024aW;

	public CharacterBigStarStepPropertiesProvider(int _1, CharacterStargazingStepInfo _1, int _1)
	{
		_0024zw = _1;
		_0024Zw = _1;
		_0024aW = _1;
	}

	public void _0024MAb()
	{
		_0024rbb();
		if (_0024Zw != null)
		{
			int stepId = _0024Zw.StepId;
			int level = _0024Zw.Level;
			if (level > 0)
			{
				foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(stepId, level).Properties)
				{
					_0024Pbb(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
		}
		if (_0024aW > 0)
		{
			foreach (ConfigDataStarStepTemplateInfo item in ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_0024zw).StarLevelTemplateInfo)
			{
				if (_0024aW < item.Level)
				{
					continue;
				}
				foreach (CommonPropertyInfo property2 in item.Properties)
				{
					_0024Pbb(new CommonPropertyInfo
					{
						Id = property2.Id,
						Value = property2.Value
					});
				}
			}
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024nAb(CharacterStargazingStepInfo _1)
	{
		_0024Zw = _1;
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024MAb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024NAb(int _1)
	{
		if (_0024aW != _1)
		{
			_0024aW = _1;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024MAb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}
}
