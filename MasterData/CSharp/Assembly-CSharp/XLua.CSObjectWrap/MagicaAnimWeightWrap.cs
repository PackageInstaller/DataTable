using System;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class MagicaAnimWeightWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MagicaAnimWeight);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "MagicaSwitchOff", _m_MagicaSwitchOff);
		Utils.RegisterFunc(L, -3, "MagicaSwitchOn", _m_MagicaSwitchOn);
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
				MagicaAnimWeight o = new MagicaAnimWeight();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MagicaAnimWeight constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MagicaSwitchOff(IntPtr L)
	{
		try
		{
			((MagicaAnimWeight)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MagicaSwitchOff();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MagicaSwitchOn(IntPtr L)
	{
		try
		{
			((MagicaAnimWeight)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MagicaSwitchOn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
