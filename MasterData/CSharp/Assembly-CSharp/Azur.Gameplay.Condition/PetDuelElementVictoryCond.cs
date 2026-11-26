using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelElementVictoryCond : WorldCondBase
{
	private int m_needBeatCount;

	private int m_beatCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelElementSuppressionVictory;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 3)
		{
			MJLog.LogError("获取奇波对战优势击败的参数缺少，需要2个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_beatCount = 0;
		m_needBeatCount = cond.get_Item(1);
	}

	protected override bool OnCheckCond()
	{
		return m_needBeatCount <= m_beatCount;
	}

	protected override void OnClear()
	{
		m_beatCount = 0;
		m_needBeatCount = 0;
	}

	private void OnKiboKillEvent(RecordData winData, RecordData loseData)
	{
		if (winData.campType != KiboDuelDefine.SelfCamp)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(winData.configId);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(loseData.configId);
		if (data == null || data2 == null)
		{
			return;
		}
		TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.element.get_Item(0));
		if (data3 == null)
		{
			return;
		}
		bool flag = false;
		List<List<int>> restraint = data3.GetRestraint();
		for (int i = 0; i < restraint.Count; i++)
		{
			int num = restraint.get_Item(i).get_Item(0);
			int num2 = restraint.get_Item(i).get_Item(1);
			if (num == data2.element.get_Item(0) && num2 > 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_beatCount++;
			NotifyConditionChange();
		}
	}
}
