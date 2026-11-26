using System;
using Azur.Gameplay.PlayerModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleFormationHeroWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FormationHero);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 7, 6);
		Utils.RegisterFunc(L, -3, "SetCreateData", _m_SetCreateData);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "ClearHeroEntity", _m_ClearHeroEntity);
		Utils.RegisterFunc(L, -3, "ClearPetEntity", _m_ClearPetEntity);
		Utils.RegisterFunc(L, -2, "index", _g_get_index);
		Utils.RegisterFunc(L, -2, "heroEntityId", _g_get_heroEntityId);
		Utils.RegisterFunc(L, -2, "petEntityId", _g_get_petEntityId);
		Utils.RegisterFunc(L, -2, "heroEntityCreateStatus", _g_get_heroEntityCreateStatus);
		Utils.RegisterFunc(L, -2, "petEntityCreateStatus", _g_get_petEntityCreateStatus);
		Utils.RegisterFunc(L, -2, "createData", _g_get_createData);
		Utils.RegisterFunc(L, -2, "switchStatus", _g_get_switchStatus);
		Utils.RegisterFunc(L, -1, "heroEntityId", _s_set_heroEntityId);
		Utils.RegisterFunc(L, -1, "petEntityId", _s_set_petEntityId);
		Utils.RegisterFunc(L, -1, "heroEntityCreateStatus", _s_set_heroEntityCreateStatus);
		Utils.RegisterFunc(L, -1, "petEntityCreateStatus", _s_set_petEntityCreateStatus);
		Utils.RegisterFunc(L, -1, "createData", _s_set_createData);
		Utils.RegisterFunc(L, -1, "switchStatus", _s_set_switchStatus);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				FormationHero o = new FormationHero(LuaRef.xlua_tointeger(L, 2));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationHero constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCreateData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			HeroCreateData createData = (HeroCreateData)objectTranslator.GetObject(L, 2, typeof(HeroCreateData));
			formationHero.SetCreateData(createData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearHeroEntity(IntPtr L)
	{
		try
		{
			((FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearHeroEntity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearPetEntity(IntPtr L)
	{
		try
		{
			((FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearPetEntity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_index(IntPtr L)
	{
		try
		{
			FormationHero formationHero = (FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, formationHero.index);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroEntityId(IntPtr L)
	{
		try
		{
			FormationHero formationHero = (FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, formationHero.heroEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petEntityId(IntPtr L)
	{
		try
		{
			FormationHero formationHero = (FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, formationHero.petEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroEntityCreateStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, formationHero.heroEntityCreateStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petEntityCreateStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, formationHero.petEntityCreateStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_createData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, formationHero.createData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, formationHero.heroSwitchStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroEntityId(IntPtr L)
	{
		try
		{
			((FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).heroEntityId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petEntityId(IntPtr L)
	{
		try
		{
			((FormationHero)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petEntityId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroEntityCreateStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EntityCreateStatus v);
			formationHero.heroEntityCreateStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petEntityCreateStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EntityCreateStatus v);
			formationHero.petEntityCreateStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_createData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FormationHero)objectTranslator.FastGetCSObj(L, 1)).createData = (HeroCreateData)objectTranslator.GetObject(L, 2, typeof(HeroCreateData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationHero formationHero = (FormationHero)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFormationHeroSwitchStatus v);
			formationHero.heroSwitchStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
