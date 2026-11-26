using System;
using System.Collections.Generic;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Task;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayActWaitActWaitManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ActWaitManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 0, 0);
		Utils.RegisterFunc(L, -3, "NeedCreateQueue", _m_NeedCreateQueue);
		Utils.RegisterFunc(L, -3, "GetActWaitIsRunning", _m_GetActWaitIsRunning);
		Utils.RegisterFunc(L, -3, "GetCacheHandle", _m_GetCacheHandle);
		Utils.RegisterFunc(L, -3, "ClosePageCutIn", _m_ClosePageCutIn);
		Utils.RegisterFunc(L, -3, "CreateFractalQueue", _m_CreateFractalQueue);
		Utils.RegisterFunc(L, -3, "StopFractalQueue", _m_StopFractalQueue);
		Utils.RegisterFunc(L, -3, "CreateFractalData", _m_CreateFractalData);
		Utils.RegisterFunc(L, -3, "ShowDialogType", _m_ShowDialogType);
		Utils.RegisterFunc(L, -3, "RemoveDialogType", _m_RemoveDialogType);
		Utils.RegisterFunc(L, -3, "ShowPageMask", _m_ShowPageMask);
		Utils.RegisterFunc(L, -3, "ClosePageMaskUI", _m_ClosePageMaskUI);
		Utils.RegisterFunc(L, -3, "CloseTaskMaskTemp", _m_CloseTaskMaskTemp);
		Utils.RegisterFunc(L, -3, "RestoreTaskMask", _m_RestoreTaskMask);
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
				ActWaitManager o = new ActWaitManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.ActWait.ActWaitManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NeedCreateQueue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ActWaitManager actWaitManager = (ActWaitManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EActWaitCreateOrigin v);
			List<ActWaitGroupData> groups = (List<ActWaitGroupData>)objectTranslator.GetObject(L, 3, typeof(List<ActWaitGroupData>));
			ActWaitQueEnd queEnd = (ActWaitQueEnd)objectTranslator.GetObject(L, 4, typeof(ActWaitQueEnd));
			actWaitManager.NeedCreateQueue(v, groups, queEnd);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActWaitIsRunning(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ActWaitManager actWaitManager = (ActWaitManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EActWaitCreateOrigin>(L, 2))
			{
				objectTranslator.Get(L, 2, out EActWaitCreateOrigin v);
				bool actWaitIsRunning = actWaitManager.GetActWaitIsRunning(v);
				LuaRef.lua_pushboolean(L, actWaitIsRunning);
				return 1;
			}
			if (num == 1)
			{
				bool actWaitIsRunning2 = actWaitManager.GetActWaitIsRunning();
				LuaRef.lua_pushboolean(L, actWaitIsRunning2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.ActWait.ActWaitManager.GetActWaitIsRunning!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCacheHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ActWaitManager actWaitManager = (ActWaitManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EActWaitCreateOrigin v);
			List<ActWaitGroupData> cacheHandle = actWaitManager.GetCacheHandle(v);
			objectTranslator.Push(L, cacheHandle);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClosePageCutIn(IntPtr L)
	{
		try
		{
			((ActWaitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClosePageCutIn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateFractalQueue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ActWaitManager actWaitManager = (ActWaitManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<List<ActWaitGroupData>>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				List<ActWaitGroupData> groups = (List<ActWaitGroupData>)objectTranslator.GetObject(L, 2, typeof(List<ActWaitGroupData>));
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				bool forceStop = LuaRef.lua_toboolean(L, 4);
				long n = actWaitManager.CreateFractalQueue(groups, callback, forceStop);
				LuaRef.lua_pushint64(L, n);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<List<ActWaitGroupData>>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				List<ActWaitGroupData> groups2 = (List<ActWaitGroupData>)objectTranslator.GetObject(L, 2, typeof(List<ActWaitGroupData>));
				Action<bool> callback2 = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				long n2 = actWaitManager.CreateFractalQueue(groups2, callback2);
				LuaRef.lua_pushint64(L, n2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.ActWait.ActWaitManager.CreateFractalQueue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopFractalQueue(IntPtr L)
	{
		try
		{
			ActWaitManager actWaitManager = (ActWaitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				long sId = LuaRef.lua_toint64(L, 2);
				bool forceStop = LuaRef.lua_toboolean(L, 3);
				bool value = actWaitManager.StopFractalQueue(sId, forceStop);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)))
			{
				long sId2 = LuaRef.lua_toint64(L, 2);
				bool value2 = actWaitManager.StopFractalQueue(sId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.ActWait.ActWaitManager.StopFractalQueue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateFractalData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ActWaitManager actWaitManager = (ActWaitManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EActWaitObjectType v);
			IWait o = actWaitManager.CreateFractalData(v);
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowDialogType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ActWaitManager actWaitManager = (ActWaitManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EDialogType v);
			actWaitManager.ShowDialogType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDialogType(IntPtr L)
	{
		try
		{
			((ActWaitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveDialogType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowPageMask(IntPtr L)
	{
		try
		{
			ActWaitManager actWaitManager = (ActWaitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isWhite = LuaRef.lua_toboolean(L, 2);
				actWaitManager.ShowPageMask(isWhite);
				return 0;
			}
			switch (num)
			{
			case 1:
				actWaitManager.ShowPageMask();
				return 0;
			case 5:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
				{
					float fadeInTime = (float)LuaRef.lua_tonumber(L, 2);
					float stayTime = (float)LuaRef.lua_tonumber(L, 3);
					float fadeOutTime = (float)LuaRef.lua_tonumber(L, 4);
					bool isWhite2 = LuaRef.lua_toboolean(L, 5);
					actWaitManager.ShowPageMask(fadeInTime, stayTime, fadeOutTime, isWhite2);
					return 0;
				}
				break;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				float fadeInTime2 = (float)LuaRef.lua_tonumber(L, 2);
				float stayTime2 = (float)LuaRef.lua_tonumber(L, 3);
				float fadeOutTime2 = (float)LuaRef.lua_tonumber(L, 4);
				actWaitManager.ShowPageMask(fadeInTime2, stayTime2, fadeOutTime2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.ActWait.ActWaitManager.ShowPageMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClosePageMaskUI(IntPtr L)
	{
		try
		{
			((ActWaitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClosePageMaskUI();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseTaskMaskTemp(IntPtr L)
	{
		try
		{
			((ActWaitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CloseTaskMaskTemp();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RestoreTaskMask(IntPtr L)
	{
		try
		{
			((ActWaitManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RestoreTaskMask();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
