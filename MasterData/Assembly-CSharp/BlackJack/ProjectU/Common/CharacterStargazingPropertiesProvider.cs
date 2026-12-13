using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStargazingPropertiesProvider : CommonPropertiesProvider
{
	private int _0024kW;

	private readonly IEnumerable<CharacterStargazingStepInfo> _0024KW;

	public CharacterStargazingPropertiesProvider(int _1, IEnumerable<CharacterStargazingStepInfo> _1)
	{
		_0024kW = _1;
		_0024KW = _1;
	}

	public void _0024Hbb()
	{
		_0024rbb();
		foreach (CharacterStargazingStepInfo item in _0024KW)
		{
			int stepId = item.StepId;
			int level = item.Level;
			if (level <= 0)
			{
				continue;
			}
			ConfigDataCharacterStargazingLevelInfo characterStargazingLevelInfo = ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(stepId, level);
			if (characterStargazingLevelInfo != null)
			{
				foreach (CommonPropertyInfo property in characterStargazingLevelInfo.Properties)
				{
					_0024Pbb(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
			else
			{
				DebugUtility._0024rdb("CharacterStargazingPropertiesProvider::CalcProperties Stargazing Error, CharId={0} Step={1} Level={2}", _0024kW, stepId, level);
			}
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024ibb()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Hbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
