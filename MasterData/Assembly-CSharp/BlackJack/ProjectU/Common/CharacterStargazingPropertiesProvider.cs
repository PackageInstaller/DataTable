using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStargazingPropertiesProvider : CommonPropertiesProvider
{
	private int _0024Ax;

	private readonly IEnumerable<CharacterStargazingStepInfo> _0024bx;

	public CharacterStargazingPropertiesProvider(int p1, IEnumerable<CharacterStargazingStepInfo> p2)
	{
		_0024Ax = p1;
		_0024bx = p2;
	}

	public void _0024MBb()
	{
		_0024wBb();
		foreach (CharacterStargazingStepInfo item in _0024bx)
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
					_0024UBb(new CommonPropertyInfo
					{
						Id = property.Id,
						Value = property.Value
					});
				}
			}
			else
			{
				DebugUtility._0024WDb("CharacterStargazingPropertiesProvider::CalcProperties Stargazing Error, CharId={0} Step={1} Level={2}", _0024Ax, stepId, level);
			}
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024nBb()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024MBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
