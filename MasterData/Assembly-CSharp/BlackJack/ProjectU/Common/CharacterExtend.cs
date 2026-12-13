using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class CharacterExtend
{
	public static CharacterStargazingStepInfo _0024ggb(this CharacterStargazingStepInfo _1)
	{
		return new CharacterStargazingStepInfo
		{
			StepId = _1.StepId,
			Level = _1.Level
		};
	}

	public static ConfigDataInnerForceRefinedTemplateStageInfo _0024Ggb(ConfigDataInnerForceRefinedTemplateInfo _1, int _1, double _1)
	{
		for (int num = _1.StageConfs.Count - 1; num >= 0; num--)
		{
			ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = _1.StageConfs.get_Item(num);
			if (_1 >= configDataInnerForceRefinedTemplateStageInfo.NeedInnerForcePoint && !(_1 < (double)configDataInnerForceRefinedTemplateStageInfo.TotalPropertiesProgress))
			{
				return configDataInnerForceRefinedTemplateStageInfo;
			}
		}
		return _1.StageConfs.get_Item(0);
	}
}
