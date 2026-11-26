using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class TrainTaskCond : WorldCondBase
{
	private int m_trainTaskId;

	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.TrainTask;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 2)
		{
			m_trainTaskId = cond.get_Item(1);
		}
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<EntrustTaskNewStore>()?.getIsTrainTaskCompleted((uint)m_trainTaskId) ?? false;
	}

	protected override void OnClear()
	{
		m_msgCache = string.Empty;
		m_trainTaskId = 0;
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(m_msgCache))
		{
			TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)OnGetCondType());
			if (data == null)
			{
				return string.Empty;
			}
			m_msgCache = StringTool.Format(data.descShow.value, m_trainTaskId);
		}
		return m_msgCache;
	}
}
