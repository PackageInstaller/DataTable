using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectBattleSettlementRuleHelper
{
	public const int MainCityId = 1;

	public static void _0024Ulb(int _1, int _1, int _1, out bool _1, out int _1)
	{
		_1 = false;
		_1 = 0;
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = ConfigDataSelfBuildSectBattleSettlementRule.FindRule(_1, _1);
		if (configDataSelfBuildSectBattleSettlementRule != null)
		{
			float num = ((!configDataSelfBuildSectBattleSettlementRule.IsWin) ? ((float)(_1 - _1) / (float)_1) : ((float)(_1 - _1) / (float)_1));
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectSettleParam);
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectSettleMinForce);
			int configDataConfigableConstInt3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectSettleMaxForce);
			num = num * 10000f / (float)configDataConfigableConstInt + (float)configDataSelfBuildSectBattleSettlementRule.BaseForce;
			num = Math.Max(num, configDataConfigableConstInt2);
			num = Math.Min(num, configDataConfigableConstInt3);
			_1 = configDataSelfBuildSectBattleSettlementRule.IsWin;
			if (_1)
			{
				_1 = (int)num;
			}
			else
			{
				_1 = -(int)num;
			}
		}
	}
}
