using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStargazingPropertiesProvider : CommonPropertiesProvider
{
	private int _0024hW;

	private readonly IEnumerable<CharacterStargazingStepInfo> _0024HW;

	public CharacterStargazingPropertiesProvider(int _1, IEnumerable<CharacterStargazingStepInfo> _1)
	{
		_0024hW = _1;
		_0024HW = _1;
	}

	public void _0024gbb()
	{
		_0024Pbb();
		foreach (CharacterStargazingStepInfo item in _0024HW)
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
					_0024obb(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
			else
			{
				DebugUtility._0024Pdb("CharacterStargazingPropertiesProvider::CalcProperties Stargazing Error, CharId={0} Step={1} Level={2}", _0024hW, stepId, level);
			}
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024Gbb()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024gbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
