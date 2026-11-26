using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using XLua.LuaDLL;
using YooAsset;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreAssetAssetManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AssetManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 19, 3, 1);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "HasAsset", _m_HasAsset);
		Utils.RegisterFunc(L, -3, "UnloadAllUnused", _m_UnloadAllUnused);
		Utils.RegisterFunc(L, -3, "DebugAllSuspiciousUsedAssets", _m_DebugAllSuspiciousUsedAssets);
		Utils.RegisterFunc(L, -3, "DisposeAllCachedReferences", _m_DisposeAllCachedReferences);
		Utils.RegisterFunc(L, -3, "ForEachCachedReferences", _m_ForEachCachedReferences);
		Utils.RegisterFunc(L, -3, "GetNewAssetCount", _m_GetNewAssetCount);
		Utils.RegisterFunc(L, -3, "GetAllNewAssetCaches", _m_GetAllNewAssetCaches);
		Utils.RegisterFunc(L, -3, "GetRendererGetMaterialCaches", _m_GetRendererGetMaterialCaches);
		Utils.RegisterFunc(L, -3, "NewTexture2D", _m_NewTexture2D);
		Utils.RegisterFunc(L, -3, "NewMaterial", _m_NewMaterial);
		Utils.RegisterFunc(L, -3, "NewMesh", _m_NewMesh);
		Utils.RegisterFunc(L, -3, "NewRenderTexture", _m_NewRenderTexture);
		Utils.RegisterFunc(L, -3, "DestroyNewAsset", _m_DestroyNewAsset);
		Utils.RegisterFunc(L, -3, "Instantiate", _m_Instantiate);
		Utils.RegisterFunc(L, -3, "DestroyInstantiatedObj", _m_DestroyInstantiatedObj);
		Utils.RegisterFunc(L, -3, "GetAssetHandleWrapper", _m_GetAssetHandleWrapper);
		Utils.RegisterFunc(L, -3, "FreeAssetHandleWrapper", _m_FreeAssetHandleWrapper);
		Utils.RegisterFunc(L, -2, "AssetLoadPriority", _g_get_AssetLoadPriority);
		Utils.RegisterFunc(L, -2, "LogUnloadAssetByGCInfo", _g_get_LogUnloadAssetByGCInfo);
		Utils.RegisterFunc(L, -2, "UnloadAssetByGCInfo", _g_get_UnloadAssetByGCInfo);
		Utils.RegisterFunc(L, -1, "LogUnloadAssetByGCInfo", _s_set_LogUnloadAssetByGCInfo);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 2, 1);
		Utils.RegisterFunc(L, -4, "CreateInstance", _m_CreateInstance_xlua_st_);
		Utils.RegisterFunc(L, -2, "Instance", _g_get_Instance);
		Utils.RegisterFunc(L, -2, "forceDisposeDelay", _g_get_forceDisposeDelay);
		Utils.RegisterFunc(L, -1, "forceDisposeDelay", _s_set_forceDisposeDelay);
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
				AssetManager o = new AssetManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.AssetManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager o = AssetManager.CreateInstance();
			objectTranslator.Push(L, o);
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
			((AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasAsset(IntPtr L)
	{
		try
		{
			AssetManager assetManager = (AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string address = Lua.lua_tostring(L, 2);
			bool value = assetManager.HasAsset(address);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnloadAllUnused(IntPtr L)
	{
		try
		{
			((AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnloadAllUnused();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DebugAllSuspiciousUsedAssets(IntPtr L)
	{
		try
		{
			((AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DebugAllSuspiciousUsedAssets();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeAllCachedReferences(IntPtr L)
	{
		try
		{
			((AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeAllCachedReferences();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForEachCachedReferences(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			Action<string, string, float, float> action = objectTranslator.GetDelegate<Action<string, string, float, float>>(L, 2);
			assetManager.ForEachCachedReferences(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNewAssetCount(IntPtr L)
	{
		try
		{
			int newAssetCount = ((AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetNewAssetCount();
			LuaRef.xlua_pushinteger(L, newAssetCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllNewAssetCaches(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyDictionary<object, AssetManager.NewAssetCache> allNewAssetCaches = ((AssetManager)objectTranslator.FastGetCSObj(L, 1)).GetAllNewAssetCaches();
			objectTranslator.PushAny(L, allNewAssetCaches);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRendererGetMaterialCaches(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyDictionary<Renderer, SharedList<(string, int, Material)>> rendererGetMaterialCaches = ((AssetManager)objectTranslator.FastGetCSObj(L, 1)).GetRendererGetMaterialCaches();
			objectTranslator.PushAny(L, rendererGetMaterialCaches);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NewTexture2D(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<TextureFormat>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				string owner = Lua.lua_tostring(L, 2);
				int width = LuaRef.xlua_tointeger(L, 3);
				int height = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out TextureFormat v);
				bool mipChain = LuaRef.lua_toboolean(L, 6);
				bool linear = LuaRef.lua_toboolean(L, 7);
				Texture2D o = assetManager.NewTexture2D(owner, width, height, v, mipChain, linear);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<TextureFormat>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string owner2 = Lua.lua_tostring(L, 2);
				int width2 = LuaRef.xlua_tointeger(L, 3);
				int height2 = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out TextureFormat v2);
				bool mipChain2 = LuaRef.lua_toboolean(L, 6);
				Texture2D o2 = assetManager.NewTexture2D(owner2, width2, height2, v2, mipChain2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<TextureFormat>(L, 5))
			{
				string owner3 = Lua.lua_tostring(L, 2);
				int width3 = LuaRef.xlua_tointeger(L, 3);
				int height3 = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out TextureFormat v3);
				Texture2D o3 = assetManager.NewTexture2D(owner3, width3, height3, v3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string owner4 = Lua.lua_tostring(L, 2);
				int width4 = LuaRef.xlua_tointeger(L, 3);
				int height4 = LuaRef.xlua_tointeger(L, 4);
				Texture2D o4 = assetManager.NewTexture2D(owner4, width4, height4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.AssetManager.NewTexture2D!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NewMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Shader>(L, 3))
			{
				string owner = Lua.lua_tostring(L, 2);
				Shader shader = (Shader)objectTranslator.GetObject(L, 3, typeof(Shader));
				Material o = assetManager.NewMaterial(owner, shader);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Material>(L, 3))
			{
				string owner2 = Lua.lua_tostring(L, 2);
				Material source = (Material)objectTranslator.GetObject(L, 3, typeof(Material));
				Material o2 = assetManager.NewMaterial(owner2, source);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.AssetManager.NewMaterial!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NewMesh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			string owner = Lua.lua_tostring(L, 2);
			Mesh o = assetManager.NewMesh(owner);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NewRenderTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string owner = Lua.lua_tostring(L, 2);
				int width = LuaRef.xlua_tointeger(L, 3);
				int height = LuaRef.xlua_tointeger(L, 4);
				int depth = LuaRef.xlua_tointeger(L, 5);
				RenderTexture o = assetManager.NewRenderTexture(owner, width, height, depth);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RenderTextureDescriptor>(L, 3))
			{
				string owner2 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out RenderTextureDescriptor v);
				RenderTexture o2 = assetManager.NewRenderTexture(owner2, v);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RenderTexture>(L, 3))
			{
				string owner3 = Lua.lua_tostring(L, 2);
				RenderTexture textureToCopy = (RenderTexture)objectTranslator.GetObject(L, 3, typeof(RenderTexture));
				RenderTexture o3 = assetManager.NewRenderTexture(owner3, textureToCopy);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<DefaultFormat>(L, 6))
			{
				string owner4 = Lua.lua_tostring(L, 2);
				int width2 = LuaRef.xlua_tointeger(L, 3);
				int height2 = LuaRef.xlua_tointeger(L, 4);
				int depth2 = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out DefaultFormat v2);
				RenderTexture o4 = assetManager.NewRenderTexture(owner4, width2, height2, depth2, v2);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<GraphicsFormat>(L, 6))
			{
				string owner5 = Lua.lua_tostring(L, 2);
				int width3 = LuaRef.xlua_tointeger(L, 3);
				int height3 = LuaRef.xlua_tointeger(L, 4);
				int depth3 = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out GraphicsFormat v3);
				RenderTexture o5 = assetManager.NewRenderTexture(owner5, width3, height3, depth3, v3);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<RenderTextureFormat>(L, 6))
			{
				string owner6 = Lua.lua_tostring(L, 2);
				int width4 = LuaRef.xlua_tointeger(L, 3);
				int height4 = LuaRef.xlua_tointeger(L, 4);
				int depth4 = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out RenderTextureFormat v4);
				RenderTexture o6 = assetManager.NewRenderTexture(owner6, width4, height4, depth4, v4);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<GraphicsFormat>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				string owner7 = Lua.lua_tostring(L, 2);
				int width5 = LuaRef.xlua_tointeger(L, 3);
				int height5 = LuaRef.xlua_tointeger(L, 4);
				int depth5 = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out GraphicsFormat v5);
				int mipCount = LuaRef.xlua_tointeger(L, 7);
				RenderTexture o7 = assetManager.NewRenderTexture(owner7, width5, height5, depth5, v5, mipCount);
				objectTranslator.Push(L, o7);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<RenderTextureFormat>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				string owner8 = Lua.lua_tostring(L, 2);
				int width6 = LuaRef.xlua_tointeger(L, 3);
				int height6 = LuaRef.xlua_tointeger(L, 4);
				int depth6 = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out RenderTextureFormat v6);
				int mipCount2 = LuaRef.xlua_tointeger(L, 7);
				RenderTexture o8 = assetManager.NewRenderTexture(owner8, width6, height6, depth6, v6, mipCount2);
				objectTranslator.Push(L, o8);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<GraphicsFormat>(L, 5) && objectTranslator.Assignable<GraphicsFormat>(L, 6))
			{
				string owner9 = Lua.lua_tostring(L, 2);
				int width7 = LuaRef.xlua_tointeger(L, 3);
				int height7 = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out GraphicsFormat v7);
				objectTranslator.Get(L, 6, out GraphicsFormat v8);
				RenderTexture o9 = assetManager.NewRenderTexture(owner9, width7, height7, v7, v8);
				objectTranslator.Push(L, o9);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<GraphicsFormat>(L, 5) && objectTranslator.Assignable<GraphicsFormat>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				string owner10 = Lua.lua_tostring(L, 2);
				int width8 = LuaRef.xlua_tointeger(L, 3);
				int height8 = LuaRef.xlua_tointeger(L, 4);
				objectTranslator.Get(L, 5, out GraphicsFormat v9);
				objectTranslator.Get(L, 6, out GraphicsFormat v10);
				int mipCount3 = LuaRef.xlua_tointeger(L, 7);
				RenderTexture o10 = assetManager.NewRenderTexture(owner10, width8, height8, v9, v10, mipCount3);
				objectTranslator.Push(L, o10);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<RenderTextureFormat>(L, 6) && objectTranslator.Assignable<RenderTextureReadWrite>(L, 7))
			{
				string owner11 = Lua.lua_tostring(L, 2);
				int width9 = LuaRef.xlua_tointeger(L, 3);
				int height9 = LuaRef.xlua_tointeger(L, 4);
				int depth7 = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out RenderTextureFormat v11);
				objectTranslator.Get(L, 7, out RenderTextureReadWrite v12);
				RenderTexture o11 = assetManager.NewRenderTexture(owner11, width9, height9, depth7, v11, v12);
				objectTranslator.Push(L, o11);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.AssetManager.NewRenderTexture!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyNewAsset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
			{
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
				assetManager.DestroyNewAsset(obj);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				UnityEngine.Object obj2 = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
				bool allowDestroyingAssets = LuaRef.lua_toboolean(L, 3);
				assetManager.DestroyNewAsset(obj2, allowDestroyingAssets);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.AssetManager.DestroyNewAsset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Instantiate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			string owner = Lua.lua_tostring(L, 2);
			UnityEngine.Object original = (UnityEngine.Object)objectTranslator.GetObject(L, 3, typeof(UnityEngine.Object));
			UnityEngine.Object o = assetManager.Instantiate(owner, original);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyInstantiatedObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
			assetManager.DestroyInstantiatedObj(obj);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAssetHandleWrapper(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AssetHandle>(L, 4) && objectTranslator.Assignable<EAssetOperationModule>(L, 5) && objectTranslator.Assignable<Action<AssetOperation>>(L, 6))
			{
				ulong id = LuaRef.lua_touint64(L, 2);
				string address = Lua.lua_tostring(L, 3);
				AssetHandle handle = (AssetHandle)objectTranslator.GetObject(L, 4, typeof(AssetHandle));
				objectTranslator.Get(L, 5, out EAssetOperationModule v);
				Action<AssetOperation> onComplete = objectTranslator.GetDelegate<Action<AssetOperation>>(L, 6);
				AssetManager.AssetHandleWrapper assetHandleWrapper = assetManager.GetAssetHandleWrapper(id, address, handle, v, onComplete);
				objectTranslator.Push(L, assetHandleWrapper);
				return 1;
			}
			if (num == 5 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AssetHandle>(L, 4) && objectTranslator.Assignable<EAssetOperationModule>(L, 5))
			{
				ulong id2 = LuaRef.lua_touint64(L, 2);
				string address2 = Lua.lua_tostring(L, 3);
				AssetHandle handle2 = (AssetHandle)objectTranslator.GetObject(L, 4, typeof(AssetHandle));
				objectTranslator.Get(L, 5, out EAssetOperationModule v2);
				AssetManager.AssetHandleWrapper assetHandleWrapper2 = assetManager.GetAssetHandleWrapper(id2, address2, handle2, v2);
				objectTranslator.Push(L, assetHandleWrapper2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.AssetManager.GetAssetHandleWrapper!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FreeAssetHandleWrapper(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			AssetManager.AssetHandleWrapper wrapper = (AssetManager.AssetHandleWrapper)objectTranslator.GetObject(L, 2, typeof(AssetManager.AssetHandleWrapper));
			assetManager.FreeAssetHandleWrapper(wrapper);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AssetManager.Instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AssetLoadPriority(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, assetManager.AssetLoadPriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LogUnloadAssetByGCInfo(IntPtr L)
	{
		try
		{
			AssetManager assetManager = (AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, assetManager.LogUnloadAssetByGCInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceDisposeDelay(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, AssetManager.forceDisposeDelay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UnloadAssetByGCInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetManager assetManager = (AssetManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, assetManager.UnloadAssetByGCInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LogUnloadAssetByGCInfo(IntPtr L)
	{
		try
		{
			((AssetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LogUnloadAssetByGCInfo = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_forceDisposeDelay(IntPtr L)
	{
		try
		{
			AssetManager.forceDisposeDelay = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
