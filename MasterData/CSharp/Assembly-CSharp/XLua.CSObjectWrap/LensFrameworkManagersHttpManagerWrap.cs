using System;
using System.Collections;
using BestHTTP;
using Lens.Framework.Managers;
using LitJson;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersHttpManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HttpManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 13, 0, 0);
		Utils.RegisterFunc(L, -4, "ClearCache", _m_ClearCache_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTimeout", _m_SetTimeout_xlua_st_);
		Utils.RegisterFunc(L, -4, "Get", _m_Get_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetData", _m_GetData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetText", _m_GetText_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetJson", _m_GetJson_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTexture", _m_GetTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "Post", _m_Post_xlua_st_);
		Utils.RegisterFunc(L, -4, "PostForData", _m_PostForData_xlua_st_);
		Utils.RegisterFunc(L, -4, "PostForText", _m_PostForText_xlua_st_);
		Utils.RegisterFunc(L, -4, "PostJsonForText", _m_PostJsonForText_xlua_st_);
		Utils.RegisterFunc(L, -4, "ConvertDataTime", _m_ConvertDataTime_xlua_st_);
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
				HttpManager o = new HttpManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCache_xlua_st_(IntPtr L)
	{
		try
		{
			HttpManager.ClearCache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeout_xlua_st_(IntPtr L)
	{
		try
		{
			HttpManager.SetTimeout((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Get_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<Action<HTTPResponse>>(L, 3) && objectTranslator.Assignable<Action<string>>(L, 4))
			{
				string url = Lua.lua_tostring(L, 1);
				object tag = objectTranslator.GetObject(L, 2, typeof(object));
				Action<HTTPResponse> onSuccess = objectTranslator.GetDelegate<Action<HTTPResponse>>(L, 3);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 4);
				HTTPRequest o = HttpManager.Get(url, tag, onSuccess, onFailure);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2) && objectTranslator.Assignable<Action<HTTPResponse>>(L, 3))
			{
				string url2 = Lua.lua_tostring(L, 1);
				object tag2 = objectTranslator.GetObject(L, 2, typeof(object));
				Action<HTTPResponse> onSuccess2 = objectTranslator.GetDelegate<Action<HTTPResponse>>(L, 3);
				HTTPRequest o2 = HttpManager.Get(url2, tag2, onSuccess2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2))
			{
				string url3 = Lua.lua_tostring(L, 1);
				object tag3 = objectTranslator.GetObject(L, 2, typeof(object));
				HTTPRequest o3 = HttpManager.Get(url3, tag3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest o4 = HttpManager.Get(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.Get!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<object>>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string url = Lua.lua_tostring(L, 1);
				Action<object> onSuccess = objectTranslator.GetDelegate<Action<object>>(L, 2);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 3);
				HTTPRequest data = HttpManager.GetData(url, onSuccess, onFailure);
				objectTranslator.Push(L, data);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<object>>(L, 2))
			{
				string url2 = Lua.lua_tostring(L, 1);
				Action<object> onSuccess2 = objectTranslator.GetDelegate<Action<object>>(L, 2);
				HTTPRequest data2 = HttpManager.GetData(url2, onSuccess2);
				objectTranslator.Push(L, data2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest data3 = HttpManager.GetData(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, data3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.GetData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string url = Lua.lua_tostring(L, 1);
				Action<string> onSuccess = objectTranslator.GetDelegate<Action<string>>(L, 2);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 3);
				HTTPRequest text = HttpManager.GetText(url, onSuccess, onFailure);
				objectTranslator.Push(L, text);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<string>>(L, 2))
			{
				string url2 = Lua.lua_tostring(L, 1);
				Action<string> onSuccess2 = objectTranslator.GetDelegate<Action<string>>(L, 2);
				HTTPRequest text2 = HttpManager.GetText(url2, onSuccess2);
				objectTranslator.Push(L, text2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest text3 = HttpManager.GetText(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, text3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.GetText!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetJson_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<JsonData>>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string url = Lua.lua_tostring(L, 1);
				Action<JsonData> onSuccess = objectTranslator.GetDelegate<Action<JsonData>>(L, 2);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 3);
				HTTPRequest json = HttpManager.GetJson(url, onSuccess, onFailure);
				objectTranslator.Push(L, json);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<JsonData>>(L, 2))
			{
				string url2 = Lua.lua_tostring(L, 1);
				Action<JsonData> onSuccess2 = objectTranslator.GetDelegate<Action<JsonData>>(L, 2);
				HTTPRequest json2 = HttpManager.GetJson(url2, onSuccess2);
				objectTranslator.Push(L, json2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest json3 = HttpManager.GetJson(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, json3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.GetJson!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string url = Lua.lua_tostring(L, 1);
				Action<Texture2D> onSuccess = objectTranslator.GetDelegate<Action<Texture2D>>(L, 2);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 3);
				HTTPRequest texture = HttpManager.GetTexture(url, onSuccess, onFailure);
				objectTranslator.Push(L, texture);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<Texture2D>>(L, 2))
			{
				string url2 = Lua.lua_tostring(L, 1);
				Action<Texture2D> onSuccess2 = objectTranslator.GetDelegate<Action<Texture2D>>(L, 2);
				HTTPRequest texture2 = HttpManager.GetTexture(url2, onSuccess2);
				objectTranslator.Push(L, texture2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest texture3 = HttpManager.GetTexture(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, texture3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.GetTexture!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Post_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<Action<HTTPResponse>>(L, 5) && objectTranslator.Assignable<Action<string>>(L, 6))
			{
				string url = Lua.lua_tostring(L, 1);
				IDictionary param = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				byte[] rawData = Lua.lua_tobytes(L, 3);
				object tag = objectTranslator.GetObject(L, 4, typeof(object));
				Action<HTTPResponse> onSuccess = objectTranslator.GetDelegate<Action<HTTPResponse>>(L, 5);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 6);
				HTTPRequest o = HttpManager.Post(url, param, rawData, tag, onSuccess, onFailure);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<Action<HTTPResponse>>(L, 5))
			{
				string url2 = Lua.lua_tostring(L, 1);
				IDictionary param2 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				byte[] rawData2 = Lua.lua_tobytes(L, 3);
				object tag2 = objectTranslator.GetObject(L, 4, typeof(object));
				Action<HTTPResponse> onSuccess2 = objectTranslator.GetDelegate<Action<HTTPResponse>>(L, 5);
				HTTPRequest o2 = HttpManager.Post(url2, param2, rawData2, tag2, onSuccess2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 4))
			{
				string url3 = Lua.lua_tostring(L, 1);
				IDictionary param3 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				byte[] rawData3 = Lua.lua_tobytes(L, 3);
				object tag3 = objectTranslator.GetObject(L, 4, typeof(object));
				HTTPRequest o3 = HttpManager.Post(url3, param3, rawData3, tag3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string url4 = Lua.lua_tostring(L, 1);
				IDictionary param4 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				byte[] rawData4 = Lua.lua_tobytes(L, 3);
				HTTPRequest o4 = HttpManager.Post(url4, param4, rawData4);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2))
			{
				string url5 = Lua.lua_tostring(L, 1);
				IDictionary param5 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				HTTPRequest o5 = HttpManager.Post(url5, param5);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest o6 = HttpManager.Post(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.Post!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PostForData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && objectTranslator.Assignable<Action<object>>(L, 3) && objectTranslator.Assignable<Action<string>>(L, 4))
			{
				string url = Lua.lua_tostring(L, 1);
				IDictionary param = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				Action<object> onSuccess = objectTranslator.GetDelegate<Action<object>>(L, 3);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 4);
				HTTPRequest o = HttpManager.PostForData(url, param, onSuccess, onFailure);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && objectTranslator.Assignable<Action<object>>(L, 3))
			{
				string url2 = Lua.lua_tostring(L, 1);
				IDictionary param2 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				Action<object> onSuccess2 = objectTranslator.GetDelegate<Action<object>>(L, 3);
				HTTPRequest o2 = HttpManager.PostForData(url2, param2, onSuccess2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2))
			{
				string url3 = Lua.lua_tostring(L, 1);
				IDictionary param3 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				HTTPRequest o3 = HttpManager.PostForData(url3, param3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest o4 = HttpManager.PostForData(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.PostForData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PostForText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3) && objectTranslator.Assignable<Action<string>>(L, 4))
			{
				string url = Lua.lua_tostring(L, 1);
				IDictionary param = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				Action<string> onSuccess = objectTranslator.GetDelegate<Action<string>>(L, 3);
				Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 4);
				HTTPRequest o = HttpManager.PostForText(url, param, onSuccess, onFailure);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2) && objectTranslator.Assignable<Action<string>>(L, 3))
			{
				string url2 = Lua.lua_tostring(L, 1);
				IDictionary param2 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				Action<string> onSuccess2 = objectTranslator.GetDelegate<Action<string>>(L, 3);
				HTTPRequest o2 = HttpManager.PostForText(url2, param2, onSuccess2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<IDictionary>(L, 2))
			{
				string url3 = Lua.lua_tostring(L, 1);
				IDictionary param3 = (IDictionary)objectTranslator.GetObject(L, 2, typeof(IDictionary));
				HTTPRequest o3 = HttpManager.PostForText(url3, param3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				HTTPRequest o4 = HttpManager.PostForText(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.HttpManager.PostForText!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PostJsonForText_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string url = Lua.lua_tostring(L, 1);
			string json = Lua.lua_tostring(L, 2);
			Action<string> onSuccess = objectTranslator.GetDelegate<Action<string>>(L, 3);
			Action<string> onFailure = objectTranslator.GetDelegate<Action<string>>(L, 4);
			HTTPRequest o = HttpManager.PostJsonForText(url, json, onSuccess, onFailure);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertDataTime_xlua_st_(IntPtr L)
	{
		try
		{
			long n = HttpManager.ConvertDataTime();
			LuaRef.lua_pushint64(L, n);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
