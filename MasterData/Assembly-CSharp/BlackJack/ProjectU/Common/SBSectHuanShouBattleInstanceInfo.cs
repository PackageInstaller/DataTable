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

	public override bool Equals(object _1)
	{
		if (!(_1 is SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo))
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
		if (!BattleHepler._0024Meb(CrystalTermBuffList, sBSectHuanShouBattleInstanceInfo.CrystalTermBuffList))
		{
			DebugUtility._0024pdb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(CrystalTermBuffList, destInfo.CrystalTermBuffList)");
			return false;
		}
		if (!BattleHepler._0024Meb(CrystalPlateBuffList, sBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList))
		{
			DebugUtility._0024pdb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(CrystalPlateBuffList, destInfo.CrystalPlateBuffList)");
			return false;
		}
		if (!BattleHepler._0024Peb(PropertyInfo, sBSectHuanShouBattleInstanceInfo.PropertyInfo))
		{
			DebugUtility._0024pdb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(PropertyInfo, destInfo.PropertyInfo)");
			return false;
		}
		if (!BattleHepler._0024Peb(ElementInfo, sBSectHuanShouBattleInstanceInfo.ElementInfo))
		{
			DebugUtility._0024pdb("SBSectHuanShouBattleInstanceInfo::Equals CheckListEqual(ElementInfo, destInfo.ElementInfo)");
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
