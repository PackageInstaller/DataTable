using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectBattleSettlementRuleHelper
{
	public const int MainCityId = 1;

	public static void _0024Amb(int p1, int p2, int p3, out bool p4, out int p5)
	{
		p4 = false;
		p5 = 0;
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = ConfigDataSelfBuildSectBattleSettlementRule.FindRule(p1, p3);
		if (configDataSelfBuildSectBattleSettlementRule != null)
		{
			float num = ((!configDataSelfBuildSectBattleSettlementRule.IsWin) ? ((float)(p1 - p2) / (float)p2) : ((float)(p2 - p1) / (float)p1));
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectSettleParam);
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectSettleMinForce);
			int configDataConfigableConstInt3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectSettleMaxForce);
			num = num * 10000f / (float)configDataConfigableConstInt + (float)configDataSelfBuildSectBattleSettlementRule.BaseForce;
			num = Math.Max(num, configDataConfigableConstInt2);
			num = Math.Min(num, configDataConfigableConstInt3);
			p4 = configDataSelfBuildSectBattleSettlementRule.IsWin;
			if (p4)
			{
				p5 = (int)num;
			}
			else
			{
				p5 = -(int)num;
			}
		}
	}
}
