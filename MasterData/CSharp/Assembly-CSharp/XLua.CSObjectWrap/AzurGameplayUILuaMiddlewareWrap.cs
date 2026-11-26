using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUILuaMiddlewareWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LuaMiddleware);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 17, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "InitLuaAdapter", _m_InitLuaAdapter);
		Utils.RegisterFunc(L, -3, "OnPreTrigger", _m_OnPreTrigger);
		Utils.RegisterFunc(L, -3, "OnPostTrigger", _m_OnPostTrigger);
		Utils.RegisterFunc(L, -3, "GetLuaOptions", _m_GetLuaOptions);
		Utils.RegisterFunc(L, -3, "InitLuaSubModuleConfig", _m_InitLuaSubModuleConfig);
		Utils.RegisterFunc(L, -3, "GetSubModuleConfig", _m_GetSubModuleConfig);
		Utils.RegisterFunc(L, -3, "InitLuaShorCutInputMap", _m_InitLuaShorCutInputMap);
		Utils.RegisterFunc(L, -3, "CreateModule", _m_CreateModule);
		Utils.RegisterFunc(L, -3, "CreatePage", _m_CreatePage);
		Utils.RegisterFunc(L, -3, "AddPageUpdateHandler", _m_AddPageUpdateHandler);
		Utils.RegisterFunc(L, -3, "RemovePageUpdateHandler", _m_RemovePageUpdateHandler);
		Utils.RegisterFunc(L, -3, "SendMsg", _m_SendMsg);
		Utils.RegisterFunc(L, -3, "CheckUIOpen", _m_CheckUIOpen);
		Utils.RegisterFunc(L, -3, "CreatePreviewNpcEntity", _m_CreatePreviewNpcEntity);
		Utils.RegisterFunc(L, -3, "GetPageLuaStatus", _m_GetPageLuaStatus);
		Utils.RegisterFunc(L, -3, "GetPageLuaBlendDefinition", _m_GetPageLuaBlendDefinition);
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
				LuaMiddleware o = new LuaMiddleware();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.LuaMiddleware constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((LuaMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitLuaAdapter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			LuaTable table = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			luaMiddleware.InitLuaAdapter(table);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPreTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			Page p = (Page)objectTranslator.GetObject(L, 3, typeof(Page));
			luaMiddleware.OnPreTrigger(v, p);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPostTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			Page p = (Page)objectTranslator.GetObject(L, 3, typeof(Page));
			luaMiddleware.OnPostTrigger(v, p);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLuaOptions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE))
			{
				LuaTable tab = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
				LuaUIOptions luaOptions = luaMiddleware.GetLuaOptions(tab);
				objectTranslator.Push(L, luaOptions);
				return 1;
			}
			if (num == 1)
			{
				LuaUIOptions luaOptions2 = luaMiddleware.GetLuaOptions();
				objectTranslator.Push(L, luaOptions2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.LuaMiddleware.GetLuaOptions!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitLuaSubModuleConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			LuaTable table = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			luaMiddleware.InitLuaSubModuleConfig(table);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSubModuleConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			string uiName = Lua.lua_tostring(L, 2);
			LuaTable subModuleConfig = luaMiddleware.GetSubModuleConfig(uiName);
			objectTranslator.Push(L, subModuleConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitLuaShorCutInputMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			LuaTable table = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			luaMiddleware.InitLuaShorCutInputMap(table);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			LuaTable o = luaMiddleware.CreateModule(name);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			string path = Lua.lua_tostring(L, 3);
			LuaTable o = luaMiddleware.CreatePage(name, path);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPageUpdateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			LuaTable scriptObject = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
			LuaFunction func = (LuaFunction)objectTranslator.GetObject(L, 4, typeof(LuaFunction));
			luaMiddleware.AddPageUpdateHandler(id, scriptObject, func);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePageUpdateHandler(IntPtr L)
	{
		try
		{
			LuaMiddleware luaMiddleware = (LuaMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			luaMiddleware.RemovePageUpdateHandler(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SendMsg(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			string msg = Lua.lua_tostring(L, 3);
			luaMiddleware.SendMsg(v, msg);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckUIOpen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			LuaTable tab = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
			bool value = luaMiddleware.CheckUIOpen(path, tab);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePreviewNpcEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<AvatarData>(L, 4) && objectTranslator.Assignable<string[]>(L, 5) && objectTranslator.Assignable<EUIEntityEntranceType>(L, 6))
			{
				int uid = LuaRef.xlua_tointeger(L, 2);
				GameObject go = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				_ = (AvatarData)objectTranslator.GetObject(L, 4, typeof(AvatarData));
				string[] needLoadedAnimaNameList = (string[])objectTranslator.GetObject(L, 5, typeof(string[]));
				objectTranslator.Get(L, 6, out EUIEntityEntranceType v);
				LuaTable o = luaMiddleware.CreatePreviewNpcEntity(uid, go, needLoadedAnimaNameList, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<AvatarData>(L, 4) && objectTranslator.Assignable<string[]>(L, 5))
			{
				int uid2 = LuaRef.xlua_tointeger(L, 2);
				GameObject go2 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				_ = (AvatarData)objectTranslator.GetObject(L, 4, typeof(AvatarData));
				string[] needLoadedAnimaNameList2 = (string[])objectTranslator.GetObject(L, 5, typeof(string[]));
				LuaTable o2 = luaMiddleware.CreatePreviewNpcEntity(uid2, go2, needLoadedAnimaNameList2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<GameObject>(L, 3) && objectTranslator.Assignable<AvatarData>(L, 4))
			{
				int uid3 = LuaRef.xlua_tointeger(L, 2);
				GameObject go3 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				_ = (AvatarData)objectTranslator.GetObject(L, 4, typeof(AvatarData));
				LuaTable o3 = luaMiddleware.CreatePreviewNpcEntity(uid3, go3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<GameObject>(L, 3))
			{
				int uid4 = LuaRef.xlua_tointeger(L, 2);
				GameObject go4 = (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject));
				LuaTable o4 = luaMiddleware.CreatePreviewNpcEntity(uid4, go4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.LuaMiddleware.CreatePreviewNpcEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageLuaStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			Page page = (Page)objectTranslator.GetObject(L, 2, typeof(Page));
			string pageLuaStatus = luaMiddleware.GetPageLuaStatus(page);
			Lua.lua_pushstring(L, pageLuaStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageLuaBlendDefinition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaMiddleware luaMiddleware = (LuaMiddleware)objectTranslator.FastGetCSObj(L, 1);
			Page page = (Page)objectTranslator.GetObject(L, 2, typeof(Page));
			LBlendDefinition pageLuaBlendDefinition = luaMiddleware.GetPageLuaBlendDefinition(page);
			objectTranslator.Push(L, pageLuaBlendDefinition);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
