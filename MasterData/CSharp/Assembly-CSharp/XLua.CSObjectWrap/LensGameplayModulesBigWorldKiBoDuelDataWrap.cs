using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldKiBoDuelDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(KiBoDuelData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 1, 1);
		Utils.RegisterFunc(L, -2, "guid2EntityIdDict", _g_get_guid2EntityIdDict);
		Utils.RegisterFunc(L, -1, "guid2EntityIdDict", _s_set_guid2EntityIdDict);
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
			if (LuaRef.lua_gettop(L) == 1)
			{
				KiBoDuelData o = new KiBoDuelData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.KiBoDuelData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid2EntityIdDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoDuelData kiBoDuelData = (KiBoDuelData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, kiBoDuelData.guid2EntityIdDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid2EntityIdDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((KiBoDuelData)objectTranslator.FastGetCSObj(L, 1)).guid2EntityIdDict = (Dictionary<ulong, int>)objectTranslator.GetObject(L, 2, typeof(Dictionary<ulong, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
