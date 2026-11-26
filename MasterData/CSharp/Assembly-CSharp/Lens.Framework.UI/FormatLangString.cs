using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.BigWorld.Config;
using XLua;
using XLua.LuaDLL;

namespace Lens.Framework.UI;

public class FormatLangString
{
	private string m_Group;

	private long m_LangKey;

	private List<object> m_Params = new List<object>();

	public long LangKey => m_LangKey;

	public string Group => m_Group;

	public string Value
	{
		get
		{
			string text = TableMgr.GetLangValue(m_Group, m_LangKey);
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			List<object> list = m_Params;
			if (list != null && list.Count > 0)
			{
				text = m_Params.Count switch
				{
					1 => string.Format(text, m_Params.get_Item(0)), 
					2 => string.Format(text, m_Params.get_Item(0), m_Params.get_Item(1)), 
					3 => string.Format(text, m_Params.get_Item(0), m_Params.get_Item(1), m_Params.get_Item(2)), 
					_ => string.Format(text, m_Params.ToArray()), 
				};
			}
			return I18NManager.FinalizeLangText(text);
		}
	}

	public static FormatLangString Get()
	{
		return PoolManager.Instance.FastGet<FormatLangString>();
	}

	public static FormatLangString Get(LangString ls, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		FormatLangString formatLangString = PoolManager.Instance.FastGet<FormatLangString>();
		formatLangString.SetLangString(ls, param1, param2, param3, param4, param5, param6);
		return formatLangString;
	}

	public static FormatLangString Get(LangString ls, params object[] param)
	{
		FormatLangString formatLangString = PoolManager.Instance.FastGet<FormatLangString>();
		formatLangString.SetLangString(ls, param);
		return formatLangString;
	}

	private static bool LoadField(IntPtr L, int idx, string field_name)
	{
		idx = ((idx > 0) ? idx : (LuaRef.lua_gettop(L) + idx + 1));
		Lua.xlua_pushasciistring(L, field_name);
		LuaRef.xlua_pgettable(L, idx);
		return !Lua.lua_isnil(L, -1);
	}

	public static void LuaCast(IntPtr L, int idx, out FormatLangString val)
	{
		val = null;
		if (LuaRef.lua_type(L, idx) != LuaTypes.LUA_TTABLE)
		{
			return;
		}
		val = Get();
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		int num = LuaRef.lua_gettop(L);
		if (LoadField(L, idx, "group"))
		{
			objectTranslator.Get(L, num + 1, out val.m_Group);
			val.m_Group = val.m_Group.Substring(5);
		}
		Lua.lua_pop(L, 1);
		if (LoadField(L, idx, "langKey"))
		{
			objectTranslator.Get(L, num + 1, out val.m_LangKey);
		}
		Lua.lua_pop(L, 1);
		if (LoadField(L, idx, "param"))
		{
			switch (LuaRef.lua_type(L, -1))
			{
			case LuaTypes.LUA_TSTRING:
			{
				objectTranslator.Get(L, num + 1, out string v2);
				val.m_Params.Add(v2);
				break;
			}
			case LuaTypes.LUA_TTABLE:
			{
				int num2 = num + 1;
				int num3 = (int)LuaRef.xlua_objlen(L, -1);
				val.m_Params.Capacity = num3;
				for (int i = 0; i < num3; i++)
				{
					LuaRef.lua_pushnumber(L, i + 1);
					LuaRef.xlua_pgettable(L, num2);
					if (LuaRef.lua_type(L, -1) == LuaTypes.LUA_TTABLE)
					{
						LuaCast(L, num2 + 1, out var val2);
						val.m_Params.Add(val2);
					}
					else
					{
						objectTranslator.Get(L, num2 + 1, out object v);
						val.m_Params.Add(v);
					}
					Lua.lua_pop(L, 1);
				}
				break;
			}
			}
		}
		Lua.lua_pop(L, 1);
	}

	public static void Free(FormatLangString fls)
	{
		fls.OnReset();
		PoolManager.Instance.FastRecycle(fls);
	}

	public void SetLangString(LangString ls, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		SetLangString(ls.group, ls.langKey, param1, param2, param3, param4, param5, param6);
	}

	public void SetLangString(LangString ls, params object[] param)
	{
		SetLangString(ls.group, ls.langKey, param);
	}

	public void SetLangString(string group, long langKey, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		m_Group = group;
		m_LangKey = langKey;
		m_Params.Clear();
		if (param1 == null)
		{
			return;
		}
		m_Params.Add(param1);
		if (param2 == null)
		{
			return;
		}
		m_Params.Add(param2);
		if (param3 == null)
		{
			return;
		}
		m_Params.Add(param3);
		if (param4 == null)
		{
			return;
		}
		m_Params.Add(param4);
		if (param5 != null)
		{
			m_Params.Add(param5);
			if (param6 != null)
			{
				m_Params.Add(param6);
			}
		}
	}

	public void SetLangString(string group, long langKey, params object[] param)
	{
		m_Group = group;
		m_LangKey = langKey;
		m_Params.Clear();
		if (param != null && param.Length > 0)
		{
			if (m_Params == null)
			{
				m_Params = new List<object>();
			}
			m_Params.AddRange(param);
		}
	}

	public override string ToString()
	{
		return Value;
	}

	private void OnReset()
	{
		m_Group = null;
		m_LangKey = 0L;
		foreach (object item in m_Params)
		{
			if (item is FormatLangString fls)
			{
				Free(fls);
			}
		}
		m_Params.Clear();
	}
}
