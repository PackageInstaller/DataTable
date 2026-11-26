using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTexture2DWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Texture2D);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 21, 14, 3);
		Utils.RegisterFunc(L, -3, "Compress", _m_Compress);
		Utils.RegisterFunc(L, -3, "ClearRequestedMipmapLevel", _m_ClearRequestedMipmapLevel);
		Utils.RegisterFunc(L, -3, "IsRequestedMipmapLevelLoaded", _m_IsRequestedMipmapLevelLoaded);
		Utils.RegisterFunc(L, -3, "ClearMinimumMipmapLevel", _m_ClearMinimumMipmapLevel);
		Utils.RegisterFunc(L, -3, "UpdateExternalTexture", _m_UpdateExternalTexture);
		Utils.RegisterFunc(L, -3, "GetRawTextureData", _m_GetRawTextureData);
		Utils.RegisterFunc(L, -3, "GetPixels", _m_GetPixels);
		Utils.RegisterFunc(L, -3, "GetPixels32", _m_GetPixels32);
		Utils.RegisterFunc(L, -3, "PackTextures", _m_PackTextures);
		Utils.RegisterFunc(L, -3, "SetPixel", _m_SetPixel);
		Utils.RegisterFunc(L, -3, "SetPixels", _m_SetPixels);
		Utils.RegisterFunc(L, -3, "GetPixel", _m_GetPixel);
		Utils.RegisterFunc(L, -3, "GetPixelBilinear", _m_GetPixelBilinear);
		Utils.RegisterFunc(L, -3, "LoadRawTextureData", _m_LoadRawTextureData);
		Utils.RegisterFunc(L, -3, "Apply", _m_Apply);
		Utils.RegisterFunc(L, -3, "Reinitialize", _m_Reinitialize);
		Utils.RegisterFunc(L, -3, "ReadPixels", _m_ReadPixels);
		Utils.RegisterFunc(L, -3, "SetPixels32", _m_SetPixels32);
		Utils.RegisterFunc(L, -3, "ToSprite", _m_ToSprite);
		Utils.RegisterFunc(L, -3, "ReleaseTexture", _m_ReleaseTexture);
		Utils.RegisterFunc(L, -3, "ReScale", _m_ReScale);
		Utils.RegisterFunc(L, -2, "format", _g_get_format);
		Utils.RegisterFunc(L, -2, "ignoreMipmapLimit", _g_get_ignoreMipmapLimit);
		Utils.RegisterFunc(L, -2, "mipmapLimitGroup", _g_get_mipmapLimitGroup);
		Utils.RegisterFunc(L, -2, "activeMipmapLimit", _g_get_activeMipmapLimit);
		Utils.RegisterFunc(L, -2, "isReadable", _g_get_isReadable);
		Utils.RegisterFunc(L, -2, "vtOnly", _g_get_vtOnly);
		Utils.RegisterFunc(L, -2, "streamingMipmaps", _g_get_streamingMipmaps);
		Utils.RegisterFunc(L, -2, "streamingMipmapsPriority", _g_get_streamingMipmapsPriority);
		Utils.RegisterFunc(L, -2, "requestedMipmapLevel", _g_get_requestedMipmapLevel);
		Utils.RegisterFunc(L, -2, "minimumMipmapLevel", _g_get_minimumMipmapLevel);
		Utils.RegisterFunc(L, -2, "calculatedMipmapLevel", _g_get_calculatedMipmapLevel);
		Utils.RegisterFunc(L, -2, "desiredMipmapLevel", _g_get_desiredMipmapLevel);
		Utils.RegisterFunc(L, -2, "loadingMipmapLevel", _g_get_loadingMipmapLevel);
		Utils.RegisterFunc(L, -2, "loadedMipmapLevel", _g_get_loadedMipmapLevel);
		Utils.RegisterFunc(L, -1, "ignoreMipmapLimit", _s_set_ignoreMipmapLimit);
		Utils.RegisterFunc(L, -1, "requestedMipmapLevel", _s_set_requestedMipmapLevel);
		Utils.RegisterFunc(L, -1, "minimumMipmapLevel", _s_set_minimumMipmapLevel);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 6, 0);
		Utils.RegisterFunc(L, -4, "CreateExternalTexture", _m_CreateExternalTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "GenerateAtlas", _m_GenerateAtlas_xlua_st_);
		Utils.RegisterFunc(L, -2, "whiteTexture", _g_get_whiteTexture);
		Utils.RegisterFunc(L, -2, "blackTexture", _g_get_blackTexture);
		Utils.RegisterFunc(L, -2, "redTexture", _g_get_redTexture);
		Utils.RegisterFunc(L, -2, "grayTexture", _g_get_grayTexture);
		Utils.RegisterFunc(L, -2, "linearGrayTexture", _g_get_linearGrayTexture);
		Utils.RegisterFunc(L, -2, "normalTexture", _g_get_normalTexture);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<DefaultFormat>(L, 4) && objectTranslator.Assignable<TextureCreationFlags>(L, 5))
			{
				int width = LuaRef.xlua_tointeger(L, 2);
				int height = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out DefaultFormat v);
				objectTranslator.Get(L, 5, out TextureCreationFlags v2);
				Texture2D o = new Texture2D(width, height, v, v2);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<DefaultFormat>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<TextureCreationFlags>(L, 6))
			{
				int width2 = LuaRef.xlua_tointeger(L, 2);
				int height2 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out DefaultFormat v3);
				int mipCount = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out TextureCreationFlags v4);
				Texture2D o2 = new Texture2D(width2, height2, v3, mipCount, v4);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<DefaultFormat>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<TextureCreationFlags>(L, 7))
			{
				int width3 = LuaRef.xlua_tointeger(L, 2);
				int height3 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out DefaultFormat v5);
				int mipCount2 = LuaRef.xlua_tointeger(L, 5);
				string mipmapLimitGroupName = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out TextureCreationFlags v6);
				Texture2D o3 = new Texture2D(width3, height3, v5, mipCount2, mipmapLimitGroupName, v6);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<GraphicsFormat>(L, 4) && objectTranslator.Assignable<TextureCreationFlags>(L, 5))
			{
				int width4 = LuaRef.xlua_tointeger(L, 2);
				int height4 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out GraphicsFormat v7);
				objectTranslator.Get(L, 5, out TextureCreationFlags v8);
				Texture2D o4 = new Texture2D(width4, height4, v7, v8);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<GraphicsFormat>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<TextureCreationFlags>(L, 6))
			{
				int width5 = LuaRef.xlua_tointeger(L, 2);
				int height5 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out GraphicsFormat v9);
				int mipCount3 = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out TextureCreationFlags v10);
				Texture2D o5 = new Texture2D(width5, height5, v9, mipCount3, v10);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<GraphicsFormat>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<TextureCreationFlags>(L, 7))
			{
				int width6 = LuaRef.xlua_tointeger(L, 2);
				int height6 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out GraphicsFormat v11);
				int mipCount4 = LuaRef.xlua_tointeger(L, 5);
				string mipmapLimitGroupName2 = Lua.lua_tostring(L, 6);
				objectTranslator.Get(L, 7, out TextureCreationFlags v12);
				Texture2D o6 = new Texture2D(width6, height6, v11, mipCount4, mipmapLimitGroupName2, v12);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				int width7 = LuaRef.xlua_tointeger(L, 2);
				int height7 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out TextureFormat v13);
				Texture2D o7 = new Texture2D(mipCount: LuaRef.xlua_tointeger(L, 5), linear: LuaRef.lua_toboolean(L, 6), width: width7, height: height7, textureFormat: v13);
				objectTranslator.Push(L, o7);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				int width8 = LuaRef.xlua_tointeger(L, 2);
				int height8 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out TextureFormat v14);
				Texture2D o8 = new Texture2D(mipCount: LuaRef.xlua_tointeger(L, 5), linear: LuaRef.lua_toboolean(L, 6), createUninitialized: LuaRef.lua_toboolean(L, 7), width: width8, height: height8, textureFormat: v14);
				objectTranslator.Push(L, o8);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 9 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && (Lua.lua_isnil(L, 9) || LuaRef.lua_type(L, 9) == LuaTypes.LUA_TSTRING))
			{
				int width9 = LuaRef.xlua_tointeger(L, 2);
				int height9 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out TextureFormat v15);
				Texture2D o9 = new Texture2D(mipCount: LuaRef.xlua_tointeger(L, 5), linear: LuaRef.lua_toboolean(L, 6), createUninitialized: LuaRef.lua_toboolean(L, 7), ignoreMipmapLimit: LuaRef.lua_toboolean(L, 8), mipmapLimitGroupName: Lua.lua_tostring(L, 9), width: width9, height: height9, textureFormat: v15);
				objectTranslator.Push(L, o9);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				int width10 = LuaRef.xlua_tointeger(L, 2);
				int height10 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out TextureFormat v16);
				Texture2D o10 = new Texture2D(mipChain: LuaRef.lua_toboolean(L, 5), linear: LuaRef.lua_toboolean(L, 6), width: width10, height: height10, textureFormat: v16);
				objectTranslator.Push(L, o10);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				int width11 = LuaRef.xlua_tointeger(L, 2);
				int height11 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out TextureFormat v17);
				Texture2D o11 = new Texture2D(mipChain: LuaRef.lua_toboolean(L, 5), linear: LuaRef.lua_toboolean(L, 6), createUninitialized: LuaRef.lua_toboolean(L, 7), width: width11, height: height11, textureFormat: v17);
				objectTranslator.Push(L, o11);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int width12 = LuaRef.xlua_tointeger(L, 2);
				int height12 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out TextureFormat v18);
				Texture2D o12 = new Texture2D(mipChain: LuaRef.lua_toboolean(L, 5), width: width12, height: height12, textureFormat: v18);
				objectTranslator.Push(L, o12);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int width13 = LuaRef.xlua_tointeger(L, 2);
				int height13 = LuaRef.xlua_tointeger(L, 3);
				Texture2D o13 = new Texture2D(width13, height13);
				objectTranslator.Push(L, o13);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Compress(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool highQuality = LuaRef.lua_toboolean(L, 2);
			texture2D.Compress(highQuality);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearRequestedMipmapLevel(IntPtr L)
	{
		try
		{
			((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearRequestedMipmapLevel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRequestedMipmapLevelLoaded(IntPtr L)
	{
		try
		{
			bool value = ((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRequestedMipmapLevelLoaded();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearMinimumMipmapLevel(IntPtr L)
	{
		try
		{
			((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearMinimumMipmapLevel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateExternalTexture(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			IntPtr nativeTex = LuaRef.lua_touserdata(L, 2);
			texture2D.UpdateExternalTexture(nativeTex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRawTextureData(IntPtr L)
	{
		try
		{
			byte[] rawTextureData = ((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRawTextureData();
			Lua.lua_pushstring(L, rawTextureData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPixels(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
			{
				Color[] pixels2 = texture2D.GetPixels();
				objectTranslator.Push(L, pixels2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int miplevel = LuaRef.xlua_tointeger(L, 2);
					Color[] pixels = texture2D.GetPixels(miplevel);
					objectTranslator.Push(L, pixels);
					return 1;
				}
				break;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int x = LuaRef.xlua_tointeger(L, 2);
				int y = LuaRef.xlua_tointeger(L, 3);
				int blockWidth = LuaRef.xlua_tointeger(L, 4);
				int blockHeight = LuaRef.xlua_tointeger(L, 5);
				Color[] pixels3 = texture2D.GetPixels(x, y, blockWidth, blockHeight);
				objectTranslator.Push(L, pixels3);
				return 1;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				int x2 = LuaRef.xlua_tointeger(L, 2);
				int y2 = LuaRef.xlua_tointeger(L, 3);
				int blockWidth2 = LuaRef.xlua_tointeger(L, 4);
				int blockHeight2 = LuaRef.xlua_tointeger(L, 5);
				int miplevel2 = LuaRef.xlua_tointeger(L, 6);
				Color[] pixels4 = texture2D.GetPixels(x2, y2, blockWidth2, blockHeight2, miplevel2);
				objectTranslator.Push(L, pixels4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixels!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPixels32(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				Color32[] pixels2 = texture2D.GetPixels32();
				objectTranslator.Push(L, pixels2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int miplevel = LuaRef.xlua_tointeger(L, 2);
					Color32[] pixels = texture2D.GetPixels32(miplevel);
					objectTranslator.Push(L, pixels);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixels32!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PackTextures(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Texture2D[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Texture2D[] textures = (Texture2D[])objectTranslator.GetObject(L, 2, typeof(Texture2D[]));
				int padding = LuaRef.xlua_tointeger(L, 3);
				Rect[] o = texture2D.PackTextures(textures, padding);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<Texture2D[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				Texture2D[] textures2 = (Texture2D[])objectTranslator.GetObject(L, 2, typeof(Texture2D[]));
				int padding2 = LuaRef.xlua_tointeger(L, 3);
				int maximumAtlasSize = LuaRef.xlua_tointeger(L, 4);
				Rect[] o2 = texture2D.PackTextures(textures2, padding2, maximumAtlasSize);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Texture2D[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				Texture2D[] textures3 = (Texture2D[])objectTranslator.GetObject(L, 2, typeof(Texture2D[]));
				int padding3 = LuaRef.xlua_tointeger(L, 3);
				int maximumAtlasSize2 = LuaRef.xlua_tointeger(L, 4);
				bool makeNoLongerReadable = LuaRef.lua_toboolean(L, 5);
				Rect[] o3 = texture2D.PackTextures(textures3, padding3, maximumAtlasSize2, makeNoLongerReadable);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.PackTextures!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateExternalTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int width = LuaRef.xlua_tointeger(L, 1);
			int height = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out TextureFormat v);
			Texture2D o = Texture2D.CreateExternalTexture(mipChain: LuaRef.lua_toboolean(L, 4), linear: LuaRef.lua_toboolean(L, 5), nativeTex: LuaRef.lua_touserdata(L, 6), width: width, height: height, format: v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPixel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Color>(L, 4))
			{
				int x = LuaRef.xlua_tointeger(L, 2);
				int y = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out Color val);
				texture2D.SetPixel(x, y, val);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Color>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int x2 = LuaRef.xlua_tointeger(L, 2);
				int y2 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out Color val2);
				int mipLevel = LuaRef.xlua_tointeger(L, 5);
				texture2D.SetPixel(x2, y2, val2, mipLevel);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.SetPixel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPixels(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Color[]>(L, 2))
			{
				Color[] pixels = (Color[])objectTranslator.GetObject(L, 2, typeof(Color[]));
				texture2D.SetPixels(pixels);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Color[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Color[] colors = (Color[])objectTranslator.GetObject(L, 2, typeof(Color[]));
				int miplevel = LuaRef.xlua_tointeger(L, 3);
				texture2D.SetPixels(colors, miplevel);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Color[]>(L, 6))
			{
				int x = LuaRef.xlua_tointeger(L, 2);
				int y = LuaRef.xlua_tointeger(L, 3);
				int blockWidth = LuaRef.xlua_tointeger(L, 4);
				int blockHeight = LuaRef.xlua_tointeger(L, 5);
				Color[] colors2 = (Color[])objectTranslator.GetObject(L, 6, typeof(Color[]));
				texture2D.SetPixels(x, y, blockWidth, blockHeight, colors2);
				return 0;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Color[]>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				int x2 = LuaRef.xlua_tointeger(L, 2);
				int y2 = LuaRef.xlua_tointeger(L, 3);
				int blockWidth2 = LuaRef.xlua_tointeger(L, 4);
				int blockHeight2 = LuaRef.xlua_tointeger(L, 5);
				Color[] colors3 = (Color[])objectTranslator.GetObject(L, 6, typeof(Color[]));
				int miplevel2 = LuaRef.xlua_tointeger(L, 7);
				texture2D.SetPixels(x2, y2, blockWidth2, blockHeight2, colors3, miplevel2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.SetPixels!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPixel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int x = LuaRef.xlua_tointeger(L, 2);
				int y = LuaRef.xlua_tointeger(L, 3);
				Color pixel = texture2D.GetPixel(x, y);
				objectTranslator.PushUnityEngineColor(L, pixel);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int x2 = LuaRef.xlua_tointeger(L, 2);
				int y2 = LuaRef.xlua_tointeger(L, 3);
				int mipLevel = LuaRef.xlua_tointeger(L, 4);
				Color pixel2 = texture2D.GetPixel(x2, y2, mipLevel);
				objectTranslator.PushUnityEngineColor(L, pixel2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPixelBilinear(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float u = (float)LuaRef.lua_tonumber(L, 2);
				float v = (float)LuaRef.lua_tonumber(L, 3);
				Color pixelBilinear = texture2D.GetPixelBilinear(u, v);
				objectTranslator.PushUnityEngineColor(L, pixelBilinear);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				float u2 = (float)LuaRef.lua_tonumber(L, 2);
				float v2 = (float)LuaRef.lua_tonumber(L, 3);
				int mipLevel = LuaRef.xlua_tointeger(L, 4);
				Color pixelBilinear2 = texture2D.GetPixelBilinear(u2, v2, mipLevel);
				objectTranslator.PushUnityEngineColor(L, pixelBilinear2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.GetPixelBilinear!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadRawTextureData(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TLIGHTUSERDATA == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				IntPtr data = LuaRef.lua_touserdata(L, 2);
				int size = LuaRef.xlua_tointeger(L, 3);
				texture2D.LoadRawTextureData(data, size);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				byte[] data2 = Lua.lua_tobytes(L, 2);
				texture2D.LoadRawTextureData(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.LoadRawTextureData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Apply(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
				texture2D.Apply();
				return 0;
			case 2:
				if (LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
				{
					bool updateMipmaps = LuaRef.lua_toboolean(L, 2);
					texture2D.Apply(updateMipmaps);
					return 0;
				}
				break;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				bool updateMipmaps2 = LuaRef.lua_toboolean(L, 2);
				bool makeNoLongerReadable = LuaRef.lua_toboolean(L, 3);
				texture2D.Apply(updateMipmaps2, makeNoLongerReadable);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.Apply!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reinitialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int width = LuaRef.xlua_tointeger(L, 2);
				int height = LuaRef.xlua_tointeger(L, 3);
				bool value = texture2D.Reinitialize(width, height);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<TextureFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int width2 = LuaRef.xlua_tointeger(L, 2);
				int height2 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out TextureFormat v);
				bool hasMipMap = LuaRef.lua_toboolean(L, 5);
				bool value2 = texture2D.Reinitialize(width2, height2, v, hasMipMap);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<GraphicsFormat>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int width3 = LuaRef.xlua_tointeger(L, 2);
				int height3 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out GraphicsFormat v2);
				bool hasMipMap2 = LuaRef.lua_toboolean(L, 5);
				bool value3 = texture2D.Reinitialize(width3, height3, v2, hasMipMap2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.Reinitialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadPixels(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Rect>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Rect v);
				int destX = LuaRef.xlua_tointeger(L, 3);
				int destY = LuaRef.xlua_tointeger(L, 4);
				texture2D.ReadPixels(v, destX, destY);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<Rect>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Rect v2);
				int destX2 = LuaRef.xlua_tointeger(L, 3);
				int destY2 = LuaRef.xlua_tointeger(L, 4);
				bool recalculateMipMaps = LuaRef.lua_toboolean(L, 5);
				texture2D.ReadPixels(v2, destX2, destY2, recalculateMipMaps);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.ReadPixels!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GenerateAtlas_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2[] sizes = (Vector2[])objectTranslator.GetObject(L, 1, typeof(Vector2[]));
			int padding = LuaRef.xlua_tointeger(L, 2);
			int atlasSize = LuaRef.xlua_tointeger(L, 3);
			List<Rect> results = (List<Rect>)objectTranslator.GetObject(L, 4, typeof(List<Rect>));
			bool value = Texture2D.GenerateAtlas(sizes, padding, atlasSize, results);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPixels32(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Color32[]>(L, 2))
			{
				Color32[] pixels = (Color32[])objectTranslator.GetObject(L, 2, typeof(Color32[]));
				texture2D.SetPixels32(pixels);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Color32[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Color32[] colors = (Color32[])objectTranslator.GetObject(L, 2, typeof(Color32[]));
				int miplevel = LuaRef.xlua_tointeger(L, 3);
				texture2D.SetPixels32(colors, miplevel);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Color32[]>(L, 6))
			{
				int x = LuaRef.xlua_tointeger(L, 2);
				int y = LuaRef.xlua_tointeger(L, 3);
				int blockWidth = LuaRef.xlua_tointeger(L, 4);
				int blockHeight = LuaRef.xlua_tointeger(L, 5);
				Color32[] colors2 = (Color32[])objectTranslator.GetObject(L, 6, typeof(Color32[]));
				texture2D.SetPixels32(x, y, blockWidth, blockHeight, colors2);
				return 0;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Color32[]>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				int x2 = LuaRef.xlua_tointeger(L, 2);
				int y2 = LuaRef.xlua_tointeger(L, 3);
				int blockWidth2 = LuaRef.xlua_tointeger(L, 4);
				int blockHeight2 = LuaRef.xlua_tointeger(L, 5);
				Color32[] colors3 = (Color32[])objectTranslator.GetObject(L, 6, typeof(Color32[]));
				int miplevel2 = LuaRef.xlua_tointeger(L, 7);
				texture2D.SetPixels32(x2, y2, blockWidth2, blockHeight2, colors3, miplevel2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Texture2D.SetPixels32!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToSprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Sprite o = ((Texture2D)objectTranslator.FastGetCSObj(L, 1)).ToSprite();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseTexture(IntPtr L)
	{
		try
		{
			((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleaseTexture();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D source = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			int newWidth = LuaRef.xlua_tointeger(L, 2);
			int newHeight = LuaRef.xlua_tointeger(L, 3);
			Texture2D o = source.ReScale(newWidth, newHeight);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_format(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D texture2D = (Texture2D)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, texture2D.format);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreMipmapLimit(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, texture2D.ignoreMipmapLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mipmapLimitGroup(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, texture2D.mipmapLimitGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_activeMipmapLimit(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.activeMipmapLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_whiteTexture(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Texture2D.whiteTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blackTexture(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Texture2D.blackTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_redTexture(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Texture2D.redTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_grayTexture(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Texture2D.grayTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_linearGrayTexture(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Texture2D.linearGrayTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalTexture(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Texture2D.normalTexture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isReadable(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, texture2D.isReadable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_vtOnly(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, texture2D.vtOnly);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_streamingMipmaps(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, texture2D.streamingMipmaps);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_streamingMipmapsPriority(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.streamingMipmapsPriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_requestedMipmapLevel(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.requestedMipmapLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_minimumMipmapLevel(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.minimumMipmapLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_calculatedMipmapLevel(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.calculatedMipmapLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_desiredMipmapLevel(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.desiredMipmapLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadingMipmapLevel(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.loadingMipmapLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadedMipmapLevel(IntPtr L)
	{
		try
		{
			Texture2D texture2D = (Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, texture2D.loadedMipmapLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreMipmapLimit(IntPtr L)
	{
		try
		{
			((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreMipmapLimit = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_requestedMipmapLevel(IntPtr L)
	{
		try
		{
			((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).requestedMipmapLevel = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_minimumMipmapLevel(IntPtr L)
	{
		try
		{
			((Texture2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minimumMipmapLevel = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
