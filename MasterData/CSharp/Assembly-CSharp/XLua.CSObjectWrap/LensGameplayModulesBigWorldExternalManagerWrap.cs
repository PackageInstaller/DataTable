using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;
using YooAsset;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldExternalManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ExternalManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 15, 7, 7);
		Utils.RegisterFunc(L, -4, "LoadAssetByteAsync", _m_LoadAssetByteAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAssetByteSync", _m_LoadAssetByteSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadByteAsset", _m_LoadByteAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "GLoadAssetNew", _m_GLoadAssetNew_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAssetAsyncNew", _m_LoadAssetAsyncNew_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAssetSyncNew", _m_LoadAssetSyncNew_xlua_st_);
		Utils.RegisterFunc(L, -4, "GLoadAsset", _m_GLoadAsset_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAssetAsync", _m_LoadAssetAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadAssetSync", _m_LoadAssetSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "InstantiateAsync", _m_InstantiateAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "Destroy", _m_Destroy_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddEvent", _m_AddEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveEvent", _m_RemoveEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "DispatchEvent", _m_DispatchEvent_xlua_st_);
		Utils.RegisterFunc(L, -2, "loadAssetByteAsyncHandler", _g_get_loadAssetByteAsyncHandler);
		Utils.RegisterFunc(L, -2, "LoadAssetByteByteSyncHandler", _g_get_LoadAssetByteByteSyncHandler);
		Utils.RegisterFunc(L, -2, "loadAssetByteTaskHandler", _g_get_loadAssetByteTaskHandler);
		Utils.RegisterFunc(L, -2, "loadAssetAsyncHandler", _g_get_loadAssetAsyncHandler);
		Utils.RegisterFunc(L, -2, "loadAssetSyncHandler", _g_get_loadAssetSyncHandler);
		Utils.RegisterFunc(L, -2, "loadAssetAsyncHandlerNew", _g_get_loadAssetAsyncHandlerNew);
		Utils.RegisterFunc(L, -2, "loadAssetSyncHandlerNew", _g_get_loadAssetSyncHandlerNew);
		Utils.RegisterFunc(L, -1, "loadAssetByteAsyncHandler", _s_set_loadAssetByteAsyncHandler);
		Utils.RegisterFunc(L, -1, "LoadAssetByteByteSyncHandler", _s_set_LoadAssetByteByteSyncHandler);
		Utils.RegisterFunc(L, -1, "loadAssetByteTaskHandler", _s_set_loadAssetByteTaskHandler);
		Utils.RegisterFunc(L, -1, "loadAssetAsyncHandler", _s_set_loadAssetAsyncHandler);
		Utils.RegisterFunc(L, -1, "loadAssetSyncHandler", _s_set_loadAssetSyncHandler);
		Utils.RegisterFunc(L, -1, "loadAssetAsyncHandlerNew", _s_set_loadAssetAsyncHandlerNew);
		Utils.RegisterFunc(L, -1, "loadAssetSyncHandlerNew", _s_set_loadAssetSyncHandlerNew);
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
				ExternalManager o = new ExternalManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ExternalManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((ExternalManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((ExternalManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAssetByteAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			Action<byte[]> objHandler = objectTranslator.GetDelegate<Action<byte[]>>(L, 2);
			AssetOperation assetOperation = ExternalManager.LoadAssetByteAsync(path, objHandler);
			objectTranslator.Push(L, assetOperation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAssetByteSync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				byte[] str = ExternalManager.LoadAssetByteSync(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<byte[]>>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				Action<byte[]> objHandler = objectTranslator.GetDelegate<Action<byte[]>>(L, 2);
				ExternalManager.LoadAssetByteSync(path, objHandler);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ExternalManager.LoadAssetByteSync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadByteAsset_xlua_st_(IntPtr L)
	{
		try
		{
			byte[] str = ExternalManager.LoadByteAsset(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GLoadAssetNew_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<UnityEngine.Object, AssetOperation>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3) && objectTranslator.Assignable<LoadPriority>(L, 4))
			{
				string path = Lua.lua_tostring(L, 1);
				Action<UnityEngine.Object, AssetOperation> objHandler = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v);
				objectTranslator.Get(L, 4, out LoadPriority v2);
				AssetOperation assetOperation = ExternalManager.GLoadAssetNew(path, objHandler, v, v2);
				objectTranslator.Push(L, assetOperation);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<UnityEngine.Object, AssetOperation>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3))
			{
				string path2 = Lua.lua_tostring(L, 1);
				Action<UnityEngine.Object, AssetOperation> objHandler2 = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v3);
				AssetOperation assetOperation2 = ExternalManager.GLoadAssetNew(path2, objHandler2, v3);
				objectTranslator.Push(L, assetOperation2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<UnityEngine.Object, AssetOperation>>(L, 2))
			{
				string path3 = Lua.lua_tostring(L, 1);
				Action<UnityEngine.Object, AssetOperation> objHandler3 = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
				AssetOperation assetOperation3 = ExternalManager.GLoadAssetNew(path3, objHandler3);
				objectTranslator.Push(L, assetOperation3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ExternalManager.GLoadAssetNew!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAssetAsyncNew_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<UnityEngine.Object, AssetOperation>>(L, 2) && objectTranslator.Assignable<LoadPriority>(L, 3))
			{
				string path = Lua.lua_tostring(L, 1);
				Action<UnityEngine.Object, AssetOperation> objHandler = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
				objectTranslator.Get(L, 3, out LoadPriority v);
				AssetOperation assetOperation = ExternalManager.LoadAssetAsyncNew(path, objHandler, v);
				objectTranslator.Push(L, assetOperation);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<UnityEngine.Object, AssetOperation>>(L, 2))
			{
				string path2 = Lua.lua_tostring(L, 1);
				Action<UnityEngine.Object, AssetOperation> objHandler2 = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
				AssetOperation assetOperation2 = ExternalManager.LoadAssetAsyncNew(path2, objHandler2);
				objectTranslator.Push(L, assetOperation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ExternalManager.LoadAssetAsyncNew!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAssetSyncNew_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			Action<UnityEngine.Object, AssetOperation> objHandler = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
			AssetOperation assetOperation = ExternalManager.LoadAssetSyncNew(path, objHandler);
			objectTranslator.Push(L, assetOperation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GLoadAsset_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<UnityEngine.Object, AssetOperation>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3))
			{
				string path = Lua.lua_tostring(L, 1);
				Action<UnityEngine.Object, AssetOperation> objHandler = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v);
				AssetOperation assetOperation = ExternalManager.GLoadAsset(path, objHandler, v);
				objectTranslator.Push(L, assetOperation);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<UnityEngine.Object, AssetOperation>>(L, 2))
			{
				string path2 = Lua.lua_tostring(L, 1);
				Action<UnityEngine.Object, AssetOperation> objHandler2 = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
				AssetOperation assetOperation2 = ExternalManager.GLoadAsset(path2, objHandler2);
				objectTranslator.Push(L, assetOperation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ExternalManager.GLoadAsset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAssetAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			Action<UnityEngine.Object, AssetOperation> objHandler = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
			AssetOperation assetOperation = ExternalManager.LoadAssetAsync(path, objHandler);
			objectTranslator.Push(L, assetOperation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAssetSync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string path = Lua.lua_tostring(L, 1);
			Action<UnityEngine.Object, AssetOperation> objHandler = objectTranslator.GetDelegate<Action<UnityEngine.Object, AssetOperation>>(L, 2);
			AssetOperation assetOperation = ExternalManager.LoadAssetSync(path, objHandler);
			objectTranslator.Push(L, assetOperation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InstantiateAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<CancellationToken?>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Transform>(L, 4))
			{
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out CancellationToken? v);
				UniTask<UnityEngine.Object> uniTask = ExternalManager.InstantiateAsync(isHighPriority: LuaRef.lua_toboolean(L, 3), parent: (Transform)objectTranslator.GetObject(L, 4, typeof(Transform)), obj: obj, _token: v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<CancellationToken?>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				UnityEngine.Object obj2 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out CancellationToken? v2);
				UniTask<UnityEngine.Object> uniTask2 = ExternalManager.InstantiateAsync(isHighPriority: LuaRef.lua_toboolean(L, 3), obj: obj2, _token: v2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<CancellationToken?>(L, 2))
			{
				UnityEngine.Object obj3 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out CancellationToken? v3);
				UniTask<UnityEngine.Object> uniTask3 = ExternalManager.InstantiateAsync(obj3, v3);
				objectTranslator.Push(L, uniTask3);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				UniTask<UnityEngine.Object> uniTask4 = ExternalManager.InstantiateAsync((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				objectTranslator.Push(L, uniTask4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ExternalManager.InstantiateAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy_xlua_st_(IntPtr L)
	{
		try
		{
			ExternalManager.Destroy((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(UnityEngine.Object)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EExternalEventType val);
			Action<BaseEventArgs> action = objectTranslator.GetDelegate<Action<BaseEventArgs>>(L, 2);
			ExternalManager.AddEvent(val, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EExternalEventType val);
			Action<BaseEventArgs> action = objectTranslator.GetDelegate<Action<BaseEventArgs>>(L, 2);
			ExternalManager.RemoveEvent(val, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EExternalEventType>(L, 1) && objectTranslator.Assignable<BaseEventArgs>(L, 2))
			{
				objectTranslator.Get(L, 1, out EExternalEventType val);
				BaseEventArgs arg = (BaseEventArgs)objectTranslator.GetObject(L, 2, typeof(BaseEventArgs));
				ExternalManager.DispatchEvent(val, arg);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EExternalEventType>(L, 1))
			{
				objectTranslator.Get(L, 1, out EExternalEventType val2);
				ExternalManager.DispatchEvent(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ExternalManager.DispatchEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadAssetByteAsyncHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ExternalManager.loadAssetByteAsyncHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LoadAssetByteByteSyncHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ExternalManager.LoadAssetByteByteSyncHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadAssetByteTaskHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ExternalManager.loadAssetByteTaskHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadAssetAsyncHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ExternalManager.loadAssetAsyncHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadAssetSyncHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ExternalManager.loadAssetSyncHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadAssetAsyncHandlerNew(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ExternalManager.loadAssetAsyncHandlerNew);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadAssetSyncHandlerNew(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ExternalManager.loadAssetSyncHandlerNew);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadAssetByteAsyncHandler(IntPtr L)
	{
		try
		{
			ExternalManager.loadAssetByteAsyncHandler = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ExternalManager.LoadAssetByteAsyncHandler>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LoadAssetByteByteSyncHandler(IntPtr L)
	{
		try
		{
			ExternalManager.LoadAssetByteByteSyncHandler = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ExternalManager.LoadAssetByteSyncHandler>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadAssetByteTaskHandler(IntPtr L)
	{
		try
		{
			ExternalManager.loadAssetByteTaskHandler = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Func<string, byte[]>>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadAssetAsyncHandler(IntPtr L)
	{
		try
		{
			ExternalManager.loadAssetAsyncHandler = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ExternalManager.LoadAssetAsyncHandler>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadAssetSyncHandler(IntPtr L)
	{
		try
		{
			ExternalManager.loadAssetSyncHandler = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ExternalManager.LoadAssetAsyncHandler>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadAssetAsyncHandlerNew(IntPtr L)
	{
		try
		{
			ExternalManager.loadAssetAsyncHandlerNew = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ExternalManager.LoadAssetAsyncHandlerNew>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadAssetSyncHandlerNew(IntPtr L)
	{
		try
		{
			ExternalManager.loadAssetSyncHandlerNew = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ExternalManager.LoadAssetAsyncHandlerNew>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
