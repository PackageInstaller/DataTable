using System.Collections.Generic;
using Lens.Framework.Managers;
using XLua;

namespace Lens.Gameplay.Managers;

public class GuideTriggerParams
{
	public struct GuideParam
	{
		public int type;

		public object param;

		public static GuideParam FromLuaTable(LuaTable table)
		{
			GuideParam result = default;
			if (table == null)
			{
				return result;
			}
			result.type = table.Get<int>("type");
			result.param = table.Get<object>("param");
			return result;
		}
	}

	public List<GuideParam> guideParams = new List<GuideParam>();

	public void AddParam(int type, object param)
	{
		guideParams.Add(new GuideParam
		{
			type = type,
			param = param
		});
	}

	public LuaTable ToLuaTable()
	{
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		LuaTable luaTable = luaEnv.NewTable();
		if (guideParams.Count > 0)
		{
			LuaTable luaTable2 = luaEnv.NewTable();
			for (int i = 0; i < guideParams.Count; i++)
			{
				LuaTable luaTable3 = luaEnv.NewTable();
				luaTable3.Set("type", guideParams.get_Item(i).type);
				if (guideParams.get_Item(i).param != null)
				{
					luaTable3.Set("param", guideParams.get_Item(i).param);
				}
				luaTable2.Set(i + 1, luaTable3);
			}
			luaTable.Set("guideParams", luaTable2);
		}
		return luaTable;
	}

	public static GuideTriggerParams FromLuaTable(LuaTable table)
	{
		GuideTriggerParams guideTriggerParams = new GuideTriggerParams();
		if (table == null)
		{
			return guideTriggerParams;
		}
		LuaTable luaTable = table.Get<LuaTable>("guideParams");
		if (luaTable != null)
		{
			for (int i = 1; i <= luaTable.Length; i++)
			{
				LuaTable luaTable2 = luaTable.Get<int, LuaTable>(i);
				if (luaTable2 != null)
				{
					guideTriggerParams.guideParams.Add(GuideParam.FromLuaTable(luaTable2));
				}
			}
		}
		return guideTriggerParams;
	}
}
