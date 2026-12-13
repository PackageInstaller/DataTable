using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterBigStarStepPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024ww;

	private CharacterStargazingStepInfo _0024Ww;

	private int _0024xw;

	public CharacterBigStarStepPropertiesProvider(int _1, CharacterStargazingStepInfo _1, int _1)
	{
		_0024ww = _1;
		_0024Ww = _1;
		_0024xw = _1;
	}

	public void _0024lAb()
	{
		_0024Pbb();
		if (_0024Ww != null)
		{
			int stepId = _0024Ww.StepId;
			int level = _0024Ww.Level;
			if (level > 0)
			{
				foreach (CommonPropertyInfo property in ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(stepId, level).Properties)
				{
					_0024obb(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
		}
		if (_0024xw > 0)
		{
			foreach (ConfigDataStarStepTemplateInfo item in ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_0024ww).StarLevelTemplateInfo)
			{
				if (_0024xw < item.Level)
				{
					continue;
				}
				foreach (CommonPropertyInfo property2 in item.Properties)
				{
					_0024obb(new CommonPropertyInfo
					{
						Id = property2.Id,
						Value = property2.Value
					});
				}
			}
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024LAb(CharacterStargazingStepInfo _1)
	{
		_0024Ww = _1;
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024lAb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024mAb(int _1)
	{
		if (_0024xw != _1)
		{
			_0024xw = _1;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024lAb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}
}
