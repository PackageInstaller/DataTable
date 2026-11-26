using System;
using Lens.Gameplay.Managers;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersPhotoManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PhotoManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 0, 0);
		Utils.RegisterFunc(L, -3, "LoadHeadTex", _m_LoadHeadTex);
		Utils.RegisterFunc(L, -3, "LoadDefaultTextureByType", _m_LoadDefaultTextureByType);
		Utils.RegisterFunc(L, -3, "LoadDefaultTextureBySex", _m_LoadDefaultTextureBySex);
		Utils.RegisterFunc(L, -3, "GetHeadTexFilePath", _m_GetHeadTexFilePath);
		Utils.RegisterFunc(L, -3, "DownloadHeadTexure", _m_DownloadHeadTexure);
		Utils.RegisterFunc(L, -3, "GetScreenShotHead", _m_GetScreenShotHead);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 16, 0, 0);
		Utils.RegisterFunc(L, -4, "GetTexture2DByPath", _m_GetTexture2DByPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTexutre2DFromRes", _m_GetTexutre2DFromRes_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReleaseTexture", _m_ReleaseTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveResTextureToFile", _m_SaveResTextureToFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveTexture2DByPath", _m_SaveTexture2DByPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaCheTexture2DByKey", _m_CaCheTexture2DByKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetCacheTexture", _m_TryGetCacheTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeleteFile", _m_DeleteFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureScreenByRT", _m_CaptureScreenByRT_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveTexture2DToGallery", _m_SaveTexture2DToGallery_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearPhotoTempDir", _m_ClearPhotoTempDir_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveTexture2DToLocalJpg", _m_SaveTexture2DToLocalJpg_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveImageBytes2Local", _m_SaveImageBytes2Local_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveTexture2DBytesToGallery", _m_SaveTexture2DBytesToGallery_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveVideoToGallery", _m_SaveVideoToGallery_xlua_st_);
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
				PhotoManager o = new PhotoManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadHeadTex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoManager photoManager = (PhotoManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<PlayerBasicInfo>(L, 6))
			{
				string name = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				string customPath = Lua.lua_tostring(L, 4);
				string cdnPath = Lua.lua_tostring(L, 5);
				PlayerBasicInfo playerBaseInfo = (PlayerBasicInfo)objectTranslator.GetObject(L, 6, typeof(PlayerBasicInfo));
				photoManager.LoadHeadTex(name, callback, customPath, cdnPath, playerBaseInfo);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback2 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				string customPath2 = Lua.lua_tostring(L, 4);
				string cdnPath2 = Lua.lua_tostring(L, 5);
				photoManager.LoadHeadTex(name2, callback2, customPath2, cdnPath2);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string name3 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback3 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				string customPath3 = Lua.lua_tostring(L, 4);
				photoManager.LoadHeadTex(name3, callback3, customPath3);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3))
			{
				string name4 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback4 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				photoManager.LoadHeadTex(name4, callback4);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name5 = Lua.lua_tostring(L, 2);
				photoManager.LoadHeadTex(name5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.LoadHeadTex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadDefaultTextureByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoManager photoManager = (PhotoManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && objectTranslator.Assignable<PlayerBasicInfo>(L, 4))
			{
				string typeIdentifier = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				PlayerBasicInfo playerBaseInfo = (PlayerBasicInfo)objectTranslator.GetObject(L, 4, typeof(PlayerBasicInfo));
				photoManager.LoadDefaultTextureByType(typeIdentifier, callback, playerBaseInfo);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3))
			{
				string typeIdentifier2 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback2 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				photoManager.LoadDefaultTextureByType(typeIdentifier2, callback2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string typeIdentifier3 = Lua.lua_tostring(L, 2);
				photoManager.LoadDefaultTextureByType(typeIdentifier3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.LoadDefaultTextureByType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadDefaultTextureBySex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoManager photoManager = (PhotoManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string typeIdentifier = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				uint sex = LuaRef.xlua_touint(L, 4);
				photoManager.LoadDefaultTextureBySex(typeIdentifier, callback, sex);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3))
			{
				string typeIdentifier2 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback2 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				photoManager.LoadDefaultTextureBySex(typeIdentifier2, callback2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string typeIdentifier3 = Lua.lua_tostring(L, 2);
				photoManager.LoadDefaultTextureBySex(typeIdentifier3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.LoadDefaultTextureBySex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeadTexFilePath(IntPtr L)
	{
		try
		{
			PhotoManager photoManager = (PhotoManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			string customPath = Lua.lua_tostring(L, 3);
			string headTexFilePath = photoManager.GetHeadTexFilePath(name, customPath);
			Lua.lua_pushstring(L, headTexFilePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DownloadHeadTexure(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoManager photoManager = (PhotoManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				string cdnPath = Lua.lua_tostring(L, 4);
				string savePath = Lua.lua_tostring(L, 5);
				photoManager.DownloadHeadTexure(name, callback, cdnPath, savePath);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback2 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				string cdnPath2 = Lua.lua_tostring(L, 4);
				photoManager.DownloadHeadTexure(name2, callback2, cdnPath2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3))
			{
				string name3 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback3 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				photoManager.DownloadHeadTexure(name3, callback3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name4 = Lua.lua_tostring(L, 2);
				photoManager.DownloadHeadTexure(name4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.DownloadHeadTexure!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetScreenShotHead(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoManager photoManager = (PhotoManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string url = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				string cdnPath = Lua.lua_tostring(L, 4);
				string savePath = Lua.lua_tostring(L, 5);
				photoManager.GetScreenShotHead(url, callback, cdnPath, savePath);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string url2 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback2 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				string cdnPath2 = Lua.lua_tostring(L, 4);
				photoManager.GetScreenShotHead(url2, callback2, cdnPath2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 3))
			{
				string url3 = Lua.lua_tostring(L, 2);
				Action<Texture2D> callback3 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 3);
				photoManager.GetScreenShotHead(url3, callback3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string url4 = Lua.lua_tostring(L, 2);
				photoManager.GetScreenShotHead(url4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.GetScreenShotHead!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTexture2DByPath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 2))
			{
				string imgPath = Lua.lua_tostring(L, 1);
				Action<Texture2D> callback = objectTranslator.GetDelegate<Action<Texture2D>>(L, 2);
				PhotoManager.GetTexture2DByPath(imgPath, callback);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				PhotoManager.GetTexture2DByPath(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.GetTexture2DByPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTexutre2DFromRes_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 2))
			{
				string imgPath = Lua.lua_tostring(L, 1);
				Action<Texture2D> callback = objectTranslator.GetDelegate<Action<Texture2D>>(L, 2);
				PhotoManager.GetTexutre2DFromRes(imgPath, callback);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				PhotoManager.GetTexutre2DFromRes(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.GetTexutre2DFromRes!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleaseTexture_xlua_st_(IntPtr L)
	{
		try
		{
			PhotoManager.ReleaseTexture((Texture2D)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Texture2D)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveResTextureToFile_xlua_st_(IntPtr L)
	{
		try
		{
			string imgPath = Lua.lua_tostring(L, 1);
			string filePath = Lua.lua_tostring(L, 2);
			PhotoManager.SaveResTextureToFile(imgPath, filePath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveTexture2DByPath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Texture2D>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string filePath = Lua.lua_tostring(L, 1);
				Texture2D t2d = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
				bool linear = LuaRef.lua_toboolean(L, 3);
				PhotoManager.SaveTexture2DByPath(filePath, t2d, linear);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Texture2D>(L, 2))
			{
				string filePath2 = Lua.lua_tostring(L, 1);
				Texture2D t2d2 = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
				PhotoManager.SaveTexture2DByPath(filePath2, t2d2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.SaveTexture2DByPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaCheTexture2DByKey_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string key = Lua.lua_tostring(L, 1);
			Texture2D tex = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
			PhotoManager.CaCheTexture2DByKey(key, tex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetCacheTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = PhotoManager.TryGetCacheTexture(Lua.lua_tostring(L, 1), out var tex);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, tex);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeleteFile_xlua_st_(IntPtr L)
	{
		try
		{
			PhotoManager.DeleteFile(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureScreenByRT_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D o = PhotoManager.CaptureScreenByRT();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveTexture2DToGallery_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Texture2D>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<NativeGallery.MediaSaveCallback>(L, 3))
			{
				Texture2D texture = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
				string filePath = Lua.lua_tostring(L, 2);
				NativeGallery.MediaSaveCallback callback = objectTranslator.GetDelegate<NativeGallery.MediaSaveCallback>(L, 3);
				PhotoManager.SaveTexture2DToGallery(texture, filePath, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Texture2D>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				Texture2D texture2 = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
				string filePath2 = Lua.lua_tostring(L, 2);
				PhotoManager.SaveTexture2DToGallery(texture2, filePath2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.SaveTexture2DToGallery!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearPhotoTempDir_xlua_st_(IntPtr L)
	{
		try
		{
			PhotoManager.ClearPhotoTempDir(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveTexture2DToLocalJpg_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Texture2D>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Texture2D texture = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
				string filePath = Lua.lua_tostring(L, 2);
				int quality = LuaRef.xlua_tointeger(L, 3);
				bool value = PhotoManager.SaveTexture2DToLocalJpg(texture, filePath, quality);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Texture2D>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				Texture2D texture2 = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
				string filePath2 = Lua.lua_tostring(L, 2);
				bool value2 = PhotoManager.SaveTexture2DToLocalJpg(texture2, filePath2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.SaveTexture2DToLocalJpg!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveImageBytes2Local_xlua_st_(IntPtr L)
	{
		try
		{
			byte[] bytes = Lua.lua_tobytes(L, 1);
			string filePath = Lua.lua_tostring(L, 2);
			bool value = PhotoManager.SaveImageBytes2Local(bytes, filePath);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveTexture2DBytesToGallery_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<NativeGallery.MediaSaveCallback>(L, 3))
			{
				byte[] bytes = Lua.lua_tobytes(L, 1);
				string filePath = Lua.lua_tostring(L, 2);
				NativeGallery.MediaSaveCallback callback = objectTranslator.GetDelegate<NativeGallery.MediaSaveCallback>(L, 3);
				PhotoManager.SaveTexture2DBytesToGallery(bytes, filePath, callback);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				byte[] bytes2 = Lua.lua_tobytes(L, 1);
				string filePath2 = Lua.lua_tostring(L, 2);
				PhotoManager.SaveTexture2DBytesToGallery(bytes2, filePath2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.SaveTexture2DBytesToGallery!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveVideoToGallery_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<NativeGallery.MediaSaveCallback>(L, 3))
			{
				string existingMediaPath = Lua.lua_tostring(L, 1);
				string fileName = Lua.lua_tostring(L, 2);
				NativeGallery.MediaSaveCallback callback = objectTranslator.GetDelegate<NativeGallery.MediaSaveCallback>(L, 3);
				PhotoManager.SaveVideoToGallery(existingMediaPath, fileName, callback);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string existingMediaPath2 = Lua.lua_tostring(L, 1);
				string fileName2 = Lua.lua_tostring(L, 2);
				PhotoManager.SaveVideoToGallery(existingMediaPath2, fileName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.PhotoManager.SaveVideoToGallery!");
	}
}
