using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterBigStarStepPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024PW;

	private CharacterStargazingStepInfo _0024qW;

	private int _0024QW;

	public CharacterBigStarStepPropertiesProvider(int p1, CharacterStargazingStepInfo p2, int p3)
	{
		_0024PW = p1;
		_0024qW = p2;
		_0024QW = p3;
	}

	public void _0024Rbb()
	{
		_0024wBb();
		if (_0024qW != null)
		{
			int stepId = _0024qW.StepId;
			int level = _0024qW.Level;
			if (level > 0)
			{
				foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(stepId, level).Properties)
				{
					_0024UBb(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
		}
		if (_0024QW > 0)
		{
			foreach (ConfigDataStarStepTemplateInfo item in ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_0024PW).StarLevelTemplateInfo)
			{
				if (_0024QW < item.Level)
				{
					continue;
				}
				foreach (CommonPropertyInfo property2 in item.Properties)
				{
					_0024UBb(new CommonPropertyInfo
					{
						Id = property2.Id,
						Value = property2.Value
					});
				}
			}
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024sbb(CharacterStargazingStepInfo p1)
	{
		_0024qW = p1;
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Rbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024Sbb(int p1)
	{
		if (_0024QW != p1)
		{
			_0024QW = p1;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024Rbb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}
}
