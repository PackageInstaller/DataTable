using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class CharacterExtend
{
	public static CharacterStargazingStepInfo _0024OGb(this CharacterStargazingStepInfo p1)
	{
		return new CharacterStargazingStepInfo
		{
			StepId = p1.StepId,
			Level = p1.Level
		};
	}

	public static ConfigDataInnerForceRefinedTemplateStageInfo _0024pGb(ConfigDataInnerForceRefinedTemplateInfo p1, int p2, double p3)
	{
		for (int num = p1.StageConfs.Count - 1; num >= 0; num--)
		{
			ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = p1.StageConfs.get_Item(num);
			if (p2 >= configDataInnerForceRefinedTemplateStageInfo.NeedInnerForcePoint && !(p3 < (double)configDataInnerForceRefinedTemplateStageInfo.TotalPropertiesProgress))
			{
				return configDataInnerForceRefinedTemplateStageInfo;
			}
		}
		return p1.StageConfs.get_Item(0);
	}
}
