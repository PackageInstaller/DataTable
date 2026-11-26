using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUICollectionToolStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CollectionToolStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "CanUseCollectionTool", _m_CanUseCollectionTool);
		Utils.RegisterFunc(L, -3, "GetMaxUsableRarity", _m_GetMaxUsableRarity);
		Utils.RegisterFunc(L, -3, "HasUsableTool", _m_HasUsableTool);
		Utils.RegisterFunc(L, -3, "GetBestToolConfigId", _m_GetBestToolConfigId);
		Utils.RegisterFunc(L, -3, "RefreshUnlockState", _m_RefreshUnlockState);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "GetStore", _m_GetStore_xlua_st_);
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
				CollectionToolStore o = new CollectionToolStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.CollectionToolStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStore_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CollectionToolStore store = CollectionToolStore.GetStore();
			objectTranslator.Push(L, store);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((CollectionToolStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((CollectionToolStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanUseCollectionTool(IntPtr L)
	{
		try
		{
			bool value = ((CollectionToolStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanUseCollectionTool();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxUsableRarity(IntPtr L)
	{
		try
		{
			int maxUsableRarity = ((CollectionToolStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxUsableRarity();
			LuaRef.xlua_pushinteger(L, maxUsableRarity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasUsableTool(IntPtr L)
	{
		try
		{
			CollectionToolStore collectionToolStore = (CollectionToolStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int toolTypeId = LuaRef.xlua_tointeger(L, 2);
			bool value = collectionToolStore.HasUsableTool(toolTypeId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBestToolConfigId(IntPtr L)
	{
		try
		{
			CollectionToolStore collectionToolStore = (CollectionToolStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int toolTypeId = LuaRef.xlua_tointeger(L, 2);
			int bestToolConfigId = collectionToolStore.GetBestToolConfigId(toolTypeId);
			LuaRef.xlua_pushinteger(L, bestToolConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshUnlockState(IntPtr L)
	{
		try
		{
			CollectionToolStore collectionToolStore = (CollectionToolStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool dispatchEvent = LuaRef.lua_toboolean(L, 2);
				collectionToolStore.RefreshUnlockState(dispatchEvent);
				return 0;
			}
			if (num == 1)
			{
				collectionToolStore.RefreshUnlockState();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.CollectionToolStore.RefreshUnlockState!");
	}
}
