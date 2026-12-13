using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilityByShapeBase : ActorBufSummonFacilityOnStageBase
{
	public ActorBufSummonFacilityByShapeBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected int _0024jT()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected override List<SummonGridInfo> _0024niC()
	{
		ConfigDataFacilitieInfo facInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024Zt());
		if (facInfo == null || facInfo.States.Count == 0)
		{
			return ActorBufSummonFacility.EmptySummonGridInfos;
		}
		ConfigDataFacilitieStateInfo stateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(facInfo.States.get_Item(0));
		if (stateInfo == null)
		{
			return ActorBufSummonFacility.EmptySummonGridInfos;
		}
		int num = _0024jT();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num);
		if (configDataBufRangeToForm == null)
		{
			return ActorBufSummonFacility.EmptySummonGridInfos;
		}
		BattleGrid battleGrid = _0024al()._0024WbC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(_0024El(), battleGrid, configDataBufRangeToForm.FormType);
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null)
			{
				list.Add(item);
			}
		}
		listUsePool._0024Hf();
		BattleGrid[,] array = _0024El()._0024gYC();
		List<SummonGridInfo> destGrids = new List<SummonGridInfo>();
		List<BattleGrid> destGridRefs = new List<BattleGrid>();
		IBattleCompMap map = ((IBattleCompOwner)_0024El())._0024OyC();
		foreach (BattleGrid centerGrid in list)
		{
			GridUtility._0024Df(array, centerGrid._0024dH(), 1, (BattleGrid battleGrid2) =>
			{
				if (battleGrid2 == null)
				{
					return false;
				}
				if (destGridRefs.Contains(battleGrid2))
				{
					return false;
				}
				if (!BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, battleGrid2._0024dH(), facInfo, stateInfo, map, null, BattleActorSourceType.Summon, m_owner))
				{
					return false;
				}
				destGridRefs.Add(battleGrid2);
				destGrids.Add(new SummonGridInfo(battleGrid2, centerGrid));
				return true;
			});
		}
		return destGrids;
	}
}
