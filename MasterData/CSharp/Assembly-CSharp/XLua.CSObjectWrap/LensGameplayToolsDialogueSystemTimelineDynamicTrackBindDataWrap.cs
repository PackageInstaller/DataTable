using System;
using Lens.Gameplay.Tools.DialogueSystem;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsDialogueSystemTimelineDynamicTrackBindDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineDynamicTrackBindData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 1, 1);
		Utils.RegisterFunc(L, -2, "streamName", _g_get_streamName);
		Utils.RegisterFunc(L, -1, "streamName", _s_set_streamName);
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
				TimelineDynamicTrackBindData o = new TimelineDynamicTrackBindData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.DialogueSystem.TimelineDynamicTrackBindData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_streamName(IntPtr L)
	{
		try
		{
			TimelineDynamicTrackBindData timelineDynamicTrackBindData = (TimelineDynamicTrackBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineDynamicTrackBindData.streamName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_streamName(IntPtr L)
	{
		try
		{
			((TimelineDynamicTrackBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).streamName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
