using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Azur.Gameplay.Condition;

public class LuaCond : WorldCondBase
{
	private LuaTable m_cond;

	protected override ECondType OnGetCondType()
	{
		return ECondType.LuaCond;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("ConditionManager.CheckPlayerLevel failed, args.count != 2");
			return;
		}
		m_cond = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < cond.Count; i++)
		{
			m_cond.Set(i + 1, cond.get_Item(i));
		}
	}

	protected override bool OnCheckCond()
	{
		return LuaShitManager.ConditionManager.DoFunc<LuaTable, bool>("singleIsComplete", m_cond);
	}

	protected override string OnShowMsg()
	{
		return LuaShitManager.ConditionManager.DoFunc<LuaTable, string>("getSingleDesc", m_cond);
	}

	protected override void OnClear()
	{
		m_cond?.Dispose();
	}
}
