using System;
using Lens.Gameplay.Tools;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsTimelineSignalListenerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineSignalListener);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "SetHandler", _m_SetHandler);
		Utils.RegisterFunc(L, -3, "OnReceiveSignal", _m_OnReceiveSignal);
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
				TimelineSignalListener o = new TimelineSignalListener();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.TimelineSignalListener constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineSignalListener timelineSignalListener = (TimelineSignalListener)objectTranslator.FastGetCSObj(L, 1);
			Action<string> handler = objectTranslator.GetDelegate<Action<string>>(L, 2);
			timelineSignalListener.SetHandler(handler);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReceiveSignal(IntPtr L)
	{
		try
		{
			TimelineSignalListener timelineSignalListener = (TimelineSignalListener)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string msg = Lua.lua_tostring(L, 2);
			timelineSignalListener.OnReceiveSignal(msg);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
