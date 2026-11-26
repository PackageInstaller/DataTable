using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEventListHandler_3_SystemInt32LensGameplayModulesBigWorldPlayableAnimatorStateNotifyTypeSystemString_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EventListHandler<int, StateNotifyType, string>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 0, 0);
		Utils.RegisterFunc(L, -3, "Add", _m_Add);
		Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Invoke", _m_Invoke);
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
				EventListHandler<int, StateNotifyType, string> o = new EventListHandler<int, StateNotifyType, string>();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EventListHandler<int, Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType, string> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Add(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventListHandler<int, StateNotifyType, string> eventListHandler = (EventListHandler<int, StateNotifyType, string>)objectTranslator.FastGetCSObj(L, 1);
			Action<int, StateNotifyType, string> item = objectTranslator.GetDelegate<Action<int, StateNotifyType, string>>(L, 2);
			eventListHandler.Add(item);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventListHandler<int, StateNotifyType, string> eventListHandler = (EventListHandler<int, StateNotifyType, string>)objectTranslator.FastGetCSObj(L, 1);
			Action<int, StateNotifyType, string> item = objectTranslator.GetDelegate<Action<int, StateNotifyType, string>>(L, 2);
			eventListHandler.Remove(item);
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
			((EventListHandler<int, StateNotifyType, string>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Invoke(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventListHandler<int, StateNotifyType, string> eventListHandler = (EventListHandler<int, StateNotifyType, string>)objectTranslator.FastGetCSObj(L, 1);
			int value = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out StateNotifyType val);
			string parameter = Lua.lua_tostring(L, 4);
			eventListHandler.Invoke(value, val, parameter);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
