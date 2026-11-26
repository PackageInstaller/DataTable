using System;
using Azur.Gameplay;
using Lens.Framework.Core;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTagStateManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TagStateManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "CreateState", _m_CreateState_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReleaseState", _m_ReleaseState_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddGlobalTag", _m_AddGlobalTag_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveGlobalTag", _m_RemoveGlobalTag_xlua_st_);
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
				TagStateManager o = new TagStateManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.TagStateManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagStateManager tagStateManager = (TagStateManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<TagStateManager>.Options>(L, 2))
			{
				Singleton<TagStateManager>.Options options = (Singleton<TagStateManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<TagStateManager>.Options));
				tagStateManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				tagStateManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.TagStateManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagState o = TagStateManager.CreateState(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseState_xlua_st_(IntPtr L)
	{
		try
		{
			TagStateManager.ReleaseState((TagState)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(TagState)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddGlobalTag_xlua_st_(IntPtr L)
	{
		try
		{
			TagStateManager.AddGlobalTag(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveGlobalTag_xlua_st_(IntPtr L)
	{
		try
		{
			TagStateManager.RemoveGlobalTag(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
