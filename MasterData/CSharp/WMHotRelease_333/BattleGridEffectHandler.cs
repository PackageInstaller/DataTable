using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BattleGridEffectHandler
{
	private static BattleGridEffectHandler _inst;

	private DXWaitBuff _waitBuff;

	public static BattleGridEffectHandler inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new BattleGridEffectHandler();
			}
			return _inst;
		}
	}

	public DXWaitBuff dXWaitBuff
	{
		[CompilerGenerated]
		get
		{
			return _waitBuff;
		}
	}

	public void Init()
	{
	}

	public void Clear()
	{
		if (_waitBuff != null)
		{
			_waitBuff.End(null);
		}
	}

	public void OnBattleBegin(PerformData performData)
	{
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int i = 0; i < gridsByAreaId.Count; i++)
		{
			BlockUnitCtrl block = gridsByAreaId.get_Item(i).block;
			if (!(block != null) || block.model.isEntryBattle)
			{
				gridsByAreaId.get_Item(i).GridSkillStart(performData);
			}
		}
		_waitBuff = new DXWaitBuff(roundBegin: true);
	}

	public void OnPreSkillBegin(PerformData performData)
	{
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int i = 0; i < gridsByAreaId.Count; i++)
		{
			gridsByAreaId.get_Item(i).GridPreSkillStart(performData);
		}
	}

	public void DisableGridEffect()
	{
		PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int i = 0; i < gridsByAreaId.Count; i++)
		{
			gridsByAreaId.get_Item(i).BuffContainer.OnDead(battleData, null, gridsByAreaId.get_Item(i));
		}
		IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
		for (int j = 0; j < performList.Count; j++)
		{
			BattlePerformData battlePerformData = performList.get_Item(j);
			battlePerformData.OnPerform();
		}
		battleData.Clear();
		BattleDataPool.Inst.ClearBattleData(battleData);
	}
}
