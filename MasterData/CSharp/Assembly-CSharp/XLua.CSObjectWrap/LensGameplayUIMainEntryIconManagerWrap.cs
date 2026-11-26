using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIMainEntryIconManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MainEntryIconManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterFunc(L, -4, "BindEntry", _m_BindEntry_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnbindOwner", _m_UnbindOwner_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.UI.MainEntryIconManager does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindEntry_xlua_st_(IntPtr L)
	{
		try
		{
			LuaTable owner = (LuaTable)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaTable));
			int systemId = LuaRef.xlua_tointeger(L, 2);
			string bindKey = Lua.lua_tostring(L, 3);
			MainEntryIconManager.BindEntry(owner, systemId, bindKey);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnbindOwner_xlua_st_(IntPtr L)
	{
		try
		{
			MainEntryIconManager.UnbindOwner(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(object)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
