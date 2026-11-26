using System;
using Azur.Gameplay;
using Lens.Gameplay.Modules.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTagStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TagState);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 20, 7, 2);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "CheckFsmType", _m_CheckFsmType);
		Utils.RegisterFunc(L, -3, "TryActive", _m_TryActive);
		Utils.RegisterFunc(L, -3, "InternalActive", _m_InternalActive);
		Utils.RegisterFunc(L, -3, "Deactive", _m_Deactive);
		Utils.RegisterFunc(L, -3, "AddOwnedTags", _m_AddOwnedTags);
		Utils.RegisterFunc(L, -3, "RemoveOwnedTags", _m_RemoveOwnedTags);
		Utils.RegisterFunc(L, -3, "CheckOwnedTags", _m_CheckOwnedTags);
		Utils.RegisterFunc(L, -3, "CheckCanBeCanceledTags", _m_CheckCanBeCanceledTags);
		Utils.RegisterFunc(L, -3, "CheckDependenceTags", _m_CheckDependenceTags);
		Utils.RegisterFunc(L, -3, "CheckWaitTags", _m_CheckWaitTags);
		Utils.RegisterFunc(L, -3, "ContainsOwned", _m_ContainsOwned);
		Utils.RegisterFunc(L, -3, "ContainsDependence", _m_ContainsDependence);
		Utils.RegisterFunc(L, -3, "ContainsBlocked", _m_ContainsBlocked);
		Utils.RegisterFunc(L, -3, "ContainsWait", _m_ContainsWait);
		Utils.RegisterFunc(L, -3, "ContainsCanBeCanceled", _m_ContainsCanBeCanceled);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "GetLuaExecutor", _m_GetLuaExecutor);
		Utils.RegisterFunc(L, -3, "onActive", _e_onActive);
		Utils.RegisterFunc(L, -3, "onDeactive", _e_onDeactive);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "stateData", _g_get_stateData);
		Utils.RegisterFunc(L, -2, "tagContainer", _g_get_tagContainer);
		Utils.RegisterFunc(L, -2, "preFsmType", _g_get_preFsmType);
		Utils.RegisterFunc(L, -2, "curFsmType", _g_get_curFsmType);
		Utils.RegisterFunc(L, -2, "inActive", _g_get_inActive);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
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
				TagState o = new TagState();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.TagState constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			TagStateData stateData = (TagStateData)objectTranslator.GetObject(L, 2, typeof(TagStateData));
			GlobalTagContainer tagContainer = (GlobalTagContainer)objectTranslator.GetObject(L, 3, typeof(GlobalTagContainer));
			tagState.Init(stateData, tagContainer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckFsmType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ETagStateFsmType eTagStateFsmType = ((TagState)objectTranslator.FastGetCSObj(L, 1)).CheckFsmType();
			objectTranslator.Push(L, eTagStateFsmType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryActive(IntPtr L)
	{
		try
		{
			bool value = ((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryActive();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InternalActive(IntPtr L)
	{
		try
		{
			bool value = ((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InternalActive();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Deactive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EStateEndType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EStateEndType v);
				tagState.Deactive(v);
				return 0;
			}
			if (num == 1)
			{
				tagState.Deactive();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.TagState.Deactive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOwnedTags(IntPtr L)
	{
		try
		{
			((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddOwnedTags();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOwnedTags(IntPtr L)
	{
		try
		{
			((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveOwnedTags();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckOwnedTags(IntPtr L)
	{
		try
		{
			bool value = ((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckOwnedTags();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanBeCanceledTags(IntPtr L)
	{
		try
		{
			bool value = ((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckCanBeCanceledTags();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckDependenceTags(IntPtr L)
	{
		try
		{
			bool value = ((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckDependenceTags();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckWaitTags(IntPtr L)
	{
		try
		{
			bool value = ((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckWaitTags();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsOwned(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out GameplayTag v);
			bool value = tagState.ContainsOwned(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsDependence(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out GameplayTag v);
			bool value = tagState.ContainsDependence(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsBlocked(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out GameplayTag v);
			bool value = tagState.ContainsBlocked(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsWait(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out GameplayTag v);
			bool value = tagState.ContainsWait(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsCanBeCanceled(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out GameplayTag v);
			bool value = tagState.ContainsCanBeCanceled(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLuaExecutor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagStateLuaExecutor luaExecutor = ((TagState)objectTranslator.FastGetCSObj(L, 1)).GetLuaExecutor();
			objectTranslator.Push(L, luaExecutor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			TagState tagState = (TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, tagState.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			TagState tagState = (TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tagState.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tagState.stateData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tagContainer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tagState.tagContainer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preFsmType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tagState.preFsmType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curFsmType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tagState.curFsmType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inActive(IntPtr L)
	{
		try
		{
			TagState tagState = (TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, tagState.inActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((TagState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_onActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					tagState.onActive += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					tagState.onActive -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.TagState.onActive!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_onDeactive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			TagState tagState = (TagState)objectTranslator.FastGetCSObj(L, 1);
			Action<EStateEndType> action = objectTranslator.GetDelegate<Action<EStateEndType>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<Azur.Gameplay.EStateEndType>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					tagState.onDeactive += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					tagState.onDeactive -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.TagState.onDeactive!");
		return 0;
	}
}
