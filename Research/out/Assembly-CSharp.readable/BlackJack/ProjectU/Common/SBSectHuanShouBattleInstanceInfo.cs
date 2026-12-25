using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouBattleInstanceInfo
{
	public int HuanShouId;

	public int Level;

	public Dictionary<PropertiesId, Fix64> PropertyInfo = new Dictionary<PropertiesId, Fix64>();

	public Dictionary<ActorSign, int> ElementInfo = new Dictionary<ActorSign, int>();

	public List<int> CrystalTermBuffList = new List<int>();

	public List<int> CrystalPlateBuffList = new List<int>();

	public override bool Equals(object p1)
	{
		if (!(p1 is SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo))
		{
			return false;
		}
		if (HuanShouId != sBSectHuanShouBattleInstanceInfo.HuanShouId)
		{
			return false;
		}
		if (Level != sBSectHuanShouBattleInstanceInfo.Level)
		{
			return false;
		}
		if (!BattleHepler._0024uEb(CrystalTermBuffList, sBSectHuanShouBattleInstanceInfo.CrystalTermBuffList))
		{
			DebugUtility._0024wDb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(CrystalTermBuffList, destInfo.CrystalTermBuffList)");
			return false;
		}
		if (!BattleHepler._0024uEb(CrystalPlateBuffList, sBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList))
		{
			DebugUtility._0024wDb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(CrystalPlateBuffList, destInfo.CrystalPlateBuffList)");
			return false;
		}
		if (!BattleHepler._0024xEb(PropertyInfo, sBSectHuanShouBattleInstanceInfo.PropertyInfo))
		{
			DebugUtility._0024wDb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(PropertyInfo, destInfo.PropertyInfo)");
			return false;
		}
		if (!BattleHepler._0024xEb(ElementInfo, sBSectHuanShouBattleInstanceInfo.ElementInfo))
		{
			DebugUtility._0024wDb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(ElementInfo, destInfo.ElementInfo)");
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
