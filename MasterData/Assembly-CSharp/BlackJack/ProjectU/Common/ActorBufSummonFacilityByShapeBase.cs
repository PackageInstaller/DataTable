using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilityByShapeBase : ActorBufSummonFacilityOnStageBase
{
	public ActorBufSummonFacilityByShapeBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected int _0024kT()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected override List<SummonGridInfo> _0024HNC()
	{
		ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024AT());
		if (facInfo == null || facInfo.States.Count == 0)
		{
			return ActorBufSummonFacility.EmptySummonGridInfos;
		}
		ConfigDataFacilitieStateInfo stateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(facInfo.States.get_Item(0));
		if (stateInfo == null)
		{
			return ActorBufSummonFacility.EmptySummonGridInfos;
		}
		int p = _0024kT();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p);
		if (configDataBufRangeToForm == null)
		{
			return ActorBufSummonFacility.EmptySummonGridInfos;
		}
		BattleGrid p2 = _0024al()._0024oGC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(_0024El(), p2, configDataBufRangeToForm.FormType);
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null)
			{
				list.Add(item);
			}
		}
		listUsePool._0024if();
		BattleGrid[,] p3 = _0024El()._0024ked();
		List<SummonGridInfo> destGrids = new List<SummonGridInfo>();
		List<BattleGrid> destGridRefs = new List<BattleGrid>();
		IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024SDd();
		foreach (BattleGrid centerGrid in list)
		{
			GridUtility._0024ef(p3, centerGrid._0024DH(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (destGridRefs.Contains(battleGrid))
				{
					return false;
				}
				if (!BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid._0024DH(), facInfo, stateInfo, map, null, BattleActorSourceType.Summon, m_owner))
				{
					return false;
				}
				destGridRefs.Add(battleGrid);
				destGrids.Add(new SummonGridInfo(battleGrid, centerGrid));
				return true;
			});
		}
		return destGrids;
	}
}
