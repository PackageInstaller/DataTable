using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class DungeonWorldTagHpChangeCond : WorldCondBase
{
	private int m_Ratio;

	private int m_Tag;

	private float m_hpPercent;

	protected override ECondType OnGetCondType()
	{
		return ECondType.DungeonWorldTagHpChange;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 3)
		{
			MJLog.LogError("副本里监控tag血量变化参数不对 需要3个，只给了{0}个", cond?.Count ?? 0, ELogModule.Condition);
		}
		m_Tag = cond.get_Item(1);
		m_Ratio = cond.get_Item(2);
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnEntityBasicInfoUpdate, OnDataChange);
	}

	private void OnDataChange(EServiceEvent id, VarList args)
	{
		MonsterEntity entity = EntityManager.GetMonsterByUUID(args.GetUlong(0)).GetEntity<MonsterEntity>();
		if (entity != null)
		{
			TDWorldmap data = TDWorldmapTable.GetData(entity.data.BelongUnit.ObjID, entity.data.BelongGroup.WorldID);
			if (!(data == null) && data.GetCommonTagList.Contains(m_Tag) && entity.data.aliveProperty.hpPercent * 100f <= (float)m_Ratio)
			{
				m_hpPercent = entity.data.aliveProperty.hpPercent;
				NotifyConditionChange();
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_hpPercent <= (float)m_Ratio;
	}

	protected override void OnClear()
	{
		m_hpPercent = 0f;
		m_Ratio = 0;
		m_Tag = 0;
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnEntityBasicInfoUpdate, OnDataChange);
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(GetLanguageKey()))
		{
			return string.Empty;
		}
		TDWords data = TDWordsTable.GetData(GetLanguageKey());
		if (data == null)
		{
			return string.Empty;
		}
		return StringTool.Format(data.words.value, m_Ratio);
	}
}
