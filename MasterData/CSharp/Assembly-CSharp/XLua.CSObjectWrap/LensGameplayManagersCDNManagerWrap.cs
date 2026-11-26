using System;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersCDNManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CDNManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 10, 4, 4);
		Utils.RegisterFunc(L, -4, "RequestTmpTokenFromServer", _m_RequestTmpTokenFromServer_xlua_st_);
		Utils.RegisterFunc(L, -4, "DownLoadFromCdn", _m_DownLoadFromCdn_xlua_st_);
		Utils.RegisterFunc(L, -4, "InitCosXml", _m_InitCosXml_xlua_st_);
		Utils.RegisterFunc(L, -4, "TransferUploadBytes", _m_TransferUploadBytes_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetObject", _m_GetObject_xlua_st_);
		Utils.RegisterFunc(L, -4, "DownloadToTex", _m_DownloadToTex_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddSendAction", _m_AddSendAction_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddSuccessAction", _m_AddSuccessAction_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddFailedAction", _m_AddFailedAction_xlua_st_);
		Utils.RegisterFunc(L, -2, "sendAction", _g_get_sendAction);
		Utils.RegisterFunc(L, -2, "sucessAction", _g_get_sucessAction);
		Utils.RegisterFunc(L, -2, "failedAction", _g_get_failedAction);
		Utils.RegisterFunc(L, -2, "uploadFinishAction", _g_get_uploadFinishAction);
		Utils.RegisterFunc(L, -1, "sendAction", _s_set_sendAction);
		Utils.RegisterFunc(L, -1, "sucessAction", _s_set_sucessAction);
		Utils.RegisterFunc(L, -1, "failedAction", _s_set_failedAction);
		Utils.RegisterFunc(L, -1, "uploadFinishAction", _s_set_uploadFinishAction);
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
				CDNManager o = new CDNManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CDNManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			((CDNManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Ctor();
			return 0;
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
			((CDNManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestTmpTokenFromServer_xlua_st_(IntPtr L)
	{
		try
		{
			CDNManager.RequestTmpTokenFromServer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DownLoadFromCdn_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string keyPath = Lua.lua_tostring(L, 1);
			Action<byte[]> success = objectTranslator.GetDelegate<Action<byte[]>>(L, 2);
			Action<string> failed = objectTranslator.GetDelegate<Action<string>>(L, 3);
			CDNManager.DownLoadFromCdn(keyPath, success, failed);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitCosXml_xlua_st_(IntPtr L)
	{
		try
		{
			CDNManager.InitCosXml();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TransferUploadBytes_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 3) && objectTranslator.Assignable<Action<string>>(L, 4))
			{
				byte[] data = Lua.lua_tobytes(L, 1);
				string uploadKey = Lua.lua_tostring(L, 2);
				Action<string> success = objectTranslator.GetDelegate<Action<string>>(L, 3);
				Action<string> failed = objectTranslator.GetDelegate<Action<string>>(L, 4);
				CDNManager.TransferUploadBytes(data, uploadKey, success, failed);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				byte[] data2 = Lua.lua_tobytes(L, 1);
				string uploadKey2 = Lua.lua_tostring(L, 2);
				Action<string> success2 = objectTranslator.GetDelegate<Action<string>>(L, 3);
				CDNManager.TransferUploadBytes(data2, uploadKey2, success2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				byte[] data3 = Lua.lua_tobytes(L, 1);
				string uploadKey3 = Lua.lua_tostring(L, 2);
				CDNManager.TransferUploadBytes(data3, uploadKey3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CDNManager.TransferUploadBytes!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetObject_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<byte[]>>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string keyPath = Lua.lua_tostring(L, 1);
				Action<byte[]> success = objectTranslator.GetDelegate<Action<byte[]>>(L, 2);
				Action<string> failed = objectTranslator.GetDelegate<Action<string>>(L, 3);
				CDNManager.GetObject(keyPath, success, failed);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<byte[]>>(L, 2))
			{
				string keyPath2 = Lua.lua_tostring(L, 1);
				Action<byte[]> success2 = objectTranslator.GetDelegate<Action<byte[]>>(L, 2);
				CDNManager.GetObject(keyPath2, success2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				CDNManager.GetObject(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CDNManager.GetObject!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DownloadToTex_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string keyPath = Lua.lua_tostring(L, 1);
				Action<Texture2D> success = objectTranslator.GetDelegate<Action<Texture2D>>(L, 2);
				Action<string> failed = objectTranslator.GetDelegate<Action<string>>(L, 3);
				CDNManager.DownloadToTex(keyPath, success, failed);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 2))
			{
				string keyPath2 = Lua.lua_tostring(L, 1);
				Action<Texture2D> success2 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 2);
				CDNManager.DownloadToTex(keyPath2, success2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				CDNManager.DownloadToTex(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CDNManager.DownloadToTex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddSendAction_xlua_st_(IntPtr L)
	{
		try
		{
			CDNManager.AddSendAction(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddSuccessAction_xlua_st_(IntPtr L)
	{
		try
		{
			CDNManager.AddSuccessAction(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFailedAction_xlua_st_(IntPtr L)
	{
		try
		{
			CDNManager.AddFailedAction(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sendAction(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CDNManager.sendAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sucessAction(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CDNManager.sucessAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_failedAction(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CDNManager.failedAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uploadFinishAction(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CDNManager.uploadFinishAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sendAction(IntPtr L)
	{
		try
		{
			CDNManager.sendAction = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sucessAction(IntPtr L)
	{
		try
		{
			CDNManager.sucessAction = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_failedAction(IntPtr L)
	{
		try
		{
			CDNManager.failedAction = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_uploadFinishAction(IntPtr L)
	{
		try
		{
			CDNManager.uploadFinishAction = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
