using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class PetHaveCond : WorldCondBase
{
	private int m_petGroupId;

	protected override ECondType OnGetCondType()
	{
		return ECondType.PetHave;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 2)
		{
			MJLog.LogError("PetHaveCond 参数不足，需要 condType|petId", ELogModule.Condition);
		}
		else
		{
			m_petGroupId = cond.get_Item(1);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.petMgr.GetGainPetByGroupId(m_petGroupId);
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType());
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return StringTool.Format(data.descShow.value, m_petGroupId);
	}

	protected override void OnClear()
	{
		m_petGroupId = 0;
	}
}
