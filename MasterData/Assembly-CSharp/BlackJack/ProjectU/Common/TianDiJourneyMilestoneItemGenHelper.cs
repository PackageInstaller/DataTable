using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class TianDiJourneyMilestoneItemGenHelper
{
	public static TianDiJourneyMilestoneItem _0024pMb(params string[] _1)
	{
		if (_1.Length < 3)
		{
			return null;
		}
		if (!int.TryParse(_1[0], out var result))
		{
			return null;
		}
		TianDiJourneyMilestoneType tianDiJourneyMilestoneType = (TianDiJourneyMilestoneType)result;
		if (!DateTime.TryParse(_1[1], out var result2))
		{
			return null;
		}
		if (!int.TryParse(_1[2], out var result3))
		{
			return null;
		}
		switch (tianDiJourneyMilestoneType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_FirstGain:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Pet:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_MingPai:
		{
			TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
			tianDiJourneyMilestoneItem_Collect.MilestoneItemType = tianDiJourneyMilestoneType;
			tianDiJourneyMilestoneItem_Collect.ReachTime = result2;
			tianDiJourneyMilestoneItem_Collect.KeyId = result3;
			if (_1.Length > 3)
			{
				tianDiJourneyMilestoneItem_Collect.CollectCount = int.Parse(_1[3]);
			}
			return tianDiJourneyMilestoneItem_Collect;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique:
		{
			TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = new TianDiJourneyMilestoneItem_CliqueChallenge();
			tianDiJourneyMilestoneItem_CliqueChallenge.MilestoneItemType = tianDiJourneyMilestoneType;
			tianDiJourneyMilestoneItem_CliqueChallenge.ReachTime = result2;
			tianDiJourneyMilestoneItem_CliqueChallenge.KeyId = result3;
			if (_1.Length < 5)
			{
				return null;
			}
			tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType = int.Parse(_1[3]);
			tianDiJourneyMilestoneItem_CliqueChallenge.Mode = int.Parse(_1[4]);
			return tianDiJourneyMilestoneItem_CliqueChallenge;
		}
		default:
			return new TianDiJourneyMilestoneItem
			{
				MilestoneItemType = tianDiJourneyMilestoneType,
				ReachTime = result2,
				KeyId = result3
			};
		}
	}
}
